using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishingCalendar.Models;
using FishingCalendar.Services.Interfaces;

namespace FishingCalendar.ViewModels;

/// <summary>
/// ViewModel za stranicu lovostaja.
/// </summary>
public partial class LovostajViewModel : ObservableObject
{
    private readonly IFishSpeciesService _fishSpeciesService;

    [ObservableProperty]
    private ObservableCollection<FishSpeciesDisplayItem> _allSpecies = [];

    [ObservableProperty]
    private ObservableCollection<FishSpeciesDisplayItem> _filteredSpecies = [];

    [ObservableProperty]
    private ObservableCollection<FishSpeciesDisplayItem> _protectedSpecies = [];

    [ObservableProperty]
    private ObservableCollection<FishSpeciesDisplayItem> _invasiveSpecies = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showOnlyClosedSeason;

    public LovostajViewModel(IFishSpeciesService fishSpeciesService)
    {
        _fishSpeciesService = fishSpeciesService;
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnShowOnlyClosedSeasonChanged(bool value) => ApplyFilter();

    [RelayCommand]
    private void LoadData()
    {
        var today = DateTime.Today;

        // Učitaj sve vrste
        AllSpecies.Clear();
        foreach (var species in _fishSpeciesService.GetAllSpecies()
            .Where(s => !s.IsProtected && !s.IsInvasive)
            .OrderBy(s => s.ClosedSeasonStartMonth ?? 13)
            .ThenBy(s => s.ClosedSeasonStartDay ?? 32))
        {
            AllSpecies.Add(new FishSpeciesDisplayItem(species, today));
        }

        // Učitaj zaštićene vrste
        ProtectedSpecies.Clear();
        foreach (var species in _fishSpeciesService.GetProtectedSpecies())
        {
            ProtectedSpecies.Add(new FishSpeciesDisplayItem(species, today));
        }

        // Učitaj invazivne vrste
        InvasiveSpecies.Clear();
        foreach (var species in _fishSpeciesService.GetInvasiveSpecies())
        {
            InvasiveSpecies.Add(new FishSpeciesDisplayItem(species, today));
        }

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        FilteredSpecies.Clear();

        var filtered = AllSpecies.AsEnumerable();

        // Filter po tekstu
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLowerInvariant();
            filtered = filtered.Where(s =>
                s.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                s.LatinName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        // Filter samo lovostaj
        if (ShowOnlyClosedSeason)
        {
            filtered = filtered.Where(s => s.IsInClosedSeason);
        }

        foreach (var species in filtered)
        {
            FilteredSpecies.Add(species);
        }
    }
}

/// <summary>
/// Display model za vrstu ribe sa dodatnim informacijama za prikaz.
/// </summary>
public partial class FishSpeciesDisplayItem : ObservableObject
{
    public string Name { get; }
    public string LatinName { get; }
    public string ClosedSeasonPeriod { get; }
    public string MinLength { get; }
    public string? Note { get; }
    public bool IsInClosedSeason { get; }
    public bool IsProtected { get; }
    public bool IsInvasive { get; }

    public FishSpeciesDisplayItem(FishSpecies species, DateTime referenceDate)
    {
        Name = species.Name;
        LatinName = species.LatinName;
        ClosedSeasonPeriod = species.GetClosedSeasonPeriod();
        MinLength = species.MinLengthCm > 0 ? $"{species.MinLengthCm} cm" : "-";
        Note = species.Note;
        IsInClosedSeason = species.IsInClosedSeason(referenceDate);
        IsProtected = species.IsProtected;
        IsInvasive = species.IsInvasive;
    }
}
