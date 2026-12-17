namespace LangFilesEditor.AutoTranslation.Bootstrap;

using Core.Interfaces;
using Core.Models;
using Facades;
using Services;
using Settings;
using Settings.Models;
using UI;
using UI.Windows;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// DI-контейнер и инициализация модуля авто-перевода.
/// </summary>
public class Bootstrap
{
    private static Bootstrap _instance;
    private static readonly object Lock = new();
    private IServiceProvider _serviceProvider;

    /// <summary>Единственный экземпляр Bootstrap.</summary>
    public static Bootstrap Instance => _instance ??= new Bootstrap();

    /// <summary>Провайдер сервисов (DI).</summary>
    public IServiceProvider ServiceProvider
    {
        get
        {
            if (_serviceProvider == null)
            {
                lock (Lock)
                {
                    _serviceProvider = Build();
                }
            }
            return _serviceProvider;
        }
    }

    private Bootstrap()
    {
        _serviceProvider = Build();
    }

    private IServiceProvider Build()
    {
        var services = new ServiceCollection();

        services.AddSingleton<ISettingsLoader>( new SettingsLoader());
        services.AddSingleton<Settings>();
        services.AddSingleton<ITranslationService>(new TranslationServiceProxy());
        services.AddSingleton<TranslationOrchestrator>();
        services.AddSingleton<TranslationFacade>();
        services.AddSingleton<WindowsManager>();
        services.AddSingleton<UIManager>();

        return services.BuildServiceProvider();
    }
}