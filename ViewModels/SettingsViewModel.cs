using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using FishingCalendar.Views;
using Microsoft.Extensions.Logging;
using Wpf.Ui.Appearance;

namespace FishingCalendar.ViewModels;

/// <summary>
/// ViewModel za stranicu podešavanja.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ILogger<SettingsViewModel> _logger;
    private readonly ISettingsService _settingsService;
    private readonly IFishSpeciesService _fishSpeciesService;
    private readonly IWeatherService _weatherService;
    private bool _isInitializing;

    [ObservableProperty]
    private bool _notificationsEnabled;

    [ObservableProperty]
    private int _notificationHour = 18;

    [ObservableProperty]
    private int _notificationMinuteIndex = 0; // Index in combo: 0=00, 1=05, 2=10, etc.

    [ObservableProperty]
    private ObservableCollection<FishSelectionItem> _availableFish = [];

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isDarkTheme = true;

    // Weather settings
    [ObservableProperty]
    private ObservableCollection<CityInfo> _availableCities = [];

    [ObservableProperty]
    private ObservableCollection<CityInfo> _filteredCities = [];

    [ObservableProperty]
    private CityInfo? _selectedCity;

    [ObservableProperty]
    private string _cityFilter = string.Empty;

    [ObservableProperty]
    private int _weatherRefreshHoursIndex = 1; // Index: 0=3h, 1=6h, 2=9h, 3=12h

    public SettingsViewModel(
        ILogger<SettingsViewModel> logger,
        ISettingsService settingsService,
        IFishSpeciesService fishSpeciesService,
        IWeatherService weatherService)
    {
        _logger = logger;
        _settingsService = settingsService;
        _fishSpeciesService = fishSpeciesService;
        _weatherService = weatherService;
    }

    partial void OnNotificationsEnabledChanged(bool value)
    {
        if (!_isInitializing)
        {
            _ = SaveNotificationSettingsAsync();
        }
    }

    partial void OnNotificationHourChanged(int value)
    {
        if (!_isInitializing)
        {
            _ = SaveNotificationSettingsAsync();
        }
    }

    partial void OnNotificationMinuteIndexChanged(int value)
    {
        if (!_isInitializing)
        {
            _ = SaveNotificationSettingsAsync();
        }
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        ApplicationThemeManager.Apply(value ? ApplicationTheme.Dark : ApplicationTheme.Light);
        if (!_isInitializing)
        {
            _ = SaveThemeSettingsAsync();
        }
    }

    partial void OnSelectedCityChanged(CityInfo? value)
    {
        if (!_isInitializing && value != null)
        {
            // Clear filter when city is selected
            if (!string.IsNullOrEmpty(CityFilter))
            {
                _isInitializing = true;
                CityFilter = string.Empty;
                FilterCities();
                _isInitializing = false;
            }
            _ = SaveWeatherSettingsAsync();
        }
    }

    partial void OnWeatherRefreshHoursIndexChanged(int value)
    {
        if (!_isInitializing)
        {
            _ = SaveWeatherSettingsAsync();
        }
    }

    partial void OnCityFilterChanged(string value)
    {
        FilterCities();
    }

    private void FilterCities()
    {
        var currentSelection = SelectedCity;
        FilteredCities.Clear();
        var filter = CityFilter?.ToLowerInvariant() ?? string.Empty;

        var filtered = string.IsNullOrWhiteSpace(filter)
            ? AvailableCities
            : AvailableCities.Where(c => c.Name.ToLowerInvariant().Contains(filter));

        foreach (var city in filtered)
        {
            FilteredCities.Add(city);
        }

        // Restore selection if it's still in the filtered list
        if (currentSelection != null && FilteredCities.Contains(currentSelection))
        {
            SelectedCity = currentSelection;
        }
    }

    private int GetRefreshHours() => WeatherRefreshHoursIndex switch
    {
        0 => 3,
        1 => 6,
        2 => 9,
        3 => 12,
        _ => 6
    };

    private int GetRefreshHoursIndex(int hours) => hours switch
    {
        3 => 0,
        6 => 1,
        9 => 2,
        12 => 3,
        _ => 1
    };

    [RelayCommand]
    private async Task LoadSettingsAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        _isInitializing = true;

        try
        {
            await _settingsService.LoadSettingsAsync();

            var settings = _settingsService.Settings;

            // Učitaj podešavanja notifikacija
            NotificationsEnabled = settings.NotificationsEnabled;
            NotificationHour = settings.NotificationTime.Hours;
            NotificationMinuteIndex = settings.NotificationTime.Minutes / 5; // Convert minutes to index (0, 5, 10... -> 0, 1, 2...)

            // Učitaj temu
            IsDarkTheme = settings.IsDarkTheme;

            // Učitaj podešavanja za vremensku prognozu
            AvailableCities.Clear();
            foreach (var c in _weatherService.GetAvailableCities())
            {
                AvailableCities.Add(c);
            }
            FilterCities();

            WeatherRefreshHoursIndex = GetRefreshHoursIndex(settings.WeatherRefreshHours);
            _weatherService.SetRefreshInterval(settings.WeatherRefreshHours);

            var selectedCityName = settings.SelectedCity;
            var selectedCity = AvailableCities.FirstOrDefault(c => c.Name == selectedCityName)
                ?? AvailableCities.FirstOrDefault(c => c.Name == "Novi Sad");
            SelectedCity = selectedCity;

            // Apply saved city to weather service
            if (selectedCity != null)
            {
                await _weatherService.SetCityAsync(selectedCity);
            }

            // Učitaj listu riba iz FishSpeciesService (sve lovljive vrste)
            var allFish = _fishSpeciesService.GetAllSpecies()
                .Where(s => !s.IsProtected)
                .Select(s => s.Name)
                .OrderBy(n => n)
                .ToList();

            var selectedFish = settings.SelectedFish.ToHashSet(StringComparer.OrdinalIgnoreCase);

            AvailableFish.Clear();
            foreach (var fish in allFish)
            {
                var item = new FishSelectionItem(fish, selectedFish.Contains(fish));
                item.PropertyChanged += OnFishSelectionChanged;
                AvailableFish.Add(item);
            }

            _logger.LogInformation("Podešavanja učitana: {Count} vrsta riba dostupno", allFish.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri učitavanju podešavanja");
        }
        finally
        {
            _isInitializing = false;
            IsLoading = false;
        }
    }

    private async void OnFishSelectionChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FishSelectionItem.IsSelected) && !_isInitializing)
        {
            await SaveFishSelectionAsync();
        }
    }

    private async Task SaveNotificationSettingsAsync()
    {
        try
        {
            var minutes = NotificationMinuteIndex * 5; // Convert index to minutes (0, 1, 2... -> 0, 5, 10...)
            var time = new TimeSpan(NotificationHour, minutes, 0);
            await _settingsService.UpdateNotificationSettingsAsync(NotificationsEnabled, time);
            _logger.LogInformation("Notifikacije sačuvane: {Enabled}, vreme: {Time}", NotificationsEnabled, time);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju podešavanja notifikacija");
        }
    }

    private async Task SaveThemeSettingsAsync()
    {
        try
        {
            await _settingsService.UpdateThemeAsync(IsDarkTheme);
            _logger.LogInformation("Tema sačuvana: {Theme}", IsDarkTheme ? "Tamna" : "Svetla");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju teme");
        }
    }

    private async Task SaveWeatherSettingsAsync()
    {
        try
        {
            if (SelectedCity == null) return;

            var refreshHours = GetRefreshHours();
            await _settingsService.UpdateWeatherSettingsAsync(SelectedCity.Name, refreshHours);

            // Mark that user has selected a city
            if (!_settingsService.Settings.HasSelectedCity)
            {
                _settingsService.Settings.HasSelectedCity = true;
                await _settingsService.SaveSettingsAsync();
            }

            _weatherService.SetRefreshInterval(refreshHours);
            await _weatherService.SetCityAsync(SelectedCity);

            // Update location in main window header
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.SetLocation(SelectedCity.Name);
            }

            _logger.LogInformation("Podešavanja vremenske prognoze sačuvana: {City}, {Hours}h", SelectedCity.Name, refreshHours);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju podešavanja vremenske prognoze");
        }
    }

    private async Task SaveFishSelectionAsync()
    {
        try
        {
            var selected = AvailableFish
                .Where(f => f.IsSelected)
                .Select(f => f.Name)
                .ToList();

            await _settingsService.UpdateSelectedFishAsync(selected);
            _logger.LogInformation("Sačuvano {Count} izabranih riba", selected.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju izbora riba");
        }
    }

    [RelayCommand]
    private void SelectAllFish()
    {
        _isInitializing = true;
        foreach (var fish in AvailableFish)
        {
            fish.IsSelected = true;
        }
        _isInitializing = false;
        _ = SaveFishSelectionAsync();
    }

    [RelayCommand]
    private void ClearAllFish()
    {
        _isInitializing = true;
        foreach (var fish in AvailableFish)
        {
            fish.IsSelected = false;
        }
        _isInitializing = false;
        _ = SaveFishSelectionAsync();
    }
}

/// <summary>
/// Predstavlja vrstu ribe koja može biti izabrana.
/// </summary>
public partial class FishSelectionItem : ObservableObject
{
    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private bool _isSelected;

    public FishSelectionItem(string name, bool isSelected)
    {
        _name = name;
        _isSelected = isSelected;
    }
}
