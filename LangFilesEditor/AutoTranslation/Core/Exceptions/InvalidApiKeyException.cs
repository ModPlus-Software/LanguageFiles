namespace LangFilesEditor.AutoTranslation;

/// <summary>
/// Исключение при неверном или истёкшем API-ключе (HTTP 401, 403).
/// </summary>
public class InvalidApiKeyException : Exception
{
    /// <summary>
    /// Создаёт исключение с указанным сообщением.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public InvalidApiKeyException(string message) : base(message) { }
}
