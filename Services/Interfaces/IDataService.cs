using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Service for loading and managing fishing data.
/// </summary>
public interface IDataService
{
    /// <summary>
    /// Gets the cached fishing data.
    /// </summary>
    FishingData? CachedData { get; }

    /// <summary>
    /// Loads fishing data from local storage or default file.
    /// </summary>
    Task<FishingData> LoadDataAsync();

    /// <summary>
    /// Saves fishing data to local storage.
    /// </summary>
    Task SaveDataAsync(FishingData data);

    /// <summary>
    /// Gets fish for a specific date.
    /// </summary>
    List<string> GetFishForDate(DateTime date);

    /// <summary>
    /// Gets all unique fish types from the data.
    /// </summary>
    List<string> GetAllFishTypes();

    /// <summary>
    /// Refreshes data from external source if available.
    /// </summary>
    Task<bool> RefreshDataAsync();
}
