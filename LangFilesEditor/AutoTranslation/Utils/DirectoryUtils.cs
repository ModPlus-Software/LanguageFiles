namespace LangFilesEditor.AutoTranslation.Utils;

using System.IO;
using System.Reflection;

/// <summary>
/// Утилиты для работы с путями к папкам проекта.
/// </summary>
public static class DirectoryUtils
{
    /// <summary>
    /// Возвращает путь к папке AutoTranslation внутри проекта.
    /// </summary>
    /// <returns>Абсолютный путь.</returns>
    public static string GetAutoTranslationDirectory() => Path.Combine(GetSolutionDirectory(), "AutoTranslation");
    
    private static string GetSolutionDirectory()
    {
        var executingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var parent = Directory.GetParent(executingDirectory!);
        while (parent!.Name != "LanguageFiles" && parent.Name != "Core_LanguageFiles")
            parent = Directory.GetParent(parent.FullName);
        return Path.Combine(parent.FullName, "LangFilesEditor");
    }
}