namespace LangFilesEditor.Extensions.PluginsInteractions.Services;

using System.IO;
using Core.Abstractions;
using Scanning;
using Models;
using LangFilesEditor.Services;
using LangFilesEditor.Services.RepositoryServices;

/// <summary>
/// Создаёт module в domain и заполняет entries по результатам сканирования исходников.
/// </summary>
public sealed class ModuleFromSourceApplier
{
    private readonly LanguageGetItemScanner _scanner = new();
    private readonly ModuleMetadataApplier _metadataApplier = new();
    
    /// <summary>
    /// Сканирует исходники, создаёт или обновляет module в domain и применяет metadata.
    /// </summary>
    /// <param name="host">Host API редактора.</param>
    /// <param name="domain">Domain, в котором создаётся или обновляется module.</param>
    /// <param name="moduleName">Имя узла module в XML.</param>
    /// <param name="sourceDirectory">Папка с исходниками плагина.</param>
    /// <param name="attributes">Metadata-атрибуты module (LocalName, Description и т.д.).</param>
    /// <returns>Результат операции с сообщением для пользователя.</returns>
    public ModuleApplyResult Apply(
        IExtensionHost host,
        Domain domain,
        string moduleName,
        string sourceDirectory,
        IReadOnlyDictionary<string, string> attributes)
    {
        var validationError = ValidateApplyRequest(domain, moduleName, sourceDirectory);
        if (validationError != null)
        {
            return ModuleApplyResult.Fail(validationError);
        }
        
        var entryService = new TranslationEntryService(host.Session.Languages);
        var builder = new ModuleFromSourceBuilder(entryService);
        var scanned = _scanner.ScanDirectory(sourceDirectory);
        if (scanned.Count == 0)
        {
            return ModuleApplyResult.Fail("В указанной папке не найдено вызовов Language.GetItem(\"tag\").");
        }
        
        var entries = builder.CreateEntries(scanned);
        var sourceFileName = ResolveSourceFileName(domain);
        var module = host.Modules.GetOrCreateModule(domain, moduleName.Trim(), sourceFileName);
        var existsInRepository = LanguageFilePaths.EnumerateExistingSourceFilePaths(
            Constants.LanguageFilesDirectory,
            sourceFileName).Any();
        _metadataApplier.Apply(module, attributes, host.Session.Languages, entryService);
        host.SelectDomain(domain);
        host.SelectModule(module);
        
        if (existsInRepository)
        {
            host.Modules.MergeTranslationEntries(module, entries);
        }
        else
        {
            host.Modules.ReplaceTranslationEntries(module, entries);
        }
        
        return ModuleApplyResult.Ok(module, scanned.Count, existsInRepository, attributes.Count);
    }
    
    private static string ValidateApplyRequest(Domain domain, string moduleName, string sourceDirectory)
    {
        if (domain == null)
        {
            return "Выберите domain (файл локализации).";
        }
        
        if (string.IsNullOrWhiteSpace(moduleName))
        {
            return "Укажите имя module (имя узла в XML).";
        }
        
        if (string.IsNullOrWhiteSpace(sourceDirectory) || !Directory.Exists(sourceDirectory))
        {
            return "Укажите существующую папку с исходниками.";
        }
        
        return null;
    }
    
    /// <summary>
    /// Имя XML-файла для нового module в domain.
    /// </summary>
    /// todo: мб лишний метод?
    private static string ResolveSourceFileName(Domain domain) => domain.Name;
}

/// <summary>
/// Результат применения module из исходников.
/// </summary>
public sealed class ModuleApplyResult
{
    /// <summary>
    /// Успешно ли выполнено.
    /// </summary>
    public bool Success { get; private init; }
    
    /// <summary>
    /// Сообщение для пользователя.
    /// </summary>
    public string Message { get; private init; } = string.Empty;
    
    /// <summary>
    /// Созданный или обновлённый module.
    /// </summary>
    public Module Module { get; private init; }
    
    /// <summary>
    /// Число найденных тегов в коде.
    /// </summary>
    public int ScannedCount { get; private init; }
    
    /// <summary>
    /// Module уже существовал в XML-репозитории.
    /// </summary>
    public bool ModuleExistedInRepository { get; private init; }
    
    /// <summary>
    /// Формирует успешный результат применения module из исходников.
    /// </summary>
    /// <param name="module">Созданный или обновлённый module.</param>
    /// <param name="scannedCount">Число найденных тегов в исходниках.</param>
    /// <param name="existedInRepository">true, если module уже был в XML-репозитории.</param>
    /// <param name="attributesApplied">Число применённых metadata-атрибутов.</param>
    /// <returns>Успешный результат с информационным сообщением.</returns>
    public static ModuleApplyResult Ok(
        Module module,
        int scannedCount,
        bool existedInRepository,
        int attributesApplied) =>
        new()
        {
            Success = true,
            Module = module,
            ScannedCount = scannedCount,
            ModuleExistedInRepository = existedInRepository,
            Message = existedInRepository
                ? $"Добавлены отсутствующие ключи ({scannedCount} найдено в коде), атрибутов: {attributesApplied}."
                : $"Создан module «{module.Name}» с {scannedCount} ключами, атрибутов: {attributesApplied}.",
        };
    
    /// <summary>
    /// Формирует неуспешный результат валидации или выполнения.
    /// </summary>
    /// <param name="message">Текст ошибки или предупреждения для пользователя.</param>
    /// <returns>Неуспешный результат с указанным сообщением.</returns>
    public static ModuleApplyResult Fail(string message) => new() { Success = false, Message = message };
}