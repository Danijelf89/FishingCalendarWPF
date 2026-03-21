using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.Services;

/// <summary>
/// Servis za vremensku prognozu koristeći Open-Meteo API.
/// </summary>
public class WeatherService : IWeatherService
{
    private readonly ILogger<WeatherService> _logger;
    private readonly HttpClient _httpClient;
    private List<DailyWeather> _forecast = [];
    private DateTime _lastFetch = DateTime.MinValue;

    // Novi Sad koordinate
    private const double Latitude = 45.2671;
    private const double Longitude = 19.8335;
    private const string Timezone = "Europe/Belgrade";

    public WeatherService(ILogger<WeatherService> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<List<DailyWeather>> GetForecastAsync()
    {
        // Cache za 1 sat
        if (_forecast.Count > 0 && DateTime.Now - _lastFetch < TimeSpan.FromHours(1))
        {
            return _forecast;
        }

        try
        {
            var url = $"https://api.open-meteo.com/v1/forecast?" +
                $"latitude={Latitude}&longitude={Longitude}" +
                $"&daily=temperature_2m_max,temperature_2m_min,weather_code,wind_speed_10m_max,sunrise,sunset" +
                $"&timezone={System.Uri.EscapeDataString(Timezone)}" +
                $"&forecast_days=16";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<OpenMeteoResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (data?.Daily != null)
            {
                _forecast.Clear();

                for (int i = 0; i < data.Daily.Time.Count; i++)
                {
                    var date = DateTime.Parse(data.Daily.Time[i]);
                    var weatherCode = data.Daily.WeatherCode.Count > i ? data.Daily.WeatherCode[i] : 0;

                    var sunrise = data.Daily.Sunrise.Count > i ? data.Daily.Sunrise[i] : "";
                    var sunset = data.Daily.Sunset.Count > i ? data.Daily.Sunset[i] : "";

                    _forecast.Add(new DailyWeather
                    {
                        Date = date,
                        TemperatureMax = data.Daily.TemperatureMax.Count > i ? data.Daily.TemperatureMax[i] : 0,
                        TemperatureMin = data.Daily.TemperatureMin.Count > i ? data.Daily.TemperatureMin[i] : 0,
                        WeatherCode = weatherCode,
                        Description = GetWeatherDescription(weatherCode),
                        Icon = GetWeatherIcon(weatherCode),
                        WindSpeedMax = data.Daily.WindSpeedMax.Count > i ? data.Daily.WindSpeedMax[i] : 0,
                        Sunrise = !string.IsNullOrEmpty(sunrise) ? DateTime.Parse(sunrise).ToString("HH:mm") : "",
                        Sunset = !string.IsNullOrEmpty(sunset) ? DateTime.Parse(sunset).ToString("HH:mm") : ""
                    });
                }

                _lastFetch = DateTime.Now;
                _logger.LogInformation("Učitana vremenska prognoza za {Count} dana", _forecast.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri učitavanju vremenske prognoze");
        }

        return _forecast;
    }

    public DailyWeather? GetWeatherForDate(DateTime date)
    {
        return _forecast.FirstOrDefault(w => w.Date.Date == date.Date);
    }

    private static string GetWeatherDescription(int code)
    {
        return code switch
        {
            0 => "Vedro",
            1 or 2 or 3 => "Delimično oblačno",
            45 or 48 => "Magla",
            51 or 53 or 55 => "Rosulja",
            56 or 57 => "Ledena rosulja",
            61 or 63 or 65 => "Kiša",
            66 or 67 => "Ledena kiša",
            71 or 73 or 75 => "Sneg",
            77 => "Snežna zrna",
            80 or 81 or 82 => "Pljuskovi",
            85 or 86 => "Snežni pljuskovi",
            95 => "Grmljavina",
            96 or 99 => "Grmljavina sa gradom",
            _ => "Nepoznato"
        };
    }

    private static string GetWeatherIcon(int code)
    {
        // Koristi Segoe Fluent Icons simbole koji se mogu obojiti
        return code switch
        {
            0 => "☀",            // Vedro - sunce
            1 => "🌤",           // Pretežno vedro
            2 or 3 => "☁",       // Delimično oblačno
            45 or 48 => "🌫",    // Magla
            51 or 53 or 55 => "🌦", // Rosulja
            61 or 63 or 65 => "🌧", // Kiša
            56 or 57 or 66 or 67 => "🌨", // Ledena kiša
            71 or 73 or 75 => "❄",  // Sneg
            77 => "🌨",           // Snežna zrna
            80 or 81 or 82 => "⛈", // Pljuskovi
            85 or 86 => "🌨",     // Snežni pljuskovi
            95 => "⚡",           // Grmljavina
            96 or 99 => "⛈",     // Grmljavina sa gradom
            _ => "🌡"            // Nepoznato
        };
    }

    /// <summary>
    /// Vraća boju za vremensku ikonicu.
    /// </summary>
    public static string GetWeatherColor(int code)
    {
        return code switch
        {
            0 => "#FFD54F",        // Žuta - sunce
            1 => "#FFE082",        // Svetlo žuta
            2 or 3 => "#90A4AE",   // Siva - oblačno
            45 or 48 => "#78909C", // Plavo-siva - magla
            51 or 53 or 55 => "#42A5F5", // Svetlo plava - rosulja
            61 or 63 or 65 => "#2196F3", // Plava - kiša
            56 or 57 or 66 or 67 => "#90CAF9", // Svetlo plava - sneg
            71 or 73 or 75 => "#B3E5FC", // Bela-plava - sneg
            77 => "#90CAF9",
            80 or 81 or 82 => "#455A64", // Tamno siva - oluja
            85 or 86 => "#90CAF9",
            95 => "#FFEB3B",        // Žuta - munja
            96 or 99 => "#455A64",
            _ => "#9E9E9E"
        };
    }
}

// Open-Meteo API response models
public class OpenMeteoResponse
{
    [JsonPropertyName("daily")]
    public DailyData? Daily { get; set; }
}

public class DailyData
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = [];

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = [];

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = [];

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = [];

    [JsonPropertyName("wind_speed_10m_max")]
    public List<double> WindSpeedMax { get; set; } = [];

    [JsonPropertyName("sunrise")]
    public List<string> Sunrise { get; set; } = [];

    [JsonPropertyName("sunset")]
    public List<string> Sunset { get; set; } = [];
}
