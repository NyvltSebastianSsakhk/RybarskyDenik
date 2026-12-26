namespace RybarskyDenik.Services;

/// <summary>Where the application keeps its JSON files.</summary>
public static class DataPaths
{
    public static string DataDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RybarskyDenik");

    public static string CatchesFile => Path.Combine(DataDirectory, "catches.json");
    public static string SpotsFile => Path.Combine(DataDirectory, "spots.json");
    public static string SettingsFile => Path.Combine(DataDirectory, "settings.json");

    public static void EnsureDirectory() => Directory.CreateDirectory(DataDirectory);
}
