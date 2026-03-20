namespace FishingCalendar.Models;

/// <summary>
/// Predstavlja jedan zapis u dnevniku pecanja.
/// </summary>
public class DiaryEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public List<CaughtFish> CaughtFish { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ModifiedAt { get; set; }
}

/// <summary>
/// Predstavlja ulovljenu ribu u dnevniku.
/// </summary>
public class CaughtFish
{
    public string FishName { get; set; } = string.Empty;
    public int? Quantity { get; set; }
    public double? WeightKg { get; set; }

    public string DisplayQuantity => Quantity.HasValue
        ? $"{Quantity} kom"
        : WeightKg.HasValue
            ? $"{WeightKg:F2} kg"
            : "-";
}
