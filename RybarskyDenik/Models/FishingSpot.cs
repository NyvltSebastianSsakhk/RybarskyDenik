using System.Text.Json.Serialization;

namespace RybarskyDenik.Models;

/// <summary>A favourite fishing spot with GPS coordinates.</summary>
public class FishingSpot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Note { get; set; } = string.Empty;

    [JsonIgnore]
    public string CoordinatesText => $"{Latitude:F4}, {Longitude:F4}";

    public FishingSpot Clone() => (FishingSpot)MemberwiseClone();

    public override string ToString() => Name;
}
