namespace LangFilesEditor.AutoTranslation.Core.Interfaces;

/// <summary>
/// Интерфейс сервиса перевода (AI, DeepL и т.п.).
/// </summary>
public interface ITranslationService
{
    /// <summary>
    /// API-ключ сервиса. Может быть пустым до первого использования (исключение: API key и модель для AI).
    /// </summary>
    string ApiKey { get; set; }

    /// <summary>
    /// Поддерживает ли сервис перевод с комментариями.
    /// </summary>
    bool SupportsTranslationComments { get; }

    /// <summary>
    /// Перевести текст.
    /// </summary>
    Task<string> Translate(string text, string targetLang = null, bool withComments = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Перевести текст на указанные языки. Возвращает словарь переводов и опционально комментарии.
    /// </summary>
    Task<(IReadOnlyDictionary<string, string> Translations, IReadOnlyDictionary<string, string> Comments)> Translate(
        string sourceText,
        IReadOnlyCollection<string> targetLangs,
        bool withComments = false,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Получить исходный текст для перевода из значений по языкам.
    /// </summary>
    string GetSourceText(IReadOnlyDictionary<string, string> translationsByLang); // todo: мб в этом нет необходимости

}