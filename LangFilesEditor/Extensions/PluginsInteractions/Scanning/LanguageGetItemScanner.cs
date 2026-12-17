namespace LangFilesEditor.Extensions.PluginsInteractions.Scanning;

using System.IO;
using System.Text.RegularExpressions;

/// <summary>
/// Ищет в исходниках вызовы Language.GetItem("tag") и русскоязычные комментарии
/// на той же строке или на строке выше.
/// </summary>
public sealed class LanguageGetItemScanner
{
    private static readonly string[] SourceExtensions = [".cs", ".xaml.cs"];
    
    private static readonly Regex GetItemCallRegex = new(
        @"Language\.GetItem\s*\(\s*""([^""]+)""(?:\s*,\s*""([^""]+)"")?\s*\)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    
    private static readonly Regex SameLineCommentRegex = new(
        @"Language\.GetItem\s*\(\s*""([^""]+)""(?:\s*,\s*""([^""]+)"")?\s*\)\s*//\s*(.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    
    private static readonly Regex LineCommentRegex = new(
        @"^\s*//\s*(.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    
    /// <summary>
    /// Сканирует все подходящие файлы в каталоге (рекурсивно).
    /// </summary>
    /// <param name="directoryPath">Корневая папка для рекурсивного поиска исходников.</param>
    /// <returns>Уникальные элементы, объединённые по тегу; пустой список, если каталог не существует.</returns>
    public IReadOnlyList<ScannedLanguageItem> ScanDirectory(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return [];
        }
        
        var results = new List<ScannedLanguageItem>();
        
        foreach (var file in EnumerateSourceFiles(directoryPath))
        {
            results.AddRange(ScanFile(file));
        }
        
        return MergeByTag(results);
    }
    
    /// <summary>
    /// Сканирует один исходный файл на вызовы <c>Language.GetItem</c>.
    /// </summary>
    /// <param name="filePath">Полный путь к файлу (<c>.cs</c> или <c>.xaml.cs</c>).</param>
    /// <returns>Найденные элементы без объединения по тегу.</returns>
    public IReadOnlyList<ScannedLanguageItem> ScanFile(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var fileResults = new List<ScannedLanguageItem>();
        string pendingComment = string.Empty;
        
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var lineNumber = i + 1;
            
            if (TryParseSameLine(line, filePath, lineNumber, out var sameLineItem))
            {
                fileResults.Add(sameLineItem);
                pendingComment = string.Empty;
                continue;
            }
            
            var commentMatch = LineCommentRegex.Match(line);
            
            if (commentMatch.Success && !ContainsGetItemCall(line))
            {
                pendingComment = commentMatch.Groups[1].Value.Trim();
                continue;
            }
            
            var callMatch = GetItemCallRegex.Match(line);
            
            if (!callMatch.Success)
            {
                if (!string.IsNullOrWhiteSpace(line.Trim()) && !line.TrimStart().StartsWith("//"))
                {
                    pendingComment = string.Empty;
                }
                
                continue;
            }
            
            var tag = ResolveTag(callMatch.Groups[1].Value, callMatch.Groups[2].Value);
            fileResults.Add(new ScannedLanguageItem
            {
                Tag = tag,
                RussianText = pendingComment,
                SourceFile = filePath,
                LineNumber = lineNumber,
            });
            pendingComment = string.Empty;
        }
        
        return fileResults;
    }
    
    private static bool TryParseSameLine(string line, string filePath, int lineNumber, out ScannedLanguageItem item)
    {
        item = null!;
        var match = SameLineCommentRegex.Match(line);
        
        if (!match.Success)
        {
            return false;
        }
        
        item = new ScannedLanguageItem
        {
            Tag = ResolveTag(match.Groups[1].Value, match.Groups[2].Value),
            RussianText = match.Groups[3].Value.Trim(),
            SourceFile = filePath,
            LineNumber = lineNumber,
        };
        
        return true;
    }
    
    private static string ResolveTag(string firstArgument, string secondArgument)
    {
        if (!string.IsNullOrEmpty(secondArgument))
        {
            return secondArgument;
        }
        
        return firstArgument;
    }
    
    private static bool ContainsGetItemCall(string line) => line.Contains("Language.GetItem", StringComparison.Ordinal);
    
    private static IEnumerable<string> EnumerateSourceFiles(string directoryPath)
    {
        return Directory
            .EnumerateFiles(directoryPath, "*.*", SearchOption.AllDirectories)
            .Where(path => SourceExtensions.Any(ext => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
    }
    
    private static IReadOnlyList<ScannedLanguageItem> MergeByTag(IEnumerable<ScannedLanguageItem> items)
    {
        return items
            .GroupBy(i => i.Tag, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var withText = group.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.RussianText));
                var representative = withText ?? group.OrderBy(i => i.SourceFile).ThenBy(i => i.LineNumber).First();
                return new ScannedLanguageItem
                {
                    Tag = representative.Tag,
                    RussianText = group.Select(i => i.RussianText).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)) ?? string.Empty,
                    SourceFile = representative.SourceFile,
                    LineNumber = representative.LineNumber,
                };
            })
            .OrderBy(i => i.Tag, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}