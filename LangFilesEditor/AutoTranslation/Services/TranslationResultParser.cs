namespace LangFilesEditor.AutoTranslation.Services;

using Utils;
using System.Text.Json;

/// <summary>
/// Парсинг JSON-ответов от AI и DeepL.
/// </summary>
public static class TranslationResultParser
{
    /// <summary>
    /// Парсит JSON-ответ с переводами (без комментариев).
    /// </summary>
    /// <param name="json">JSON-строка ответа.</param>
    /// <returns>Словарь переводов по языкам или null при ошибке.</returns>
    public static Dictionary<string, string> ParseTranslations(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("translations", out var trans))
                return null;

            var dict = new Dictionary<string, string>();
            foreach (var lang in Constants.Order)
            {
                if (!Constants.ToShort.TryGetValue(lang, out var key))
                    continue;
                if (trans.TryGetProperty(key, out var prop))
                    dict[lang] = prop.GetString() ?? "";
            }
            return dict;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Парсит JSON-ответ с переводами и комментариями.
    /// </summary>
    /// <param name="json">JSON-строка ответа.</param>
    /// <returns>Кортеж (переводы, комментарии) или null при ошибке.</returns>
    public static (Dictionary<string, string> Translations, Dictionary<string, string> Comments)? ParseTranslationsWithComments(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("translations", out var trans))
                return null;

            var transDict = new Dictionary<string, string>();
            var commentDict = new Dictionary<string, string>();
            foreach (var lang in Constants.Order)
            {
                if (!Constants.ToShort.TryGetValue(lang, out var key))
                    continue;
                if (trans.TryGetProperty(key, out var prop))
                {
                    transDict[lang] = prop.TryGetProperty("text", out var t) ? t.GetString() ?? "" : "";
                    if (prop.TryGetProperty("comment", out var c))
                        commentDict[lang] = c.GetString() ?? "";
                }
            }
            return (transDict, commentDict);
        }
        catch
        {
            return null;
        }
    }
}