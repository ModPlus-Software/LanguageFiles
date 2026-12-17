namespace LangFilesEditor.AutoTranslation.UI.Windows;

using System;
using System.Threading;
using System.Windows;
using Core.Models;
using Facades;

/// <summary>
/// Менеджер окон перевода: показывает диалоги и окна прогресса.
/// </summary>
public class WindowsManager
{
    private readonly TranslationFacade _facade;

    /// <summary>
    /// Создаёт менеджер окон с указанным фасадом перевода.
    /// </summary>
    /// <param name="facade">Фасад перевода.</param>
    public WindowsManager(TranslationFacade facade)
    {
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
    }

    /// <summary>
    /// Показать окно перевода (модальное).
    /// </summary>
    /// <returns>true, если пользователь нажал Apply и закрыл окно; иначе false.</returns>
    public bool ShowTranslationWindow(TranslationSession session, Action<TranslationSession> onAttach = null, Action<TranslationSession> onDetach = null)
    {
        if (session.Node == null)
            return false;

        session.CancellationTokenSource ??= new CancellationTokenSource();
        session.CancellationToken = session.CancellationTokenSource.Token;
        onAttach?.Invoke(session);

        var win = new TranslationWindow(this)
        {
            Owner = Application.Current.MainWindow
        };
        win.DataContext = new TranslationWindowViewModel(_facade, session);
        win.Closing += (_, _) => session.CancellationTokenSource?.Cancel();
        try
        {
            Console.WriteLine("We are here");
            return win.ShowDialog() == true;
            // _facade.SaveSettings();
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
        }
        finally
        {
            onDetach?.Invoke(session);
        }
        
        return false;
    }

    /// <summary>
    /// Показать диалог ввода API-ключа. При закрытии не через OK — отмена сессии.
    /// </summary>
    /// <returns>(success, apiKey). success=true только при нажатии OK с непустым ключом.</returns>
    public (bool Success, string ApiKey) ShowApiKeyInput(TranslationSession session)
    {
        if (session == null)
            return (false, "");

        var win = new ApiKeyInputWindow(session.CancellationTokenSource)
        {
            Owner = Application.Current.MainWindow
        };
        var dialogResult = win.ShowDialog();
        return dialogResult == true ? (true, win.ApiKey) : (false, "");
    }

    /// <summary>
    /// Показать окно прогресса перевода (незаблокирующее). При закрытии не через OK — отмена сессии.
    /// </summary>
    public TranslationProgressWindow ShowTranslationProgressWindow(TranslationSession session, int total)
    {
        if (session == null || total <= 0)
            return null;

        var win = new TranslationProgressWindow(session.CancellationTokenSource, total)
        {
            Owner = Application.Current.MainWindow
        };
        win.Show();
        return win;
    }

    /// <summary>
    /// Показывает окно настройки горячих клавиш перевода.
    /// </summary>
    /// <returns>true, если пользователь нажал OK; иначе false.</returns>
    public bool ShowHotkeySettings()
    {
        var vm = new HotkeySettingsVM(_facade);
        var win = new HotkeySettingsWindow
        {
            Owner = Application.Current.MainWindow,
            DataContext = vm
        };

        win.ShowDialog();
        vm.Save();
        return true;
    }
}