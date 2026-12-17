namespace LangFilesEditor.AutoTranslation.UI.PublicWpf;

using System.Windows.Input;
using Core.Models;
using Facades;
using Structure;
using Microsoft.Extensions.DependencyInjection;

public class TranslationKeyBindingsVM
{
    private readonly UIManager _uiManager;
    private readonly TranslationFacade _facade;
    
    /// <summary>
    /// Стандартный конструтор.
    /// </summary>
    public TranslationKeyBindingsVM() : this(
        Bootstrap.Bootstrap.Instance.ServiceProvider.GetRequiredService<UIManager>(),
        Bootstrap.Bootstrap.Instance.ServiceProvider.GetRequiredService<TranslationFacade>())
    {
    }

    internal TranslationKeyBindingsVM(UIManager uiManager, TranslationFacade facade)
    {
        _uiManager = uiManager ?? throw new ArgumentNullException(nameof(uiManager));
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
    }
    
    public string QuickWordTranslationKey
    {
        get => _facade.GetQuickWordTranslationKeyBinding().Key;
    }
    
    public string QuickWordTranslationModifier
    {
        get => _facade.GetQuickWordTranslationKeyBinding().Modifier;
    }
    
    public string QuickItemTranslationKey
    {
        get => _facade.GetQuickItemTranslationKeyBinding().Key;
    }
    
    public string QuickItemTranslationModifier
    {
        get => _facade.GetQuickItemTranslationKeyBinding().Modifier;
    }
    
    public string QuickNodeTranslationKey
    {
        get => _facade.GetQuickNodeTranslationKeyBinding().Key;
    }
    
    public string QuickNodeTranslationModifier
    {
        get => _facade.GetQuickNodeTranslationKeyBinding().Modifier;
    }
    
    // todo: проблема сейчас в том, что здесь нет понимания того, какие переменные нужно передавать
    public ICommand TranslateWordCommand => new RelayCommand<(string, string)>(async void (input) =>
    {
        if (input.Item1 == null)
        {
            throw new Exception("вы не передали слово");
        }
        if (input.Item2 == null)
        {
            throw new Exception("вы не передали язык");
        }

        await _facade.TranslateAsync(new TranslationSession(), input.Item1, input.Item2);
    });
    
    public ICommand TranslateNodeCommand => new RelayCommand<Node>(async void (node) =>
    {
        if (node == null)
        {
            throw new Exception("вы не передали узел");
        }

        var session = new TranslationSession(node)
        {
            CancellationTokenSource = new CancellationTokenSource(),
            ExcludeLanguages = []
        };

        _uiManager.AttachToSession(session);
        
        try
        {
            await _facade.TranslateNodeAsync(session);
        }
        finally
        {
            _uiManager.DetachFromSession(session);
        }
    });
    
    public ICommand TranslateItemCommand => new RelayCommand<(Node, Item)>(async void (input) =>
    {
        if (input.Item1 == null)
        {
            throw new Exception("вы не передали узел");
        }

        if (input.Item2 == null)
        {
            throw new Exception("вы не передали элемент");
        }

        var session = new TranslationSession(input.Item1)
        {
            CancellationTokenSource = new CancellationTokenSource(),
            ExcludeLanguages = []
        };

        _uiManager.AttachToSession(session);
        
        try
        {
            await _facade.TranslateItemAsync(session, input.Item2);
        }
        finally
        {
            _uiManager.DetachFromSession(session);
        }
    });
}