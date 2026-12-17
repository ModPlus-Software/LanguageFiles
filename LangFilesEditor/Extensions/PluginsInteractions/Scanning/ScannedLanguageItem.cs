namespace LangFilesEditor.Extensions.PluginsInteractions.Scanning;

/// <summary>
/// Результат разбора одного вызова Language.GetItem в исходниках.
/// </summary>
public sealed class ScannedLanguageItem
{
    /// <summary>
    /// Тег ключа локализации (второй аргумент <c>GetItem</c> или первый, если второй отсутствует).
    /// </summary>
    public required string Tag { get; init; }
    
    /// <summary>
    /// Русский текст из комментария (для ru-RU и Comment).
    /// </summary>
    public string RussianText { get; init; } = string.Empty;
    
    /// <summary>
    /// Полный путь к исходному файлу, где найден вызов.
    /// </summary>
    public required string SourceFile { get; init; }
    
    /// <summary>
    /// Номер строки в файле (нумерация с единицы).
    /// </summary>
    public int LineNumber { get; init; }
}