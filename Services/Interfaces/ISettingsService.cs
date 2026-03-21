using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Servis za upravljanje korisničkim podešavanjima.
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Vraća trenutna korisnička podešavanja.
    /// </summary>
    UserSettings Settings { get; }

    /// <summary>
    /// Učitava podešavanja iz skladišta.
    /// </summary>
    Task LoadSettingsAsync();

    /// <summary>
    /// Čuva trenutna podešavanja u skladište.
    /// </summary>
    Task SaveSettingsAsync();

    /// <summary>
    /// Ažurira listu izabranih riba.
    /// </summary>
    Task UpdateSelectedFishAsync(IEnumerable<string> selectedFish);

    /// <summary>
    /// Ažurira podešavanja notifikacija.
    /// </summary>
    Task UpdateNotificationSettingsAsync(bool enabled, TimeSpan? time = null);

    /// <summary>
    /// Ažurira temu aplikacije.
    /// </summary>
    Task UpdateThemeAsync(bool isDarkTheme);

    /// <summary>
    /// Ažurira podešavanja za vremensku prognozu.
    /// </summary>
    Task UpdateWeatherSettingsAsync(string city, int refreshHours);
}
