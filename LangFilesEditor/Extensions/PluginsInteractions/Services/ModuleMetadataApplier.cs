namespace LangFilesEditor.Extensions.PluginsInteractions.Services;

using Models;
using LangFilesEditor.Services;

/// <summary>
/// Применяет значения metadata-атрибутов к module для всех языков сессии.
/// </summary>
public sealed class ModuleMetadataApplier
{
    /// <summary>
    /// Записывает атрибуты в metadata module, создавая записи при необходимости.
    /// </summary>
    /// <param name="module">Целевой module.</param>
    /// <param name="attributes">Имена и значения XML-атрибутов.</param>
    /// <param name="languages">Коды языков, для которых задаются значения.</param>
    /// <param name="entryService">Сервис создания <see cref="TranslationEntry"/>.</param>
    public void Apply(
        Module module,
        IReadOnlyDictionary<string, string> attributes,
        IReadOnlyList<string> languages,
        TranslationEntryService entryService)
    {
        if (module == null || attributes == null || attributes.Count == 0)
        {
            return;
        }
        
        foreach (var (name, value) in attributes)
            ApplyAttribute(module, name, value, languages, entryService);
    }
    
    private static void ApplyAttribute(
        Module module,
        string name,
        string value,
        IReadOnlyList<string> languages,
        TranslationEntryService entryService)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value))
        {
            return;
        }
        
        var entry = FindOrCreateMetadataEntry(module, name.Trim(), entryService);
        ApplyValueToAllLanguages(entry, value.Trim(), languages);
    }
    private static TranslationEntry FindOrCreateMetadataEntry(
        Module module,
        string name,
        TranslationEntryService entryService)
    {
        var entry = module.Metadata.FirstOrDefault(m =>
            string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
        
        if (entry != null)
        {
            return entry;
        }
        
        entry = entryService.GetTranslationEntry(name);
        module.AddMetadataEntry(entry);
        return entry;
    }
    
    private static void ApplyValueToAllLanguages(
        TranslationEntry entry,
        string text,
        IReadOnlyList<string> languages)
    {
        foreach (var language in languages)
        {
            if (entry.Values.TryGetValue(language, out var itemValue))
            {
                itemValue.Value = text;
            }
        }
    }
}