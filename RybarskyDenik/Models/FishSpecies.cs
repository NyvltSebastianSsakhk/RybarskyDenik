namespace RybarskyDenik.Models;

/// <summary>One fish species in the angler's catalog.</summary>
public class FishSpecies
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSpecial { get; set; }
    public double TypicalWeightKg { get; set; }
    public double MarketPrice { get; set; }

    public override string ToString() => Name;
}
