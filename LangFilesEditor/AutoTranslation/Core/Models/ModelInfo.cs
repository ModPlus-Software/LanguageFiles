namespace LangFilesEditor.AutoTranslation.Core.Models;

using System.Globalization;
using System.Text.Json.Serialization;
using Services;
using Structure;

/// <summary>
/// Данные о модели нейросети: имя (для API) и стоимость за 1 млн токенов для отображения в UI.
/// </summary>
public class ModelInfo : ObservableObject
{
    /// <summary>Имя модели для API.</summary>
    [JsonPropertyName("Name")]
    public string Name { get; set; } = "";

    /// <summary>Стоимость за 1 млн токенов (в USD).</summary>
    [JsonPropertyName("CostPerMillionTokens")]
    public decimal? CostPerMillionTokens { get; set; }

    /// <summary>Текст для отображения в UI (имя + стоимость в рублях или долларах).</summary>
    [JsonIgnore]
    public string DisplayText
    {
        get
        {
            if (!CostPerMillionTokens.HasValue)
                return $"{Name} (—)";

            var costPer1K = CostPerMillionTokens.Value / 1000m;
            if (ExchangeRateStore.CurrentRate is { } rate)
                return $"{Name} (₽{FormatCost(costPer1K * rate)}/1k)";

            return $"{Name} (${FormatCost(costPer1K)}/1k)";
        }
    }

    private static string FormatCost(decimal value)
    {
        if (value >= 1) return value.ToString("N2", CultureInfo.InvariantCulture);
        if (value >= 0.01m) return value.ToString("N4", CultureInfo.InvariantCulture);
        return value.ToString("N6", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Вызывает уведомление об изменении DisplayText (например, при загрузке курса).
    /// </summary>
    public void RaiseDisplayTextChanged() => OnPropertyChanged(nameof(DisplayText));
}