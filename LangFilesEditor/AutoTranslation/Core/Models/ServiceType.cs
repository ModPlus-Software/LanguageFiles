namespace LangFilesEditor.AutoTranslation.Core.Models;

/// <summary>
/// Тип сервиса перевода.
/// </summary>
public enum ServiceType
{
    /// <summary>AI-сервис (нейросеть).</summary>
    AI = 0,
    /// <summary>Не-AI сервис (DeepL и т.п.).</summary>
    NotAI = 1
}