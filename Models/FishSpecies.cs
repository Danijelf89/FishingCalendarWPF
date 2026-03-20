namespace FishingCalendar.Models;

/// <summary>
/// Informacije o vrsti ribe uključujući lovostaj i lovnu dužinu.
/// </summary>
public class FishSpecies
{
    public string Name { get; set; } = string.Empty;
    public string LatinName { get; set; } = string.Empty;
    public int? ClosedSeasonStartDay { get; set; }
    public int? ClosedSeasonStartMonth { get; set; }
    public int? ClosedSeasonEndDay { get; set; }
    public int? ClosedSeasonEndMonth { get; set; }
    public int MinLengthCm { get; set; }
    public string? Note { get; set; }
    public bool IsProtected { get; set; }
    public bool IsInvasive { get; set; }

    /// <summary>
    /// Proverava da li je riba u lovostaju na određeni datum.
    /// </summary>
    public bool IsInClosedSeason(DateTime date)
    {
        if (IsProtected) return true; // Trajno zaštićene vrste su uvek u "lovostaju"
        if (IsInvasive) return false; // Invazivne vrste nemaju lovostaj

        if (!ClosedSeasonStartMonth.HasValue || !ClosedSeasonEndMonth.HasValue)
            return false;

        var startMonth = ClosedSeasonStartMonth.Value;
        var startDay = ClosedSeasonStartDay ?? 1;
        var endMonth = ClosedSeasonEndMonth.Value;
        var endDay = ClosedSeasonEndDay ?? DateTime.DaysInMonth(date.Year, endMonth);

        // Kreiraj datume za tekuću godinu
        var year = date.Year;

        // Proveri da li lovostaj prelazi preko Nove godine (npr. oktobar - februar)
        if (startMonth > endMonth)
        {
            // Lovostaj prelazi preko Nove godine
            var startDate1 = new DateTime(year, startMonth, startDay);
            var endDate1 = new DateTime(year, 12, 31);
            var startDate2 = new DateTime(year, 1, 1);
            var endDate2 = new DateTime(year, endMonth, endDay);

            return (date >= startDate1 && date <= endDate1) || (date >= startDate2 && date <= endDate2);
        }
        else
        {
            var startDate = new DateTime(year, startMonth, startDay);
            var endDate = new DateTime(year, endMonth, endDay);
            return date >= startDate && date <= endDate;
        }
    }

    /// <summary>
    /// Da li je dozvoljen ribolov ove vrste na određeni datum.
    /// </summary>
    public bool CanFish(DateTime date)
    {
        if (IsProtected) return false;
        if (IsInvasive) return true;
        return !IsInClosedSeason(date);
    }

    /// <summary>
    /// Vraća formatiran period lovostaja.
    /// </summary>
    public string GetClosedSeasonPeriod()
    {
        if (IsProtected) return "Trajno zaštićena";
        if (IsInvasive) return "Bez ograničenja";
        if (!ClosedSeasonStartMonth.HasValue) return "-";

        var startDay = ClosedSeasonStartDay ?? 1;
        var endDay = ClosedSeasonEndDay ?? 28;

        var months = new[] { "", "januar", "februar", "mart", "april", "maj", "jun",
                             "jul", "avgust", "septembar", "oktobar", "novembar", "decembar" };

        return $"{startDay}. {months[ClosedSeasonStartMonth.Value]} - {endDay}. {months[ClosedSeasonEndMonth!.Value]}";
    }
}

/// <summary>
/// Status ribolova za određenu vrstu na određeni dan.
/// </summary>
public enum FishingStatus
{
    Allowed,      // Zeleno - dozvoljeno
    ClosedSeason, // Žuto - lovostaj
    Protected     // Crveno - zaštićena vrsta
}
