using CommunityToolkit.Mvvm.ComponentModel;
using FishingCalendar.Models;

namespace FishingCalendar.ViewModels;

/// <summary>
/// ViewModel za jedan dan u kalendaru.
/// </summary>
public partial class CalendarDayViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime _date;

    [ObservableProperty]
    private int _dayNumber;

    [ObservableProperty]
    private List<FishDayItem> _fishItems = [];

    [ObservableProperty]
    private bool _isToday;

    [ObservableProperty]
    private bool _isCurrentMonth;

    [ObservableProperty]
    private bool _hasFish;

    [ObservableProperty]
    private bool _hasAllowedFish;

    [ObservableProperty]
    private bool _hasFavoriteFish;

    [ObservableProperty]
    private string _fishSummary = string.Empty;

    [ObservableProperty]
    private int _allowedCount;

    [ObservableProperty]
    private int _closedSeasonCount;

    [ObservableProperty]
    private int _protectedCount;

    [ObservableProperty]
    private bool _hasDiaryEntry;

    // Weather properties
    [ObservableProperty]
    private bool _hasWeather;

    [ObservableProperty]
    private string _weatherIcon = string.Empty;

    [ObservableProperty]
    private string _weatherDescription = string.Empty;

    [ObservableProperty]
    private string _temperatureDisplay = string.Empty;

    [ObservableProperty]
    private double _temperatureMax;

    [ObservableProperty]
    private double _temperatureMin;

    [ObservableProperty]
    private double _windSpeed;

    [ObservableProperty]
    private string _sunrise = string.Empty;

    [ObservableProperty]
    private string _sunset = string.Empty;

    public List<string> Fish => FishItems.Select(f => f.Name).ToList();

    public CalendarDayViewModel(
        DateTime date,
        List<FishDayItem> fishItems,
        IEnumerable<string> favoriteFish,
        DateTime currentMonth,
        bool hasDiaryEntry = false)
    {
        Date = date;
        DayNumber = date.Day;
        FishItems = fishItems;
        IsToday = date.Date == DateTime.Today;
        IsCurrentMonth = date.Month == currentMonth.Month && date.Year == currentMonth.Year;
        HasFish = fishItems.Count > 0;
        HasDiaryEntry = hasDiaryEntry;

        // Izračunaj statuse
        AllowedCount = fishItems.Count(f => f.Status == FishingStatus.Allowed);
        ClosedSeasonCount = fishItems.Count(f => f.Status == FishingStatus.ClosedSeason);
        ProtectedCount = fishItems.Count(f => f.Status == FishingStatus.Protected);

        HasAllowedFish = AllowedCount > 0;

        var favorites = favoriteFish.ToHashSet(StringComparer.OrdinalIgnoreCase);
        HasFavoriteFish = fishItems.Any(f =>
            f.Status == FishingStatus.Allowed &&
            (favorites.Count == 0 || favorites.Contains(f.Name)));

        // Generiši sažetak
        var allowedFish = fishItems.Where(f => f.Status == FishingStatus.Allowed).ToList();
        FishSummary = allowedFish.Count switch
        {
            0 => fishItems.Count > 0 ? "(lovostaj)" : string.Empty,
            1 => allowedFish[0].Name,
            2 => $"{allowedFish[0].Name}, {allowedFish[1].Name}",
            _ => $"{allowedFish[0].Name} +{allowedFish.Count - 1}"
        };
    }

    /// <summary>
    /// Postavlja podatke o vremenskoj prognozi.
    /// </summary>
    public void SetWeather(string icon, string description, double tempMax, double tempMin, double windSpeed, string sunrise, string sunset)
    {
        HasWeather = true;
        WeatherIcon = icon;
        WeatherDescription = description;
        TemperatureMax = tempMax;
        TemperatureMin = tempMin;
        TemperatureDisplay = $"{tempMax:F0}°/{tempMin:F0}°";
        WindSpeed = windSpeed;
        Sunrise = sunrise;
        Sunset = sunset;
    }
}

/// <summary>
/// Predstavlja ribu za određeni dan sa statusom.
/// </summary>
public class FishDayItem
{
    public string Name { get; set; } = string.Empty;
    public FishingStatus Status { get; set; }

    public bool IsAllowed => Status == FishingStatus.Allowed;
    public bool IsClosedSeason => Status == FishingStatus.ClosedSeason;
    public bool IsProtected => Status == FishingStatus.Protected;
}
