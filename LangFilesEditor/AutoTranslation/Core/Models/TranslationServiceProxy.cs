namespace LangFilesEditor.AutoTranslation.Core.Models;

using Interfaces;
using LangFilesEditor.AutoTranslation.Settings.Models;

/// <summary>
/// Прокси для ITranslationService. Делегирует вызовы к Settings.CurrentService.
/// При смене сервиса в UI (Settings.CurrentService = ...) прокси автоматически использует новый.
/// Метод Replace позволяет подменить сервис программно.
/// </summary>
public class TranslationServiceProxy : ITranslationService // todo: подумать над нынешней реализацией. Доделать
{
    private readonly Settings _settings;
    private ITranslationService _override;

    /// <param name="settings">Настройки. CurrentService берётся из settings при каждом вызове (если _override == null).</param>
    public TranslationServiceProxy()
    {
        _settings = Settings.Instance;
    }

    /// <param name="initialService">Начальная реализация.</param>
    public TranslationServiceProxy(ITranslationService initialService)
    {
        _override = initialService ?? throw new ArgumentNullException(nameof(initialService));
    }

    private ITranslationService Inner => _override ?? _settings?.CurrentService;

    /// <summary>
    /// Заменить реализацию программно. Null — снова использовать Settings.CurrentService.
    /// </summary>
    public void Replace(ITranslationService newService) => _override = newService;

    /// <inheritdoc />
    public string ApiKey
    {
        get => Inner.ApiKey;
        set { if (Inner != null) Inner.ApiKey = value; }
    }

    /// <inheritdoc />
    public bool SupportsTranslationComments => Inner?.SupportsTranslationComments ?? false;

    /// <inheritdoc />
    public Task<string> Translate(string text, string targetLang = null, bool withComments = false, CancellationToken cancellationToken = default) =>
        Inner.Translate(text, targetLang, withComments, cancellationToken);

    /// <inheritdoc />
    public string GetSourceText(IReadOnlyDictionary<string, string> translationsByLang) =>
        Inner.GetSourceText(translationsByLang);

    /// <inheritdoc />
    public Task<(IReadOnlyDictionary<string, string> Translations, IReadOnlyDictionary<string, string> Comments)> Translate(
        string sourceText,
        IReadOnlyCollection<string> targetLangs,
        bool withComments = false,
        CancellationToken cancellationToken = default) =>
        Inner.Translate(sourceText, targetLangs, withComments, cancellationToken);
}