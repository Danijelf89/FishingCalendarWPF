using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishingCalendar.Services.Interfaces;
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

    public SettingsViewModel(
        ILogger<SettingsViewModel> logger,
        ISettingsService settingsService,
        IFishSpeciesService fishSpeciesService)
    {
        _logger = logger;
        _settingsService = settingsService;
        _fishSpeciesService = fishSpeciesService;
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
