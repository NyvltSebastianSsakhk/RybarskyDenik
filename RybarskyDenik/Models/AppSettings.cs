using System.Text.Json.Serialization;

namespace RybarskyDenik.Models;

/// <summary>User settings stored in settings.json.</summary>
public class AppSettings
{
    private int _autoRefreshMinutes = 5;

    public string AnglerName { get; set; } = string.Empty;

    public int AutoRefreshMinutes
    {
        get => _autoRefreshMinutes;
        set => _autoRefreshMinutes = Math.Clamp(value, 1, 60);
    }

    public Guid? DefaultSpotId { get; set; }

    [JsonIgnore]
    public int AutoRefreshIntervalMs => AutoRefreshMinutes * 60_000;

    public AppSettings Clone() => (AppSettings)MemberwiseClone();
}
