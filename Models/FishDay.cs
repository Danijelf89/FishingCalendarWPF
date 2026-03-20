namespace FishingCalendar.Models;

/// <summary>
/// Represents a day with associated fish that are good to catch.
/// </summary>
public class FishDay
{
    public DateTime Date { get; set; }
    public List<string> Fish { get; set; } = [];
}

/// <summary>
/// Container for fishing data loaded from JSON.
/// </summary>
public class FishingData
{
    public DateTime LastUpdated { get; set; }
    public Dictionary<string, List<string>> Data { get; set; } = [];
}
