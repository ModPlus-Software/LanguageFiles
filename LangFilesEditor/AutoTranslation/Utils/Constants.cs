namespace LangFilesEditor.AutoTranslation.Utils;

using System.IO;

/// <summary>
/// Константы модуля авто-перевода.
/// </summary>
public static class Constants
{
    /// <summary>Максимальное число параллельных запросов перевода.</summary>
    public const int MaxConcurrentTranslationRequests = 8;
    /// <summary>Код русского языка.</summary>
    public const string RussianLanguageCode = "ru-RU";
    /// <summary>Endpoint API для AI-ответов.</summary>
    public const string AiApiResponsesEndpoint = "v1/responses";

    /// <summary>Порядок языков в UI и JSON.</summary>
    public static readonly IReadOnlyList<string> Order = ["ru-RU", "uk-UA", "en-US", "de-DE", "es-ES", "zh-CN"];

    /// <summary>Сопоставление полных кодов языков и коротких (ru-RU → ru).</summary>
    public static readonly IReadOnlyDictionary<string, string> ToShort = new Dictionary<string, string>
    {
        ["ru-RU"] = "ru", ["uk-UA"] = "uk", ["en-US"] = "en", ["de-DE"] = "de", ["es-ES"] = "es", ["zh-CN"] = "zh"
    };

    /// <summary>Сопоставление кодов языков и кодов DeepL.</summary>
    public static readonly IReadOnlyDictionary<string, string> ToDeepL = new Dictionary<string, string>
    {
        ["ru-RU"] = "RU", ["uk-UA"] = "UK", ["en-US"] = "EN-US", ["de-DE"] = "DE", ["es-ES"] = "ES", ["zh-CN"] = "ZH"
    };

    /// <summary>Путь к файлу настроек по умолчанию.</summary>
    public static readonly string SavesStandardPath =
        Path.Combine(DirectoryUtils.GetAutoTranslationDirectory(), "Settings.json");

    /// <summary>Путь к папке Saves с JSON-файлами сервисов.</summary>
    public static readonly string SavesFolderPath =
        Path.Combine(DirectoryUtils.GetAutoTranslationDirectory(), "Settings", "Saves");
    
    /// <summary>Суффикс имени элемента перевода.</summary>
    public static readonly string TranslationItemPostfix = "Translation";
}