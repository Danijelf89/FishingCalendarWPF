namespace FishingCalendar.Models;

/// <summary>
/// Represents a type of fish that can be tracked.
/// </summary>
public class FishType
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        if (obj is FishType other)
            return Name.Equals(other.Name, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode() => Name.ToLowerInvariant().GetHashCode();

    public override string ToString() => Name;
}
