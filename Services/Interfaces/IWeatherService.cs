using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Podaci o vremenskoj prognozi za jedan dan.
/// </summary>
public class DailyWeather
{
    public DateTime Date { get; set; }
    public double TemperatureMax { get; set; }
    public double TemperatureMin { get; set; }
    public int WeatherCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double WindSpeedMax { get; set; }
    public string Sunrise { get; set; } = string.Empty;
    public string Sunset { get; set; } = string.Empty;
}

/// <summary>
/// Servis za vremensku prognozu.
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Učitava vremensku prognozu za narednih 16 dana.
    /// </summary>
    Task<List<DailyWeather>> GetForecastAsync();

    /// <summary>
    /// Vraća prognozu za određeni datum ako postoji.
    /// </summary>
    DailyWeather? GetWeatherForDate(DateTime date);

    /// <summary>
    /// Postavlja grad za prognozu i osvežava podatke.
    /// </summary>
    Task SetCityAsync(CityInfo city);

    /// <summary>
    /// Postavlja interval osvežavanja u satima.
    /// </summary>
    void SetRefreshInterval(int hours);

    /// <summary>
    /// Vraća listu svih dostupnih gradova.
    /// </summary>
    List<CityInfo> GetAvailableCities();

    /// <summary>
    /// Vraća trenutno izabrani grad.
    /// </summary>
    string GetCurrentCity();

    /// <summary>
    /// Forsira osvežavanje prognoze.
    /// </summary>
    Task RefreshForecastAsync();
}
