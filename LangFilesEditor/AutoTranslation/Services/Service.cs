namespace LangFilesEditor.AutoTranslation.Services;

using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AutoTranslation;
using Core.Interfaces;
using Core.Models;
using Utils;

/// <summary>
/// Базовый класс сервиса перевода (DeepL, AI и т.п.). Реализует ITranslationService.
/// </summary>
public class Service : ITranslationService
{
    [JsonPropertyName("ApiKey")]
    [JsonInclude]
    protected string _apiKey;

    [JsonPropertyName("URI")]
    [JsonInclude]
    protected Uri _apiBaseUri;

    [JsonPropertyName("Service name")]
    [JsonInclude]
    protected string _name;

    /// <summary>
    /// Тип сервиса (Generic, AI и т.п.).
    /// </summary>
    [JsonPropertyName("Type")]
    [JsonInclude]
    public virtual string ServiceType { get; protected set; } = "Generic";

    protected RequestMaker _requestMaker;

    /// <summary>
    /// Имя сервиса для отображения в UI.
    /// </summary>
    public string Name => _name ?? "";

    /// <inheritdoc />
    [JsonIgnore]
    public virtual string ApiKey
    {
        get => _apiKey ?? "";
        set => _apiKey = value ?? "";
    }

    /// <summary>
    /// Создаёт сервис с указанными параметрами.
    /// </summary>
    /// <param name="apiKey">API-ключ.</param>
    /// <param name="apiBaseUri">Базовый URI API.</param>
    /// <param name="name">Имя сервиса.</param>
    public Service(string apiKey, Uri apiBaseUri, string name)
    {
        _apiKey = apiKey ?? "";
        _apiBaseUri = apiBaseUri;
        _name = name ?? "";
    }

    /// <summary>
    /// Создаёт пустой сервис (для десериализации JSON).
    /// </summary>
    public Service()
    {
        _apiKey = "";
        _name = "";
    }

    /// <inheritdoc />
    [JsonIgnore]
    public virtual bool SupportsTranslationComments => false;

    /// <inheritdoc />
    [JsonIgnore]
    public virtual IReadOnlyList<ModelInfo> Models => [];

    /// <inheritdoc />
    public virtual async Task<string> Translate(string text, string targetLang = null, bool withComments = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(targetLang)) return null;
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("DeepL-Auth-Key", ApiKey);
        var body = new { text = new[] { text }, target_lang = targetLang, source_lang = "RU" };
        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var resp = await client.PostAsync(_apiBaseUri, content, cancellationToken);
        var bodyStr = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
        {
            if (resp.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
                throw new InvalidApiKeyException($"API-ключ неверный или истёк. HTTP {(int)resp.StatusCode}");
            throw new HttpRequestException($"DeepL: {(int)resp.StatusCode} {bodyStr}");
        }
        using var doc = JsonDocument.Parse(bodyStr);
        if (doc.RootElement.TryGetProperty("translations", out var arr) && arr.GetArrayLength() > 0)
            return arr[0].TryGetProperty("text", out var t) ? t.GetString() : null;
        return null;
    }

    /// <inheritdoc />
    public virtual string GetSourceText(IReadOnlyDictionary<string, string> translationsByLang) =>
        translationsByLang != null && translationsByLang.TryGetValue(Constants.RussianLanguageCode, out var v) ? v ?? "" : "";

    /// <inheritdoc />
    public virtual async Task<(IReadOnlyDictionary<string, string> Translations, IReadOnlyDictionary<string, string> Comments)> Translate(
        string sourceText,
        IReadOnlyCollection<string> targetLangs,
        bool withComments = false,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, string>();
        foreach (var lang in targetLangs ?? [])
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!Constants.ToDeepL.TryGetValue(lang, out var deeplCode))
                continue;
            var translated = await Translate(sourceText, deeplCode, false, cancellationToken);
            if (translated != null)
                result[lang] = translated;
        }
        return (result, null);
    }
}