using System.Text.Json.Serialization;

namespace FishingCalendar.Models;

/// <summary>
/// Korisnička podešavanja koja se čuvaju lokalno.
/// </summary>
public class UserSettings
{
    public List<string> SelectedFish { get; set; } = [];
    public bool NotificationsEnabled { get; set; } = true;

    [JsonConverter(typeof(TimeSpanConverter))]
    public TimeSpan NotificationTime { get; set; } = new TimeSpan(18, 0, 0); // Podrazumevano 18:00

    public bool IsDarkTheme { get; set; } = true;
}

/// <summary>
/// JSON converter za TimeSpan serijalizaciju.
/// </summary>
public class TimeSpanConverter : JsonConverter<TimeSpan>
{
    public override TimeSpan Read(ref System.Text.Json.Utf8JsonReader reader, Type typeToConvert, System.Text.Json.JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return TimeSpan.TryParse(value, out var result) ? result : new TimeSpan(18, 0, 0);
    }

    public override void Write(System.Text.Json.Utf8JsonWriter writer, TimeSpan value, System.Text.Json.JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(@"hh\:mm\:ss"));
    }
}
