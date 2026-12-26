namespace RybarskyDenik.Models;

/// <summary>One place found by the Open-Meteo geocoding API.</summary>
public class PlaceResult
{
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public override string ToString()
    {
        var parts = new List<string> { Name };
        if (!string.IsNullOrWhiteSpace(Region) && !string.Equals(Region, Name, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add(Region);
        }

        if (!string.IsNullOrWhiteSpace(Country) && !string.Equals(Country, Name, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add(Country);
        }

        return $"{string.Join(", ", parts)} ({Latitude:F4}, {Longitude:F4})";
    }
}
