namespace LangFilesEditor.AutoTranslation.Settings.Models;

using System.Text.Json.Serialization;
using Core.Interfaces;
using Core.Models;
using Services;

/// <summary>
/// Настройки авто-перевода.
/// </summary>
public class Settings
{
    [JsonIgnore]
    private readonly ISettingsLoader _loader;
    private static Settings _instance;

    /// <summary>
    /// Единственный экземпляр настроек.
    /// </summary>
    public static Settings Instance => _instance ??= new Settings();
    
    [JsonPropertyName("CurrentAIService")]
    private AIService _currentAIService;

    [JsonIgnore]
    public AIService CurrentAIServiceJson
    {
        get => _currentAIService;
        set => _currentAIService = value;
    }

    [JsonPropertyName("CurrentNotAIService")]
    private Service _currentService;

    [JsonIgnore]
    public Service CurrentNotAIServiceJson
    {
        get => _currentService;
        set => _currentService = value;
    }

    [JsonPropertyName("PathToServicesJsonsFolder")]
    private string _savedServicesSettingsFilePath;

    [JsonIgnore]
    public string SavedServicesSettingsFilePathJson
    {
        get => _savedServicesSettingsFilePath;
        set => _savedServicesSettingsFilePath = value;
    }
    
    [JsonPropertyName("QuickWordTranslationKeyBinding")]
    private KeyBinding _quickWordTranslationKeyBinding;

    [JsonIgnore]
    public KeyBinding QuickWordTranslationKeyBinding
    {
        get => _quickWordTranslationKeyBinding;
        set => _quickWordTranslationKeyBinding = value;
    }

    [JsonPropertyName("QuickItemTranslationKeyBinding")]
    private KeyBinding _quickItemTranslationKeyBinding;

    [JsonIgnore]
    public KeyBinding QuickItemTranslationKeyBinding
    {
        get => _quickItemTranslationKeyBinding;
        set => _quickItemTranslationKeyBinding = value;
    }

    [JsonPropertyName("QuickNodeTranslationKeyBinding")]
    private KeyBinding _quickNodeTranslationKeyBinding;

    [JsonIgnore]
    public KeyBinding QuickNodeTranslationKeyBinding
    {
        get => _quickNodeTranslationKeyBinding;
        set => _quickNodeTranslationKeyBinding = value;
    }
    

    /// <summary>
    /// Тип текущего сервиса (AI или NotAI).
    /// </summary>
    [JsonPropertyName("CurrentServiceType")]
    public ServiceType CurrentServiceType;

    [JsonIgnore]
    private List<AIService> _aiList;
    
    [JsonIgnore]
    private List<Service> _serviceList;

    [JsonConstructor]
    private Settings()
    : this(new SettingsLoader())
    {
    }

    /// <summary>
    /// Создаёт настройки, загружая данные через загрузчик. При ошибке вызывает FatalErrorAndShutdown.
    /// </summary>
    public Settings(ISettingsLoader loader) 
    {
        _loader =  loader ?? throw new ArgumentNullException(nameof(loader));
        
        _instance =_loader.LoadSettings();

        // todo: возможно стоит это убрать
        // if (loaded != null)
        // {
        //     _currentAIService = loaded._currentAIService;
        //     _currentService = loaded._currentService;
        //     _savedServicesSettingsFilePath = loaded._savedServicesSettingsFilePath;
        //     CurrentServiceType = loaded.CurrentServiceType;
        //     _quickWordTranslationKeyBinding = loaded._quickWordTranslationKeyBinding;
        //     _quickItemTranslationKeyBinding = loaded._quickItemTranslationKeyBinding;
        //     _quickNodeTranslationKeyBinding = loaded._quickNodeTranslationKeyBinding;
        // }
        
        // _instance = this;
    }

    /// <summary>
    /// Сохранить текущие настройки на диск.
    /// </summary>
    public void Save()
    {
        _loader.SaveSettings(this);
    }

    /// <summary>
    /// Текущий активный сервис перевода.
    /// </summary>
    /// <remarks>
    /// Вообще такая логика встроенная в getter и setter делает settings не просто моделью данных,
    /// а уже умным классом, сочлиняющим в себе две ответственности. Такого быть не должно.
    /// </remarks>
    [JsonIgnore]
    public ITranslationService CurrentService
    {
        get
        {
            switch (CurrentServiceType)
            {
                case ServiceType.AI:
                    if (_currentAIService == null && AiServices.Count > 0)
                    {
                        _currentAIService = AiServices[0];
                    }
                    return _currentAIService;
                
                case ServiceType.NotAI:
                    if (_currentService == null && Services.Count > 0)
                    {
                        _currentService = Services[0];
                    }
                    return _currentService;
                
                default:
                    throw new Exception("Неизвестный тип сервиса");
            }
        }
        set
        {
            if (value == null) return;
            switch (value)
            {
                case AIService ai:
                    if (ai.Models.Count > 0 &&
                        !ai.Models.Any(m => string.Equals(m.Name, ai.CurrentModel, StringComparison.Ordinal)))
                    {
                        ai.CurrentModel = ai.Models[0].Name;
                    }
                    CurrentServiceType = ServiceType.AI;
                    _currentAIService = ai;
                    break;
                
                case Service service:
                    CurrentServiceType = ServiceType.NotAI;
                    _currentService = service;
                    break;
                
                default:
                    throw new ArgumentException("Недопустимый тип сервиса");
            }
        }
    }

    /// <summary>
    /// Текущий AI-сервис (если тип AI).
    /// </summary>
    [JsonIgnore]
    public AIService CurrentAIService
    {
        get => CurrentService as AIService;
        set
        {
            if (value == null)
            {
                return;
            }
            
            CurrentServiceType = ServiceType.AI;
            _currentAIService = value;
        }
    }

    /// <summary>
    /// Путь к папке с JSON-файлами сервисов.
    /// </summary>
    [JsonIgnore]
    public string SavedServicesSettingsFilePath
    {
        get {
            if (string.IsNullOrEmpty(_savedServicesSettingsFilePath))
            {
                _savedServicesSettingsFilePath = Utils.Constants.SavesFolderPath;
            }
            
            return _savedServicesSettingsFilePath;
        }
        
        set => _savedServicesSettingsFilePath = value;
    }

    /// <summary>
    /// Список AI-сервисов.
    /// </summary>
    [JsonIgnore]
    public List<AIService> AiServices
    {
        get
        {
            if (_aiList == null || _aiList.Count <= 0)
            {
                _aiList = _loader.LoadAIs(SavedServicesSettingsFilePath) ?? [];
            }
            
            return _aiList;
        }
    }

    /// <summary>
    /// Список не-AI сервисов.
    /// </summary>
    [JsonIgnore]
    public List<Service> Services
    {
        get
        {
            if (_serviceList == null || _serviceList.Count <= 0)
            {
                _serviceList = _loader.LoadServices(SavedServicesSettingsFilePath) ?? [];
            }
            
            return _serviceList;
        }
    }
}