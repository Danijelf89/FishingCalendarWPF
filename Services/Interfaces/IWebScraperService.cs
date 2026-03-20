using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Service for scraping fishing data from web sources.
/// </summary>
public interface IWebScraperService
{
    /// <summary>
    /// Scrapes fishing data from configured web source.
    /// </summary>
    Task<FishingData?> ScrapeDataAsync();

    /// <summary>
    /// Checks if the web scraper is configured and available.
    /// </summary>
    bool IsAvailable { get; }
}
