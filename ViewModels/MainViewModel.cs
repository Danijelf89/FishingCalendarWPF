using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.ViewModels;

/// <summary>
/// Filter opcije za prikaz riba u kalendaru.
/// </summary>
public enum FishFilterOption
{
    ShowAll,           // Prikaži sve
    AllowedOnly,       // Samo ribe koje se love (nisu u lovostaju)
    ClosedSeasonOnly   // Samo ribe u lovostaju
}

/// <summary>
/// Glavni ViewModel za stranicu kalendara.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ILogger<MainViewModel> _logger;
    private readonly IDataService _dataService;
    private readonly ISettingsService _settingsService;
    private readonly IFishSpeciesService _fishSpeciesService;
    private readonly IDiaryService _diaryService;
    private readonly IWeatherService _weatherService;

    private static readonly CultureInfo SerbianCulture = new("sr-Latn-RS");

    [ObservableProperty]
    private DateTime _currentMonth = DateTime.Today;

    [ObservableProperty]
    private string _monthYearDisplay = string.Empty;

    [ObservableProperty]
    private ObservableCollection<CalendarDayViewModel> _days = [];

    [ObservableProperty]
    private CalendarDayViewModel? _selectedDay;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isDayDialogOpen;

    [ObservableProperty]
    private FishFilterOption _selectedFilter = FishFilterOption.ShowAll;

    [ObservableProperty]
    private int _selectedFilterIndex = 0;

    [ObservableProperty]
    private int _dialogFilterIndex = 0;

    [ObservableProperty]
    private ObservableCollection<FishDayItem> _filteredDialogFish = [];

    // Weather dialog
    [ObservableProperty]
    private bool _isWeatherDialogOpen;

    [ObservableProperty]
    private CalendarDayViewModel? _weatherDay;

    // Diary editor fields
    [ObservableProperty]
    private bool _isDiaryEditorOpen;

    [ObservableProperty]
    private DateTime _diaryDate = DateTime.Today;

    [ObservableProperty]
    private string _diaryTitle = string.Empty;

    [ObservableProperty]
    private string _diaryNotes = string.Empty;

    [ObservableProperty]
    private ObservableCollection<CaughtFishEditorItem> _diaryCaughtFish = [];

    [ObservableProperty]
    private string? _selectedFishType;

    [ObservableProperty]
    private string _fishQuantity = string.Empty;

    [ObservableProperty]
    private string _fishWeight = string.Empty;

    [ObservableProperty]
    private bool _useQuantity = true;

    [ObservableProperty]
    private string _fishFilter = string.Empty;

    [ObservableProperty]
    private ObservableCollection<string> _filteredFishTypes = [];

    [ObservableProperty]
    private bool _isFishDropdownOpen;

    private List<string> _allFishTypes = [];

    partial void OnDiaryTitleChanged(string value)
    {
        SaveDiaryEntryCommand.NotifyCanExecuteChanged();
    }

    partial void OnFishFilterChanged(string value)
    {
        FilterFishTypes();
        IsFishDropdownOpen = true;
    }

    private void FilterFishTypes()
    {
        FilteredFishTypes.Clear();
        var filter = FishFilter?.ToLowerInvariant() ?? string.Empty;

        foreach (var fish in _allFishTypes.Where(f =>
            string.IsNullOrEmpty(filter) || f.ToLowerInvariant().Contains(filter)))
        {
            FilteredFishTypes.Add(fish);
        }
    }

    [RelayCommand]
    private void SelectFishFromDropdown(string? fish)
    {
        if (!string.IsNullOrEmpty(fish))
        {
            SelectedFishType = fish;
            FishFilter = fish;
            IsFishDropdownOpen = false;
        }
    }

    public MainViewModel(
        ILogger<MainViewModel> logger,
        IDataService dataService,
        ISettingsService settingsService,
        IFishSpeciesService fishSpeciesService,
        IDiaryService diaryService,
        IWeatherService weatherService)
    {
        _logger = logger;
        _dataService = dataService;
        _settingsService = settingsService;
        _fishSpeciesService = fishSpeciesService;
        _diaryService = diaryService;
        _weatherService = weatherService;

        UpdateMonthDisplay();
    }

    partial void OnCurrentMonthChanged(DateTime value)
    {
        UpdateMonthDisplay();
    }

    partial void OnSelectedFilterIndexChanged(int value)
    {
        SelectedFilter = (FishFilterOption)value;
        _ = BuildCalendarDaysAsync();
    }

    partial void OnDialogFilterIndexChanged(int value)
    {
        UpdateFilteredDialogFish();
    }

    partial void OnSelectedDayChanged(CalendarDayViewModel? value)
    {
        DialogFilterIndex = 0;
        UpdateFilteredDialogFish();
    }

    private void UpdateFilteredDialogFish()
    {
        FilteredDialogFish.Clear();

        if (SelectedDay == null) return;

        var items = DialogFilterIndex switch
        {
            1 => SelectedDay.FishItems.Where(f => f.Status == FishingStatus.Allowed),
            2 => SelectedDay.FishItems.Where(f => f.Status == FishingStatus.ClosedSeason),
            _ => SelectedDay.FishItems
        };

        foreach (var item in items)
        {
            FilteredDialogFish.Add(item);
        }
    }

    private void UpdateMonthDisplay()
    {
        var monthName = CurrentMonth.ToString("MMMM yyyy", SerbianCulture);
        // Capitalize first letter
        MonthYearDisplay = char.ToUpper(monthName[0]) + monthName[1..];
    }

    [RelayCommand]
    private async Task LoadCalendarAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        try
        {
            _logger.LogInformation("Loading calendar for {Month}", CurrentMonth.ToString("MMMM yyyy"));

            await _dataService.LoadDataAsync();
            await _settingsService.LoadSettingsAsync();
            await _diaryService.LoadEntriesAsync();

            // Apply saved weather settings
            var settings = _settingsService.Settings;
            _weatherService.SetRefreshInterval(settings.WeatherRefreshHours);
            var savedCity = _weatherService.GetAvailableCities()
                .FirstOrDefault(c => c.Name == settings.SelectedCity);
            if (savedCity != null)
            {
                await _weatherService.SetCityAsync(savedCity);
            }
            else
            {
                await _weatherService.GetForecastAsync();
            }

            // Load fish types for diary editor
            _allFishTypes = _fishSpeciesService.GetAllSpecies()
                .Where(s => !s.IsProtected)
                .Select(s => s.Name)
                .OrderBy(n => n)
                .ToList();
            FilterFishTypes();

            await BuildCalendarDaysAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load calendar");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateMonthAsync(object? offsetParam)
    {
        var offset = offsetParam switch
        {
            int i => i,
            string s when int.TryParse(s, out var parsed) => parsed,
            _ => 0
        };
        CurrentMonth = CurrentMonth.AddMonths(offset);
        await BuildCalendarDaysAsync();
    }

    [RelayCommand]
    private async Task GoToTodayAsync()
    {
        CurrentMonth = DateTime.Today;
        await BuildCalendarDaysAsync();
    }

    [RelayCommand]
    private async Task RefreshDataAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        try
        {
            await _dataService.LoadDataAsync();
            await _diaryService.LoadEntriesAsync();
            await BuildCalendarDaysAsync();
            _logger.LogInformation("Calendar refreshed");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectDay(CalendarDayViewModel? day)
    {
        if (day == null || !day.HasFish) return;

        SelectedDay = day;
        IsDayDialogOpen = true;
    }

    [RelayCommand]
    private void CloseDayDialog()
    {
        IsDayDialogOpen = false;
        SelectedDay = null;
    }

    [RelayCommand]
    private void SetDialogFilter(object? param)
    {
        if (param is string s && int.TryParse(s, out var index))
        {
            DialogFilterIndex = index;
        }
    }

    [RelayCommand]
    private void ShowWeatherDetails(CalendarDayViewModel? day)
    {
        if (day == null || !day.HasWeather) return;

        WeatherDay = day;
        IsWeatherDialogOpen = true;
    }

    [RelayCommand]
    private void CloseWeatherDialog()
    {
        IsWeatherDialogOpen = false;
        WeatherDay = null;
    }

    // Diary commands
    [RelayCommand]
    private void OpenDiaryEditor(CalendarDayViewModel? day)
    {
        if (day == null) return;

        // Always create new entry (multiple entries per day allowed)
        DiaryDate = day.Date;
        DiaryTitle = string.Empty;
        DiaryNotes = string.Empty;
        DiaryCaughtFish.Clear();

        SelectedFishType = null;
        FishFilter = string.Empty;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
        UseQuantity = true;
        IsDiaryEditorOpen = true;
    }

    [RelayCommand]
    private void AddFishToDiary()
    {
        if (string.IsNullOrWhiteSpace(SelectedFishType)) return;

        var caught = new CaughtFish { FishName = SelectedFishType };

        if (UseQuantity && int.TryParse(FishQuantity, out var qty))
        {
            caught.Quantity = qty;
        }
        else if (!UseQuantity && double.TryParse(FishWeight.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var weight))
        {
            caught.WeightKg = weight;
        }

        DiaryCaughtFish.Add(new CaughtFishEditorItem(caught));

        SelectedFishType = null;
        FishFilter = string.Empty;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
    }

    [RelayCommand]
    private void RemoveFishFromDiary(CaughtFishEditorItem? fish)
    {
        if (fish != null)
        {
            DiaryCaughtFish.Remove(fish);
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveDiaryEntry))]
    private async Task SaveDiaryEntryAsync()
    {
        var entry = new DiaryEntry
        {
            Id = Guid.NewGuid(),
            Date = DiaryDate,
            Title = DiaryTitle.Trim(),
            Notes = DiaryNotes,
            CaughtFish = DiaryCaughtFish.Select(f => f.ToModel()).ToList()
        };

        await _diaryService.AddEntryAsync(entry);

        IsDiaryEditorOpen = false;
        await BuildCalendarDaysAsync(); // Refresh to show diary indicator
    }

    private bool CanSaveDiaryEntry() => !string.IsNullOrWhiteSpace(DiaryTitle);

    [RelayCommand]
    private void CancelDiaryEditor()
    {
        IsDiaryEditorOpen = false;
    }

    private async Task BuildCalendarDaysAsync()
    {
        var firstOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
        var startDayOfWeek = (int)firstOfMonth.DayOfWeek;
        var startDate = firstOfMonth.AddDays(-startDayOfWeek);
        var favorites = _settingsService.Settings.SelectedFish;
        var currentMonth = CurrentMonth;
        var selectedFilter = SelectedFilter;
        var hasSelectedCity = _settingsService.Settings.HasSelectedCity;

        // Run heavy work on background thread
        var calendarDays = await Task.Run(() =>
        {
            var days = new List<CalendarDayViewModel>();

            // Dobij sve lovljive vrste riba (ne zaštićene)
            var allSpecies = _fishSpeciesService.GetAllSpecies()
                .Where(s => !s.IsProtected)
                .ToList();

            for (int i = 0; i < 42; i++)
            {
                var date = startDate.AddDays(i);

                // Kreiraj FishDayItem za svaku ribu sa statusom
                var fishItems = allSpecies.Select(species => new FishDayItem
                {
                    Name = species.Name,
                    Status = _fishSpeciesService.GetFishingStatus(species.Name, date)
                }).ToList();

                // Primeni filter
                fishItems = selectedFilter switch
                {
                    FishFilterOption.AllowedOnly => fishItems.Where(f => f.Status == FishingStatus.Allowed).ToList(),
                    FishFilterOption.ClosedSeasonOnly => fishItems.Where(f => f.Status == FishingStatus.ClosedSeason).ToList(),
                    _ => fishItems
                };

                // Check for diary entry
                var hasDiaryEntry = _diaryService.HasEntryForDate(date);

                var dayVm = new CalendarDayViewModel(date, fishItems, favorites, currentMonth, hasDiaryEntry);

                // Add weather data only if user has selected a city
                if (hasSelectedCity)
                {
                    var weather = _weatherService.GetWeatherForDate(date);
                    if (weather != null)
                    {
                        dayVm.SetWeather(
                            weather.Icon,
                            weather.Description,
                            weather.TemperatureMax,
                            weather.TemperatureMin,
                            weather.WindSpeedMax,
                            weather.Sunrise,
                            weather.Sunset);
                    }
                }

                days.Add(dayVm);
            }

            return days;
        });

        // Update UI on main thread using Dispatcher
        Application.Current.Dispatcher.Invoke(() =>
        {
            Days.Clear();
            foreach (var day in calendarDays)
            {
                Days.Add(day);
            }
        });

        _logger.LogDebug("Built calendar with {Count} days, filter: {Filter}", Days.Count, SelectedFilter);
    }
}

/// <summary>
/// Predstavlja ulovljenu ribu u editoru.
/// </summary>
public partial class CaughtFishEditorItem : ObservableObject
{
    [ObservableProperty]
    private string _fishName;

    [ObservableProperty]
    private int? _quantity;

    [ObservableProperty]
    private double? _weightKg;

    public string DisplayQuantity => Quantity.HasValue
        ? $"{Quantity} kom"
        : WeightKg.HasValue
            ? $"{WeightKg:F2} kg"
            : "-";

    public CaughtFishEditorItem(CaughtFish model)
    {
        _fishName = model.FishName;
        _quantity = model.Quantity;
        _weightKg = model.WeightKg;
    }

    public CaughtFish ToModel() => new()
    {
        FishName = FishName,
        Quantity = Quantity,
        WeightKg = WeightKg
    };
}
