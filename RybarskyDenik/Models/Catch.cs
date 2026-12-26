using System.Text.Json.Serialization;

namespace RybarskyDenik.Models;

/// <summary>One logged catch.</summary>
public class Catch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string SpeciesName { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public double LengthCm { get; set; }
    public Guid? SpotId { get; set; }
    public string SpotName { get; set; } = string.Empty;
    public DateTime CaughtAt { get; set; } = DateTime.Now;
    public string Note { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }

    [JsonIgnore]
    public bool IsSpecial => FishCatalog.FindByName(SpeciesName)?.IsSpecial ?? false;

    public Catch Clone() => (Catch)MemberwiseClone();

    public override string ToString() => $"{SpeciesName} ({WeightKg:0.00} kg)";
}
