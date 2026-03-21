using System.IO;
using System.Text.Json;
using FishingCalendar.Helpers;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.Services;

/// <summary>
/// Upravlja perzistencijom korisničkih podešavanja.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly ILogger<SettingsService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private UserSettings _settings = new();

    public UserSettings Settings => _settings;

    public SettingsService(ILogger<SettingsService> logger)
    {
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task LoadSettingsAsync()
    {
        try
        {
            AppPaths.EnsureDirectoriesExist();

            if (File.Exists(AppPaths.SettingsFile))
            {
                var json = await File.ReadAllTextAsync(AppPaths.SettingsFile);
                _settings = JsonSerializer.Deserialize<UserSettings>(json, _jsonOptions) ?? new UserSettings();
                _logger.LogInformation("Podešavanja uspešno učitana");
            }
            else
            {
                _settings = new UserSettings();
                await SaveSettingsAsync();
                _logger.LogInformation("Kreirana podrazumevana podešavanja");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri učitavanju podešavanja, koriste se podrazumevana");
            _settings = new UserSettings();
        }
    }

    public async Task SaveSettingsAsync()
    {
        try
        {
            AppPaths.EnsureDirectoriesExist();
            var json = JsonSerializer.Serialize(_settings, _jsonOptions);
            await File.WriteAllTextAsync(AppPaths.SettingsFile, json);
            _logger.LogInformation("Podešavanja uspešno sačuvana");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju podešavanja");
        }
    }

    public async Task UpdateSelectedFishAsync(IEnumerable<string> selectedFish)
    {
        _settings.SelectedFish = selectedFish.ToList();
        await SaveSettingsAsync();
    }

    public async Task UpdateNotificationSettingsAsync(bool enabled, TimeSpan? time = null)
    {
        _settings.NotificationsEnabled = enabled;
        if (time.HasValue)
        {
            _settings.NotificationTime = time.Value;
        }
        await SaveSettingsAsync();
    }

    public async Task UpdateThemeAsync(bool isDarkTheme)
    {
        _settings.IsDarkTheme = isDarkTheme;
        await SaveSettingsAsync();
    }

    public async Task UpdateWeatherSettingsAsync(string city, int refreshHours)
    {
        _settings.SelectedCity = city;
        _settings.WeatherRefreshHours = refreshHours;
        await SaveSettingsAsync();
    }
}
