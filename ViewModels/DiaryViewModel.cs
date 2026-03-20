using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.ViewModels;

/// <summary>
/// ViewModel za stranicu dnevnika pecanja.
/// </summary>
public partial class DiaryViewModel : ObservableObject
{
    private readonly ILogger<DiaryViewModel> _logger;
    private readonly IDiaryService _diaryService;
    private readonly IFishSpeciesService _fishSpeciesService;

    [ObservableProperty]
    private ObservableCollection<DiaryEntryViewModel> _entries = [];

    [ObservableProperty]
    private DiaryEntryViewModel? _selectedEntry;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isEditorOpen;

    [ObservableProperty]
    private int _fishingDaysCount;

    [ObservableProperty]
    private int _selectedYear;

    // Editor fields
    [ObservableProperty]
    private DateTime _editorDate = DateTime.Today;

    [ObservableProperty]
    private string _editorTitle = string.Empty;

    [ObservableProperty]
    private string _editorNotes = string.Empty;

    [ObservableProperty]
    private ObservableCollection<CaughtFishViewModel> _editorCaughtFish = [];

    [ObservableProperty]
    private ObservableCollection<string> _availableFishTypes = [];

    [ObservableProperty]
    private string? _selectedFishType;

    [ObservableProperty]
    private string _fishQuantity = string.Empty;

    [ObservableProperty]
    private string _fishWeight = string.Empty;

    [ObservableProperty]
    private bool _useQuantity = true;

    [ObservableProperty]
    private bool _isEditMode;

    private Guid? _editingEntryId;

    public DiaryViewModel(
        ILogger<DiaryViewModel> logger,
        IDiaryService diaryService,
        IFishSpeciesService fishSpeciesService)
    {
        _logger = logger;
        _diaryService = diaryService;
        _fishSpeciesService = fishSpeciesService;
        _selectedYear = DateTime.Today.Year;
    }

