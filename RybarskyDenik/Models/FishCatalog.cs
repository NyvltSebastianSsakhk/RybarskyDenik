namespace RybarskyDenik.Models;

/// <summary>
/// Catalog of fish species. The data comes from the author's older console
/// fishing game (names, descriptions, typical weights and market prices).
/// </summary>
public static class FishCatalog
{
    public static IReadOnlyList<FishSpecies> All { get; } = new List<FishSpecies>
    {
        new()
        {
            Name = "Kapr",
            Description = "Sladkovodní ryba s vynikajícím masem, oblíbená pro vánoční stůl.",
            IsSpecial = false,
            TypicalWeightKg = 4.7,
            MarketPrice = 57
        },
        new()
        {
            Name = "Treska",
            Description = "Velká mořská ryba s chutným masem, často používaná v kuchyni.",
            IsSpecial = false,
            TypicalWeightKg = 3.2,
            MarketPrice = 72
        },
        new()
        {
            Name = "Losos",
            Description = "Sladkovodní i mořská ryba s vynikajícím masem, oblíbená pro grilování a sushi.",
            IsSpecial = false,
            TypicalWeightKg = 3.5,
            MarketPrice = 85
        },
        new()
        {
            Name = "Úhoř",
            Description = "Dlouhá a štíhlá ryba s kluzkou kůží. Je známý svou schopností plazit se po zemi.",
            IsSpecial = true,
            TypicalWeightKg = 4.0,
            MarketPrice = 250
        },
        new()
        {
            Name = "Koi kapr",
            Description = "Krásný kapr s pestrými barvami, oblíbený v japonských zahradách.",
            IsSpecial = true,
            TypicalWeightKg = 4.2,
            MarketPrice = 600
        },
        new()
        {
            Name = "Neznámá ryba",
            Description = "Tato ryba je z hlubin oceánu a nic o ní zatím nevíš. Pouze to, že je velice vzácná...",
            IsSpecial = true,
            TypicalWeightKg = 6.7,
            MarketPrice = 1000000
        }
    };

    public static FishSpecies? FindByName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        return All.FirstOrDefault(s => string.Equals(s.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
