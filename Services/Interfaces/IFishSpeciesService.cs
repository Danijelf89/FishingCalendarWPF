using FishingCalendar.Models;

namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Servis za upravljanje podacima o vrstama riba i lovostaju.
/// </summary>
public interface IFishSpeciesService
{
    /// <summary>
    /// Vraća sve vrste riba.
    /// </summary>
    IReadOnlyList<FishSpecies> GetAllSpecies();

    /// <summary>
    /// Vraća vrstu ribe po imenu.
    /// </summary>
    FishSpecies? GetSpeciesByName(string name);

    /// <summary>
    /// Proverava status ribolova za vrstu na određeni datum.
    /// </summary>
    FishingStatus GetFishingStatus(string fishName, DateTime date);

    /// <summary>
    /// Vraća vrste koje su trenutno u lovostaju.
    /// </summary>
    IReadOnlyList<FishSpecies> GetSpeciesInClosedSeason(DateTime date);

    /// <summary>
    /// Vraća trajno zaštićene vrste.
    /// </summary>
    IReadOnlyList<FishSpecies> GetProtectedSpecies();

    /// <summary>
    /// Vraća invazivne vrste.
    /// </summary>
    IReadOnlyList<FishSpecies> GetInvasiveSpecies();
}
