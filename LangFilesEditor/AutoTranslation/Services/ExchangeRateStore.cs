namespace LangFilesEditor.AutoTranslation.Services;

using System.Globalization;
using System.Net.Http;
using System.Xml.Linq;

/// <summary>
/// Курс USD→RUB. null — получить не удалось, показываем в долларах.
/// </summary>
public static class ExchangeRateStore
{
    private static decimal? _currentRate;

    /// <summary>
    /// Текущий курс USD→RUB. null — курс не загружен, отображаем в долларах.
    /// </summary>
    public static decimal? CurrentRate
    {
        get => _currentRate;
        private set
        {
            if (_currentRate == value) return;
            _currentRate = value;
            RateLoaded?.Invoke(null, EventArgs.Empty);
        }
    }

    /// <summary>Событие: курс загружен (подписка для обновления UI).</summary>
    public static event EventHandler RateLoaded;

    /// <summary>
    /// Асинхронно загружает курс USD→RUB из внешних источников.
    /// </summary>
    public static async Task LoadUsdToRubRateAsync()
    {
        var rate = await TryFetchFromInternationalAsync();
        if (rate.HasValue)
        {
            CurrentRate = rate;
            return;
        }
        rate = await TryFetchFromRussiaAsync();
        CurrentRate = rate.HasValue ? rate : null;
    }

    private static async Task<decimal?> TryFetchFromInternationalAsync()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var json = await client.GetStringAsync("https://open.er-api.com/v6/latest/USD");
            var doc = System.Text.Json.JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("result", out var result) && result.GetString() == "success"
                && doc.RootElement.TryGetProperty("rates", out var rates) && rates.TryGetProperty("RUB", out var rub))
                return rub.GetDecimal();
        }
        catch { }
        return null;
    }

    private static async Task<decimal?> TryFetchFromRussiaAsync()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var xml = await client.GetStringAsync("https://www.cbr.ru/scripts/XML_daily.asp");
            var doc = XDocument.Parse(xml);
            var usd = doc.Descendants("Valute").FirstOrDefault(v => v.Element("CharCode")?.Value == "USD");
            if (usd?.Element("Value")?.Value is { } valueStr)
            {
                var normalized = valueStr.Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
                return decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var rate)
                    ? rate : null;
            }
        }
        catch { }
        return null;
    }
}
