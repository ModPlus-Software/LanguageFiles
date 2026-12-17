namespace LangFilesEditor.Core.Application;

using System.Collections.ObjectModel;
using Abstractions;
using Services;

/// <summary>
/// Реализация <see cref="IExtensionHost"/> — единственная точка входа расширений в core.
/// </summary>
public sealed class ExtensionHost : IExtensionHost
{
    private readonly ObservableCollection<LangFilesEditorToolbarCommand> _toolbarCommands = [];

    private readonly IEditorWorkspace _workspace;

    /// <summary>
    /// Хостит расширения и вызывает <see cref="ILangFilesEditorExtension.Register"/> для каждого расширения.
    /// </summary>
    /// <param name="session">Узкий read-only срез сессии для расширений.</param>
    /// <param name="workspace">Рабочая область для управления выбором.</param>
    /// <param name="commands">Реализация команд сохранения.</param>
    /// <param name="moduleEditor">Сервис мутации модулей и entries.</param>
    /// <param name="operations">Сервис фоновых операций с progress bar.</param>
    /// <param name="diagnostics">Приёмник диагностики, в который расширения публикуют свои проверки.</param>
    /// <param name="extensions">Набор подключаемых расширений.</param>
    public ExtensionHost(
        IExtensionEditorSession session,
        IEditorWorkspace workspace,
        IEditorCommands commands,
        IModuleEditor moduleEditor,
        BackgroundOperationService operations,
        IDiagnosticsPublisher diagnostics,
        IEnumerable<ILangFilesEditorExtension> extensions)
    {
        Session = session;
        _workspace = workspace;
        Commands = commands;
        Modules = moduleEditor;
        Operations = operations;
        Diagnostics = diagnostics;

        foreach (var extension in extensions)
        {
            extension.Register(this);
        }
    }

    /// <inheritdoc />
    public IExtensionEditorSession Session { get; }

    /// <inheritdoc />
    public IEditorCommands Commands { get; }

    /// <inheritdoc />
    public IModuleEditor Modules { get; }

    /// <inheritdoc />
    public IBackgroundOperationService Operations { get; }

    /// <inheritdoc />
    public IDiagnosticsPublisher Diagnostics { get; }

    /// <inheritdoc />
    public System.Collections.ObjectModel.ObservableCollection<Models.Domain> Domains => Session.Domains;

    /// <inheritdoc />
    public void RegisterToolbarCommand(LangFilesEditorToolbarCommand command) => _toolbarCommands.Add(command);

    /// <inheritdoc />
    public void SelectDomain(Models.Domain domain) => _workspace.SelectedDomain = domain;

    /// <inheritdoc />
    public void SelectModule(Models.Module module) => _workspace.SelectedModule = module;

    /// <inheritdoc />
    public ObservableCollection<LangFilesEditorToolbarCommand> ToolbarCommands => _toolbarCommands;
}