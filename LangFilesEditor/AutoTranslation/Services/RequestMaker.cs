namespace LangFilesEditor.AutoTranslation.Services;

/// <summary>
/// Формирует JSON-запрос для AI API.
/// </summary>
public class RequestMaker
{
    private static readonly object languages = new
    {
        type = "object",
        additionalProperties = false,
        properties = new
        {
            de = new { type = "string" },
            en = new { type = "string" },
            es = new { type = "string" },
            ru = new { type = "string" },
            uk = new { type = "string" },
            zh = new { type = "string" }
        },
        required = new[] { "de", "en", "es", "ru", "uk", "zh" }
    };

    private static readonly object langWithComment = new
    {
        type = "object",
        additionalProperties = false,
        properties = new
        {
            text = new { type = "string" },
            comment = new { type = "string", description = "пояснение к переводу на русском, макс. 250 символов", maxLength = 250 }
        },
        required = new[] { "text", "comment" }
    };

    private static readonly object languagesWithComments = new
    {
        type = "object",
        additionalProperties = false,
        properties = new
        {
            de = langWithComment,
            en = langWithComment,
            es = langWithComment,
            ru = langWithComment,
            uk = langWithComment,
            zh = langWithComment
        },
        required = new[] { "de", "en", "es", "ru", "uk", "zh" }
    };

    private static readonly object schema = new
    {
        type = "object",
        additionalProperties = false,
        properties = new { translations = languages },
        required = new[] { "translations" }
    };

    private static readonly object schemaWithComments = new
    {
        type = "object",
        additionalProperties = false,
        properties = new { translations = languagesWithComments },
        required = new[] { "translations" }
    };

    private static readonly object Format = new { type = "json_schema", name = "five_language_translation", strict = true, schema };
    private static readonly object FormatWithComments = new { type = "json_schema", name = "five_language_translation_with_comments", strict = true, schema = schemaWithComments };

    /// <summary>
    /// Формирует объект запроса для AI API.
    /// </summary>
    /// <param name="instructions">Инструкции (промпт).</param>
    /// <param name="input">Входной текст.</param>
    /// <param name="model">Модель.</param>
    /// <param name="withComments">Использовать схему с комментариями.</param>
    /// <returns>Объект для сериализации в JSON.</returns>
    public object GetRequest(object instructions, object input, object model, bool withComments = false)
    {
        return new
        {
            model,
            instructions,
            input,
            text = new { format = withComments ? FormatWithComments : Format }
        };
    }
}