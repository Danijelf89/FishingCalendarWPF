using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using FishingCalendar.Models;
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
    private CityInfo _currentCity;
    private int _refreshIntervalHours = 6;
    private const string Timezone = "Europe/Belgrade";

    // Lista većih gradova u Srbiji i Hrvatskoj
    private static readonly List<CityInfo> _serbianCities =
    [
        // Srbija
        new CityInfo("Novi Sad", 45.2671, 19.8335),
        new CityInfo("Beograd", 44.7866, 20.4489),
        new CityInfo("Niš", 43.3209, 21.8958),
        new CityInfo("Kragujevac", 44.0128, 20.9114),
        new CityInfo("Subotica", 46.1003, 19.6658),
        new CityInfo("Zrenjanin", 45.3816, 20.3826),
        new CityInfo("Pančevo", 44.8708, 20.6403),
        new CityInfo("Čačak", 43.8914, 20.3497),
        new CityInfo("Kraljevo", 43.7257, 20.6894),
        new CityInfo("Smederevo", 44.6628, 20.9272),
        new CityInfo("Leskovac", 42.9981, 21.9461),
        new CityInfo("Valjevo", 44.2767, 19.8914),
        new CityInfo("Kruševac", 43.5800, 21.3269),
        new CityInfo("Vranje", 42.5514, 21.9003),
        new CityInfo("Šabac", 44.7558, 19.6942),
        new CityInfo("Užice", 43.8586, 19.8489),
        new CityInfo("Sombor", 45.7736, 19.1125),
        new CityInfo("Požarevac", 44.6217, 21.1869),
        new CityInfo("Pirot", 43.1531, 22.5856),
        new CityInfo("Zaječar", 43.9042, 22.2858),
        new CityInfo("Kikinda", 45.8297, 20.4653),
        new CityInfo("Sremska Mitrovica", 44.9764, 19.6125),
        new CityInfo("Jagodina", 43.9772, 21.2611),
        new CityInfo("Vršac", 45.1167, 21.3033),
        new CityInfo("Bor", 44.0747, 22.0969),
        new CityInfo("Prokuplje", 43.2342, 21.5878),
        new CityInfo("Loznica", 44.5336, 19.2261),
        new CityInfo("Prijepolje", 43.3833, 19.6500),
        new CityInfo("Novi Pazar", 43.1367, 20.5122),
        new CityInfo("Aranđelovac", 44.3061, 20.5564),

        // Hrvatska
        new CityInfo("Zagreb", 45.8150, 15.9819),
        new CityInfo("Split", 43.5081, 16.4402),
        new CityInfo("Rijeka", 45.3271, 14.4422),
        new CityInfo("Osijek", 45.5550, 18.6955),
        new CityInfo("Zadar", 44.1194, 15.2314),
        new CityInfo("Pula", 44.8666, 13.8496),
        new CityInfo("Slavonski Brod", 45.1603, 18.0156),
        new CityInfo("Karlovac", 45.4929, 15.5553),
        new CityInfo("Varaždin", 46.3057, 16.3366),
        new CityInfo("Šibenik", 43.7350, 15.8952),
        new CityInfo("Sisak", 45.4658, 16.3725),
        new CityInfo("Dubrovnik", 42.6507, 18.0944),
        new CityInfo("Bjelovar", 45.8986, 16.8489),
        new CityInfo("Koprivnica", 46.1628, 16.8272),
        new CityInfo("Vukovar", 45.3517, 18.9986),
        new CityInfo("Požega", 45.3403, 17.6858),
        new CityInfo("Vinkovci", 45.2883, 18.8050),
        new CityInfo("Čakovec", 46.3844, 16.4339),
        new CityInfo("Makarska", 43.2969, 17.0178),
        new CityInfo("Rovinj", 45.0811, 13.6387)
    ];

    public WeatherService(ILogger<WeatherService> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
        _currentCity = _serbianCities.First(c => c.Name == "Novi Sad");
    }

    public List<CityInfo> GetAvailableCities() => _serbianCities.OrderBy(c => c.Name).ToList();

    public string GetCurrentCity() => _currentCity.Name;

    public async Task SetCityAsync(CityInfo city)
    {
        var cityChanged = _currentCity.Name != city.Name;
        _currentCity = city;

        if (cityChanged)
        {
            _lastFetch = DateTime.MinValue; // Force refresh
            _logger.LogInformation("Grad promenjen na: {City}", city.Name);
        }

        // Always fetch if we don't have data
        if (_forecast.Count == 0 || cityChanged)
        {
            await RefreshForecastAsync();
        }
    }

    public void SetRefreshInterval(int hours)
    {
        _refreshIntervalHours = hours;
        _logger.LogInformation("Interval osvežavanja postavljen na {Hours} sati", hours);
    }

    public async Task RefreshForecastAsync()
    {
        _lastFetch = DateTime.MinValue; // Force refresh
        await GetForecastAsync();
    }

    public async Task<List<DailyWeather>> GetForecastAsync()
    {
        // Cache based on configured interval
        if (_forecast.Count > 0 && DateTime.Now - _lastFetch < TimeSpan.FromHours(_refreshIntervalHours))
        {
            return _forecast;
        }

        try
        {
            var url = $"https://api.open-meteo.com/v1/forecast?" +
                $"latitude={_currentCity.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                $"&longitude={_currentCity.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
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
