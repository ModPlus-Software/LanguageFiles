namespace LangFilesEditor.AutoTranslation.UI.PublicAPI;

using System.Threading;
using Core.Models;
using Facades;
using Structure;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Translation API
/// </summary>
public class Translation
{
    private readonly UIManager _uiManager;
    private readonly TranslationFacade _facade;

    /// <summary>
    /// Стандартный конструтор.
    /// </summary>
    public Translation() : this(
        Bootstrap.Bootstrap.Instance.ServiceProvider.GetRequiredService<UIManager>(),
        Bootstrap.Bootstrap.Instance.ServiceProvider.GetRequiredService<TranslationFacade>())
    {
    }

    internal Translation(UIManager uiManager, TranslationFacade facade)
    {
        _uiManager = uiManager ?? throw new ArgumentNullException(nameof(uiManager));
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
    }

    /// <summary>
    /// Показывает модальное окно перевода для указанного узла.
    /// </summary>
    /// <param name="node">Узел для перевода.</param>
    /// <returns>true, если пользователь нажал Apply; иначе false.</returns>
    public bool ShowTranslationWindow(Node node) => _uiManager.ShowTranslationWindow(new TranslationSession(node));
}