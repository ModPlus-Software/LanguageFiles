namespace LangFilesEditor.AutoTranslation.UI;

using System.Windows;
using Core.Interfaces;
using Core.Models;
using Facades;
using PublicAPI;
using Windows;

/// <summary>
/// Менеджер UI перевода: подписывается на события сессии и показывает окна.
/// </summary>
public class UIManager
{
    private readonly TranslationFacade _translationFacade;
    private readonly WindowsManager _windowsManager;
    private TranslationProgressWindow _progressWindow;

    /// <summary>
    /// Создаёт менеджер UI с указанным фасадом перевода.
    /// </summary>
    /// <param name="translationFacade">Фасад перевода.</param>
    public UIManager(TranslationFacade translationFacade)
    {
        _translationFacade = translationFacade ?? throw new ArgumentNullException(nameof(translationFacade));
        _windowsManager = new WindowsManager(_translationFacade);
    }

    /// <summary>
    /// Показывает окно перевода для указанной сессии.
    /// </summary>
    public bool ShowTranslationWindow(TranslationSession session) =>
        _windowsManager.ShowTranslationWindow(session, AttachToSession, DetachFromSession);

    /// <summary>
    /// Подписывается на события сессии (ApiKeyRequired, ItemTranslated) и показывает соответствующие окна.
    /// </summary>
    public void AttachToSession(TranslationSession session)
    {
        if (session == null)
            return;

        session.ApiKeyRequired += OnApiKeyRequired;
        session.ItemTranslated += OnItemTranslated;
    }

    /// <summary>
    /// Отписаться от событий сессии (вызов при завершении перевода).
    /// </summary>
    public void DetachFromSession(TranslationSession session)
    {
        if (session == null)
            return;

        session.ApiKeyRequired -= OnApiKeyRequired;
        session.ItemTranslated -= OnItemTranslated;
    }

    private void OnApiKeyRequired(object sender, ApiKeyRequiredEventArgs e)
    {
        var session = (TranslationSession)sender;
        // BeginInvoke чтобы не блокировать поток оркестратора (может быть UI thread).
        // Оркестратор ждёт Gate.WaitAsync; после ввода ключа вызываем Resume.
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            var (success, apiKey) = _windowsManager.ShowApiKeyInput(session);
            if (success && !string.IsNullOrWhiteSpace(apiKey))
            {
                _translationFacade.SetApiKey(apiKey);
                session.ResetApiKeyRequestedFlag();
                session.Gate.Resume();
            }
            else
            {
                session.ResetApiKeyRequestedFlag();
                // При отмене ApiKeyInputWindow вызывает Cancel() на CTS, WaitAsync выбросит OperationCanceledException
            }
        });
    }

    private void OnItemTranslated(object sender, TranslationProgressEventArgs e)
    {
        if (e.Total <= 1)
            return;

        Application.Current.Dispatcher.Invoke(() =>
        {
            if (_progressWindow == null)
            {
                _progressWindow = _windowsManager.ShowTranslationProgressWindow((TranslationSession)sender, e.Total);
                if (_progressWindow != null)
                    _progressWindow.Closed += (_, _) => _progressWindow = null;
            }
            _progressWindow?.Report(e.Completed, e.Total);
        });
    }
}