using System.IO;

namespace FishingCalendar.Helpers;

/// <summary>
/// Provides paths for application data storage.
/// </summary>
public static class AppPaths
{
    private static readonly string AppDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FishingCalendar"
    );

    public static string SettingsFile => Path.Combine(AppDataFolder, "settings.json");
    public static string DataFile => Path.Combine(AppDataFolder, "fishingdata.json");
    public static string LogFile => Path.Combine(AppDataFolder, "logs", "app-.log");

    /// <summary>
    /// Gets the path to the default data file bundled with the application.
    /// </summary>
    public static string DefaultDataFile => Path.Combine(AppContext.BaseDirectory, "Data", "fishingdata.json");

    /// <summary>
    /// Ensures the application data directory exists.
    /// </summary>
    public static void EnsureDirectoriesExist()
    {
        Directory.CreateDirectory(AppDataFolder);
        Directory.CreateDirectory(Path.Combine(AppDataFolder, "logs"));
    }
}
