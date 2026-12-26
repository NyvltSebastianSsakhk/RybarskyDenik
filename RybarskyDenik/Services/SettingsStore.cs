using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

/// <summary>Loads and saves user settings in settings.json.</summary>
public class SettingsStore
{
    private readonly string _filePath;

    public string? LoadError { get; private set; }
    public AppSettings Settings { get; private set; } = new();

    public SettingsStore(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    /// <summary>Replaces the settings and saves them. Throws <see cref="DataStorageException"/> on failure.</summary>
    public void Update(AppSettings newSettings)
    {
        ArgumentNullException.ThrowIfNull(newSettings);
        Settings = newSettings;
        JsonFileHelper.Save(_filePath, Settings);
    }

    private void Load()
    {
        if (JsonFileHelper.TryLoad<AppSettings>(_filePath, out var loaded, out var error))
        {
            Settings = loaded!;
            LoadError = null;
        }
        else
        {
            Settings = new AppSettings();
            LoadError = error;
        }
    }
}
