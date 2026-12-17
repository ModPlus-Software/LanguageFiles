namespace LangFilesEditor.AutoTranslation.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using AutoTranslation;
using Core.Interfaces;
using Core.Models;
using Structure;
using Utils;

/// <summary>
/// Оркестратор перевода: координирует сервисы, ограничивает параллелизм, применяет результаты.
/// Состояние перевода (guard, CT, progress и т.д.) хранится в TranslationSession.
/// </summary>
public class TranslationOrchestrator
{
    private readonly ITranslationService _service;

    /// <summary>
    /// Создаёт оркестратор с указанным сервисом перевода.
    /// </summary>
    /// <param name="service">Сервис перевода.</param>
    public TranslationOrchestrator(ITranslationService service)
    {
        _service = service;
    }

    /// <summary>
    /// Переводит элементы из PendingItems сессии.
    /// </summary>
    /// <param name="session">Сессия перевода.</param>
    public async Task TranslateItemsAsync(TranslationSession session)
    {
        var items = session.PendingItems;

        if (items.Count == 0)
            return;

        session.SetTotal(items.Count);
        var tasks = items.Select(item => TranslateItemCoreAsync(session, item));
        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Переводит все элементы узла сессии.
    /// </summary>
    /// <param name="session">Сессия перевода.</param>
    public async Task TranslateAsync(TranslationSession session)
    {
        if (session.Node?.Items == null || session.Node.Items.Count == 0)
            return;

        session.SetTotal(session.Node.Items.Count);
        var semaphore = new SemaphoreSlim(Constants.MaxConcurrentTranslationRequests);

        var tasks = session.Node.Items.Select(async item =>
        {
            await semaphore.WaitAsync(session.CancellationToken);
            try
            {
                await TranslateItemCoreAsync(session, item);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Переводит один элемент в рамках сессии.
    /// </summary>
    /// <param name="session">Сессия перевода.</param>
    /// <param name="item">Элемент для перевода.</param>
    public async Task TranslateAsync(TranslationSession session, Item item)
    {
        session.SetTotal(1);
        await TranslateItemCoreAsync(session, item);
    }

    private async Task TranslateItemCoreAsync(TranslationSession session, Item item)
    {
        if (!session.TryBeginTranslation(item))
            return;

        var targetLangs = item.GetTargetLanguagesInternal(session.ExcludeLanguages);
        if (targetLangs.Count == 0)
        {
            session.EndTranslation(item);
            return;
        }

        var sourceText = item.GetSourceTextInternal(_service);
        if (string.IsNullOrWhiteSpace(sourceText))
        {
            session.EndTranslation(item);
            return;
        }

        try
        {
            await session.Gate.WaitAsync(session.CancellationToken);
            session.CancellationToken.ThrowIfCancellationRequested();

            var (translations, comments) = await TranslateWithApiKeyRetryAsync(session, sourceText, targetLangs, item);

            if (translations == null || translations.Count <= 0)
            {
                session.EndTranslation(item);
                return;
            }

            var excludeLangs = session.ExcludeLanguages;
            Application.Current.Dispatcher.Invoke(() =>
            {
                item.ApplyTranslationsInternal(translations, excludeLangs);
                if (item is TranslationItem translationItem)
                    AddComments(translationItem, comments);
            });

            session.NotifyItemTranslated();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            // ignored
        }
        finally
        {
            session.EndTranslation(item);
        }
    }

    private async Task<(IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, string>)> TranslateWithApiKeyRetryAsync(
        TranslationSession session,
        string sourceText,
        IReadOnlyCollection<string> targetLangs,
        Item item)
    {
        while (true)
        {
            try
            {
                return await _service.Translate(sourceText, targetLangs, session.WithComments, session.CancellationToken);
            }
            catch (InvalidApiKeyException ex)
            {
                session.Gate.Pause();
                session.RaiseApiKeyRequired(ex.Message);
                await session.Gate.WaitAsync(session.CancellationToken);
                session.CancellationToken.ThrowIfCancellationRequested();
            }
        }
    }

    private void AddComments(TranslationItem item, IReadOnlyDictionary<string, string> comments)
    {
        if (comments == null || comments.Count <= 0)
        {
            return;
        }

        if (item.Comment != null)
        {
            item.Comment.UpdateComments(comments);
        }
        
        item.AddComment(comments);
    }
}