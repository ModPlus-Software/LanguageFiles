namespace LangFilesEditor.Extensions.PluginsInteractions.Services;

using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using LangFilesEditor.Services.RepositoryServices;
using Utils;

/// <summary>
/// Имена XML-атрибутов на узлах module (не элементы Items).
/// </summary>
public static class ModuleAttributeCatalog
{
    private static readonly Lazy<IReadOnlyList<string>> CachedNames = new(ScanRepository);
    
    /// <summary>
    /// Уникальные имена XML-атрибутов module, обнаруженные в репозитории LanguageFiles.
    /// </summary>
    public static IReadOnlyList<string> AllAttributeNames => CachedNames.Value;
    
    private static IReadOnlyList<string> ScanRepository()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LocalName",
            "Description",
            "FullDescription",
        };
        
        var languagesRoot = Path.Combine(DirectoryUtils.GetSolutionDirectory(), "LanguageFiles");
        
        if (!Directory.Exists(languagesRoot))
        {
            return Sort(names);
        }
        
        foreach (var languageDirectory in Directory.GetDirectories(languagesRoot))
        {
            foreach (var file in Directory.GetFiles(languageDirectory, "*.xml"))
            {
                try
                {
                    CollectFromFile(file, names);
                }
                catch
                {
                    // пропускаем повреждённые файлы
                }
            }
        }
        
        return Sort(names);
    }
    
    private static void CollectFromFile(string filePath, ISet<string> names)
    {
        foreach (var moduleNode in XElement.Load(filePath).Elements())
        {
            foreach (var attribute in moduleNode.Attributes())
            {
                names.Add(attribute.Name.LocalName);
            }
        }
    }
    
    private static IReadOnlyList<string> Sort(IEnumerable<string> names) =>
        names
            .OrderBy(GetSortOrder)
            .ThenBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    
    private static int GetSortOrder(string name)
    {
        var match = Regex.Match(name, "^(LocalName|Description|FullDescription)(\\d*)$", RegexOptions.IgnoreCase);
        
        if (!match.Success)
        {
            return 1000;
        }
        
        var prefix = match.Groups[1].Value.ToLowerInvariant() switch
        {
            "localname" => 0,
            "description" => 100,
            "fulldescription" => 200,
            _ => 300,
        };
        
        var suffix = match.Groups[2].Value;
        var index = string.IsNullOrEmpty(suffix) ? 0 : int.Parse(suffix);
        return prefix + index;
    }
}