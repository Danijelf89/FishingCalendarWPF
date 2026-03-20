using System.IO;
using System.Text.Json;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.Services;

/// <summary>
/// Servis za upravljanje dnevnikom pecanja sa lokalnim skladištenjem.
/// </summary>
public class DiaryService : IDiaryService
{
    private readonly ILogger<DiaryService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly string _diaryFilePath;
    private List<DiaryEntry> _entries = [];

    public DiaryService(ILogger<DiaryService> logger)
    {
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Čuvamo u Roaming AppData folderu
        var roamingPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(roamingPath, "FishingCalendar");
        Directory.CreateDirectory(appFolder);
        _diaryFilePath = Path.Combine(appFolder, "diary.json");
    }

    public async Task LoadEntriesAsync()
    {
        try
        {
            if (File.Exists(_diaryFilePath))
            {
                var json = await File.ReadAllTextAsync(_diaryFilePath);
                _entries = JsonSerializer.Deserialize<List<DiaryEntry>>(json, _jsonOptions) ?? [];
                _logger.LogInformation("Učitano {Count} zapisa iz dnevnika", _entries.Count);
            }
            else
            {
                _entries = [];
                _logger.LogInformation("Dnevnik je prazan, kreiran novi");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri učitavanju dnevnika");
            _entries = [];
        }
    }

    private async Task SaveEntriesAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_entries, _jsonOptions);
            await File.WriteAllTextAsync(_diaryFilePath, json);
            _logger.LogInformation("Dnevnik sačuvan sa {Count} zapisa", _entries.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri čuvanju dnevnika");
        }
    }

    public IReadOnlyList<DiaryEntry> GetAllEntries()
    {
        return _entries.OrderByDescending(e => e.Date).ToList().AsReadOnly();
    }

    public DiaryEntry? GetEntryForDate(DateTime date)
    {
        return _entries.FirstOrDefault(e => e.Date.Date == date.Date);
    }

    public IReadOnlyList<DiaryEntry> GetEntriesForYear(int year)
    {
        return _entries
            .Where(e => e.Date.Year == year)
            .OrderByDescending(e => e.Date)
            .ToList()
            .AsReadOnly();
    }

    public async Task AddEntryAsync(DiaryEntry entry)
    {
        entry.CreatedAt = DateTime.Now;
        _entries.Add(entry);
        await SaveEntriesAsync();
        _logger.LogInformation("Dodat novi zapis za datum {Date}", entry.Date.ToShortDateString());
    }

    public async Task UpdateEntryAsync(DiaryEntry entry)
    {
        var index = _entries.FindIndex(e => e.Id == entry.Id);
        if (index >= 0)
        {
            entry.ModifiedAt = DateTime.Now;
            _entries[index] = entry;
            await SaveEntriesAsync();
            _logger.LogInformation("Ažuriran zapis za datum {Date}", entry.Date.ToShortDateString());
        }
    }

    public async Task DeleteEntryAsync(Guid entryId)
    {
        var entry = _entries.FirstOrDefault(e => e.Id == entryId);
        if (entry != null)
        {
            _entries.Remove(entry);
            await SaveEntriesAsync();
            _logger.LogInformation("Obrisan zapis za datum {Date}", entry.Date.ToShortDateString());
        }
    }

    public int GetFishingDaysCount(int year)
    {
        return _entries
            .Where(e => e.Date.Year == year)
            .Select(e => e.Date.Date)
            .Distinct()
            .Count();
    }

    public bool HasEntryForDate(DateTime date)
    {
        return _entries.Any(e => e.Date.Date == date.Date);
    }
}
