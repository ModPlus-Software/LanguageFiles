namespace LangFilesEditor.AutoTranslation.Services;

using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Utils;
using Core.Models;

/// <summary>
/// AI-сервис перевода. Использует JSON Schema для структурированного ответа.
/// </summary>
public class AIService : Service
{
    [JsonPropertyName("Models")]
    [JsonInclude]
    [JsonConverter(typeof(ModelInfoListConverter))]
    private List<ModelInfo> _models;

    [JsonPropertyName("Prompt")]
    [JsonInclude]
    private object _request;

    [JsonPropertyName("PromptWithComments")]
    [JsonInclude]
    private object _requestWithComments;

    private string _currentModel = "";

    /// <inheritdoc />
    [JsonIgnore]
    public override bool SupportsTranslationComments => true;

    /// <inheritdoc />
    [JsonIgnore]
    public override IReadOnlyList<ModelInfo> Models => _models ?? [];

    /// <summary>
    /// Текущая выбранная модель нейросети.
    /// </summary>
    [JsonIgnore]
    public string CurrentModel
    {
        get => _currentModel ?? "";
        set => _currentModel = value ?? "";
    }

    /// <summary>
    /// Создаёт AI-сервис с указанными параметрами.
    /// </summary>
    /// <param name="apiKey">API-ключ.</param>
    /// <param name="apiBaseUri">Базовый URI API.</param>
    /// <param name="name">Имя сервиса.</param>
    /// <param name="models">Доступные модели.</param>
    /// <param name="request">Инструкции для запроса без комментариев.</param>
    /// <param name="requestWithComments">Инструкции для запроса с комментариями (опционально).</param>
    public AIService(string apiKey, Uri apiBaseUri, string name, List<ModelInfo> models, object request, object requestWithComments = null)
        : base(apiKey, apiBaseUri, name)
    {
        _models = models ?? new List<ModelInfo>();
        _request = request;
        _requestWithComments = requestWithComments;
        _requestMaker = new RequestMaker();
        _currentModel = _models.Count > 0 ? _models[0].Name : "";
    }

    /// <summary>
    /// Создаёт пустой AI-сервис (для десериализации JSON).
    /// </summary>
    public AIService()
    {
        _models = new List<ModelInfo>();
        _request = new object();
        _requestWithComments = new object();
        _requestMaker = new RequestMaker();
    }

    /// <inheritdoc />
    public override async Task<string> Translate(string text, string targetLang = null, bool withComments = false, CancellationToken cancellationToken = default)
    {
        using var http = new HttpClient();
        http.BaseAddress = _apiBaseUri;
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        var instructions = withComments && _requestWithComments != null ? _requestWithComments : _request;
        var reqJson = JsonSerializer.Serialize(_requestMaker.GetRequest(instructions, text, _currentModel, withComments));
        var content = new StringContent(reqJson, Encoding.UTF8, "application/json");

        var resp = await http.PostAsync(Constants.AiApiResponsesEndpoint, content, cancellationToken);
        var body = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
        {
            if (resp.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
                throw new InvalidApiKeyException($"API-ключ неверный или истёк. HTTP {(int)resp.StatusCode}");
            return null;
        }
        return GetTranslationFromJson(body);
    }

    /// <inheritdoc />
    public override string GetSourceText(IReadOnlyDictionary<string, string> translationsByLang) =>
        translationsByLang?.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? "";

    /// <inheritdoc />
    public override async Task<(IReadOnlyDictionary<string, string> Translations, IReadOnlyDictionary<string, string> Comments)> Translate(
        string sourceText,
        IReadOnlyCollection<string> targetLangs,
        bool withComments = false,
        CancellationToken cancellationToken = default)
    {
        var result = await Translate(sourceText, (string)null, withComments, cancellationToken);
        if (string.IsNullOrEmpty(result))
            return (new Dictionary<string, string>(), null);

        if (withComments)
        {
            var parsed = TranslationResultParser.ParseTranslationsWithComments(result);
            return parsed.HasValue
                ? (parsed.Value.Translations, parsed.Value.Comments)
                : (new Dictionary<string, string>(), null);
        }
        var translations = TranslationResultParser.ParseTranslations(result);
        return (translations ?? new Dictionary<string, string>(), null);
    }

    /// <summary>
    /// Вызывается при загрузке курса валют. Обновляет отображаемую стоимость моделей.
    /// </summary>
    public void OnExchangeRatesLoaded()
    {
        foreach (var m in Models)
            m.RaiseDisplayTextChanged();
    }

    private static string GetTranslationFromJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        foreach (var outItem in doc.RootElement.GetProperty("output").EnumerateArray())
        {
            if (!outItem.TryGetProperty("content", out var contentArr))
                continue;
            foreach (var c in contentArr.EnumerateArray())
            {
                if (c.GetProperty("type").GetString() == "output_text")
                    return c.GetProperty("text").GetString();
            }
        }
        return null;
    }
}
