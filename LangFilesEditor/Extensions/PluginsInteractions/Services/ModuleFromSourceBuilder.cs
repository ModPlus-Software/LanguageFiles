namespace LangFilesEditor.Extensions.PluginsInteractions.Services;

using Scanning;
using Models;
using LangFilesEditor.Services;

/// <summary>
/// Создаёт <see cref="Module"/> и заполняет <see cref="TranslationEntry"/> по результатам сканирования.
/// </summary>
public sealed class ModuleFromSourceBuilder
{
    private readonly TranslationEntryService _entryService;
    
    /// <summary>
    /// Создаёт builder с сервисом записей перевода для языков сессии.
    /// </summary>
    /// <param name="entryService">Сервис создания и заполнения <see cref="TranslationEntry"/>.</param>
    public ModuleFromSourceBuilder(TranslationEntryService entryService)
    {
        _entryService = entryService;
    }
    
    /// <summary>
    /// Создаёт новый module и добавляет в него записи по результатам сканирования.
    /// </summary>
    /// <param name="domain">Родительский domain.</param>
    /// <param name="moduleName">Имя module.</param>
    /// <param name="scannedItems">Элементы, найденные сканером в исходниках.</param>
    /// <returns>Module с добавленными translation entries.</returns>
    public Module CreateModule(Domain domain, string moduleName, IEnumerable<ScannedLanguageItem> scannedItems)
    {
        var module = new Module(moduleName, domain);
        
        foreach (var entry in CreateEntries(scannedItems))
        {
            module.AddTranslationEntry(entry, TranslationEntryAddSource.ExternalLoader);
        }
        
        return module;
    }
    
    /// <summary>
    /// Формирует список уникальных translation entries без привязки к module.
    /// </summary>
    /// <param name="scannedItems">Элементы, найденные сканером в исходниках.</param>
    /// <returns>Список записей без дубликатов по имени тега.</returns>
    public IReadOnlyList<TranslationEntry> CreateEntries(IEnumerable<ScannedLanguageItem> scannedItems)
    {
        var entries = new List<TranslationEntry>();
        foreach (var scanned in scannedItems)
        {
            var entry = TryCreateEntry(scanned, entries);
            if (entry != null)
            {
                entries.Add(entry);
            }
        }
        
        return entries;
    }
    
    private TranslationEntry TryCreateEntry(ScannedLanguageItem scanned, IReadOnlyCollection<TranslationEntry> existing)
    {
        if (string.IsNullOrWhiteSpace(scanned.Tag))
        {
            return null;
        }
        
        if (existing.Any(e => string.Equals(e.Name, scanned.Tag, StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }
        
        var entry = _entryService.GetTranslationEntry(scanned.Tag);
        ApplyRussianText(entry, scanned.RussianText);
        return entry;
    }
    
    private static void ApplyRussianText(TranslationEntry entry, string russianText)
    {
        if (string.IsNullOrWhiteSpace(russianText))
        {
            return;
        }
        
        var text = russianText.Trim();
        entry.Comment = text;
        
        if (entry.Values.TryGetValue("ru-RU", out var ruValue))
        {
            ruValue.Value = text;
        }
    }
}