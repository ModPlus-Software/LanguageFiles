namespace LangFilesEditor.Extensions.PluginsInteractions;

using System.Windows;
using Core.Abstractions;
using UI;
using ModPlusAPI;
using ModPlusAPI.Mvvm;

/// <summary>
/// Создание module и заполнение TranslationEntry по Language.GetItem("tag") в исходниках.
/// </summary>
public sealed class CreateModuleFromCodeExtension : ILangFilesEditorExtension
{
    /// <summary>
    /// Отображаемое имя расширения на панели инструментов.
    /// </summary>
    public string DisplayName => "Module из кода";
    
    /// <summary>
    /// Регистрирует команду «Module из кода» на панели инструментов редактора.
    /// </summary>
    /// <param name="host">Host API редактора для регистрации команд.</param>
    public void Register(IExtensionHost host)
    {
        host.RegisterToolbarCommand(new LangFilesEditorToolbarCommand
        {
            Label = "Module из кода",
            Command = new RelayCommand(() => SafeExecute.Execute(() => ShowDialog(host))),
        });
    }
    
    private static void ShowDialog(IExtensionHost host)
    {
        var suggestedName = host.Session.SelectedModule?.Name ?? string.Empty;
        var window = new CreateModuleFromCodeWindow(host, suggestedName)
        {
            Owner = Application.Current.MainWindow,
        };
        
        window.ShowDialog();
    }
}