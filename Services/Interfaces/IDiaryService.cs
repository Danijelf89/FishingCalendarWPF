using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Servis za upravljanje dnevnikom pecanja.
/// </summary>
public interface IDiaryService
{
    /// <summary>
    /// Učitava sve zapise iz dnevnika.
    /// </summary>
    Task LoadEntriesAsync();

    /// <summary>
    /// Vraća sve zapise iz dnevnika.
    /// </summary>
    IReadOnlyList<DiaryEntry> GetAllEntries();

    /// <summary>
    /// Vraća zapis za određeni datum ili null ako ne postoji.
    /// </summary>
    DiaryEntry? GetEntryForDate(DateTime date);

    /// <summary>
    /// Vraća sve zapise za određenu godinu.
    /// </summary>
    IReadOnlyList<DiaryEntry> GetEntriesForYear(int year);

    /// <summary>
    /// Dodaje novi zapis u dnevnik.
    /// </summary>
    Task AddEntryAsync(DiaryEntry entry);

    /// <summary>
    /// Ažurira postojeći zapis.
    /// </summary>
    Task UpdateEntryAsync(DiaryEntry entry);

    /// <summary>
    /// Briše zapis iz dnevnika.
    /// </summary>
    Task DeleteEntryAsync(Guid entryId);

    /// <summary>
    /// Vraća broj dana provedenih na pecanju u određenoj godini.
    /// </summary>
    int GetFishingDaysCount(int year);

    /// <summary>
    /// Proverava da li postoji zapis za određeni datum.
    /// </summary>
    bool HasEntryForDate(DateTime date);
}
