using System.IO;
using System.Text.Json;
using FishingCalendar.Helpers;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.Services;

/// <summary>
/// Manages fishing data loading and caching.
/// </summary>
public class DataService : IDataService
{
    private readonly ILogger<DataService> _logger;
    private readonly IWebScraperService _webScraper;
    private readonly JsonSerializerOptions _jsonOptions;
    private FishingData? _cachedData;

    public FishingData? CachedData => _cachedData;

    public DataService(ILogger<DataService> logger, IWebScraperService webScraper)
    {
        _logger = logger;
        _webScraper = webScraper;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<FishingData> LoadDataAsync()
    {
        try
        {
            AppPaths.EnsureDirectoriesExist();

            FishingData? cachedData = null;
            FishingData? bundledData = null;

            // Load from user's AppData cache
            if (File.Exists(AppPaths.DataFile))
            {
                var json = await File.ReadAllTextAsync(AppPaths.DataFile);
                cachedData = JsonSerializer.Deserialize<FishingData>(json, _jsonOptions);
            }

            // Load bundled data
            if (File.Exists(AppPaths.DefaultDataFile))
            {
                var json = await File.ReadAllTextAsync(AppPaths.DefaultDataFile);
                bundledData = JsonSerializer.Deserialize<FishingData>(json, _jsonOptions);
            }

            // Prefer bundled data if it's newer, or if cache is empty/corrupted
            if (bundledData != null)
            {
                if (cachedData == null || bundledData.LastUpdated > cachedData.LastUpdated)
                {
                    _cachedData = bundledData;
                    await SaveDataAsync(_cachedData);
                    _logger.LogInformation("Loaded bundled fishing data (newer than cache)");
                    return _cachedData;
                }
            }

            // Use cached data
            if (cachedData != null)
            {
                _cachedData = cachedData;
                _logger.LogInformation("Loaded {Count} days of fishing data from cache", _cachedData.Data.Count);
                return _cachedData;
            }

            // Return empty data if nothing available
            _cachedData = new FishingData
            {
                LastUpdated = DateTime.Now,
                Data = new Dictionary<string, List<string>>()
            };
            return _cachedData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load fishing data");
            _cachedData = new FishingData
            {
                LastUpdated = DateTime.Now,
                Data = new Dictionary<string, List<string>>()
            };
            return _cachedData;
        }
    }

    public async Task SaveDataAsync(FishingData data)
    {
        try
        {
            AppPaths.EnsureDirectoriesExist();
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await File.WriteAllTextAsync(AppPaths.DataFile, json);
            _cachedData = data;
            _logger.LogInformation("Fishing data saved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save fishing data");
        }
    }

    public List<string> GetFishForDate(DateTime date)
    {
        if (_cachedData == null) return [];

        var dateKey = date.ToString("yyyy-MM-dd");
        return _cachedData.Data.TryGetValue(dateKey, out var fish) ? fish : [];
    }

    public List<string> GetAllFishTypes()
    {
        if (_cachedData == null) return [];

        return _cachedData.Data.Values
            .SelectMany(f => f)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f)
            .ToList();
    }

    public async Task<bool> RefreshDataAsync()
    {
        if (!_webScraper.IsAvailable)
        {
            _logger.LogInformation("Web scraper not available, skipping refresh");
            return false;
        }

        try
        {
            var newData = await _webScraper.ScrapeDataAsync();
            if (newData != null)
            {
                await SaveDataAsync(newData);
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh data from web");
        }

        return false;
    }
}
