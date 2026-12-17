namespace LangFilesEditor.AutoTranslation.Core.Models;

/// <summary>
/// Аргументы события требования API-ключа.
/// </summary>
public class ApiKeyRequiredEventArgs : EventArgs
{
    /// <summary>Сообщение об ошибке.</summary>
    public string Message { get; }

    /// <summary>
    /// Создаёт аргументы события требования API-ключа.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public ApiKeyRequiredEventArgs(string message)
    {
        Message = message ?? "";
    }
}