    [RelayCommand]
    private async Task LoadEntriesAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        try
        {
            await _diaryService.LoadEntriesAsync();

            // Load fish types
            AvailableFishTypes.Clear();
            foreach (var species in _fishSpeciesService.GetAllSpecies().Where(s => !s.IsProtected))
            {
                AvailableFishTypes.Add(species.Name);
            }

            RefreshEntries();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška pri učitavanju dnevnika");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void RefreshEntries()
    {
        Entries.Clear();
        foreach (var entry in _diaryService.GetEntriesForYear(SelectedYear))
        {
            Entries.Add(new DiaryEntryViewModel(entry));
        }
        FishingDaysCount = _diaryService.GetFishingDaysCount(SelectedYear);
    }

    [RelayCommand]
    private void OpenNewEntry()
    {
        _editingEntryId = null;
        IsEditMode = false;
        EditorDate = DateTime.Today;
        EditorTitle = string.Empty;
        EditorNotes = string.Empty;
        EditorCaughtFish.Clear();
        SelectedFishType = null;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
        UseQuantity = true;
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void OpenNewEntryForDate(DateTime date)
    {
        _editingEntryId = null;
        IsEditMode = false;
        EditorDate = date;
        EditorTitle = string.Empty;
        EditorNotes = string.Empty;
        EditorCaughtFish.Clear();
        SelectedFishType = null;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
        UseQuantity = true;
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void EditEntry(DiaryEntryViewModel? entryVm)
    {
        if (entryVm == null) return;

        var entry = _diaryService.GetEntryForDate(entryVm.Date);
        if (entry == null) return;

        _editingEntryId = entry.Id;
        IsEditMode = true;
        EditorDate = entry.Date;
        EditorTitle = entry.Title;
        EditorNotes = entry.Notes;
        EditorCaughtFish.Clear();
        foreach (var fish in entry.CaughtFish)
        {
            EditorCaughtFish.Add(new CaughtFishViewModel(fish));
        }
        SelectedFishType = null;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
        UseQuantity = true;
        IsEditorOpen = true;
    }

    [RelayCommand]
    private async Task DeleteEntryAsync(DiaryEntryViewModel? entryVm)
    {
        if (entryVm == null) return;

        var entry = _diaryService.GetEntryForDate(entryVm.Date);
        if (entry == null) return;

        await _diaryService.DeleteEntryAsync(entry.Id);
        RefreshEntries();
    }

    [RelayCommand]
    private void AddFishToList()
    {
        if (string.IsNullOrWhiteSpace(SelectedFishType)) return;

        var caught = new CaughtFish { FishName = SelectedFishType };

        if (UseQuantity && int.TryParse(FishQuantity, out var qty))
        {
            caught.Quantity = qty;
        }
        else if (!UseQuantity && double.TryParse(FishWeight.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var weight))
        {
            caught.WeightKg = weight;
        }

        EditorCaughtFish.Add(new CaughtFishViewModel(caught));

        // Reset fields
        SelectedFishType = null;
        FishQuantity = string.Empty;
        FishWeight = string.Empty;
    }

    [RelayCommand]
    private void RemoveFishFromList(CaughtFishViewModel? fish)
    {
        if (fish != null)
        {
            EditorCaughtFish.Remove(fish);
        }
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        // Validate required title
        if (string.IsNullOrWhiteSpace(EditorTitle))
        {
            return;
        }

        var entry = new DiaryEntry
        {
            Id = _editingEntryId ?? Guid.NewGuid(),
            Date = EditorDate,
            Title = EditorTitle.Trim(),
            Notes = EditorNotes,
            CaughtFish = EditorCaughtFish.Select(f => f.ToModel()).ToList()
        };

        if (IsEditMode && _editingEntryId.HasValue)
        {
            await _diaryService.UpdateEntryAsync(entry);
        }
        else
        {
            await _diaryService.AddEntryAsync(entry);
        }

        IsEditorOpen = false;
        RefreshEntries();
    }

    [RelayCommand]
    private void CancelEditor()
    {
        IsEditorOpen = false;
    }

    [RelayCommand]
    private void ChangeYear(object? offsetParam)
    {
        var offset = offsetParam switch
        {
            int i => i,
            string s when int.TryParse(s, out var parsed) => parsed,
            _ => 0
        };
        SelectedYear += offset;
        RefreshEntries();
    }
}

/// <summary>
/// ViewModel za prikaz jednog zapisa u listi.
/// </summary>
public partial class DiaryEntryViewModel : ObservableObject
{
    public DateTime Date { get; }
    public string DateDisplay { get; }
    public string Title { get; }
    public string Notes { get; }
    public string NotesPreview { get; }
    public int FishCount { get; }
    public string FishSummary { get; }

    public DiaryEntryViewModel(DiaryEntry entry)
    {
        Date = entry.Date;
        DateDisplay = entry.Date.ToString("dd. MMMM yyyy.", new System.Globalization.CultureInfo("sr-Latn-RS"));
        Title = entry.Title;
        Notes = entry.Notes;
        NotesPreview = entry.Notes.Length > 100 ? entry.Notes[..100] + "..." : entry.Notes;
        FishCount = entry.CaughtFish.Count;

        if (entry.CaughtFish.Count == 0)
        {
            FishSummary = "Bez ulova";
        }
        else if (entry.CaughtFish.Count <= 3)
        {
            FishSummary = string.Join(", ", entry.CaughtFish.Select(f => f.FishName));
        }
        else
        {
            FishSummary = string.Join(", ", entry.CaughtFish.Take(2).Select(f => f.FishName)) + $" +{entry.CaughtFish.Count - 2}";
        }
    }
}

/// <summary>
/// ViewModel za ulovljenu ribu u editoru.
/// </summary>
public partial class CaughtFishViewModel : ObservableObject
{
    [ObservableProperty]
    private string _fishName;

    [ObservableProperty]
    private int? _quantity;

    [ObservableProperty]
    private double? _weightKg;

    public string DisplayQuantity => Quantity.HasValue
        ? $"{Quantity} kom"
        : WeightKg.HasValue
            ? $"{WeightKg:F2} kg"
            : "-";

    public CaughtFishViewModel(CaughtFish model)
    {
        _fishName = model.FishName;
        _quantity = model.Quantity;
        _weightKg = model.WeightKg;
    }

    public CaughtFish ToModel() => new()
    {
        FishName = FishName,
        Quantity = Quantity,
        WeightKg = WeightKg
    };
}
