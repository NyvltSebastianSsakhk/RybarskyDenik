namespace RybarskyDenik.Models;

/// <summary>Current weather conditions at a fishing spot (from Open-Meteo).</summary>
public class WeatherInfo
{
    public double TemperatureC { get; set; }
    public double PressureHpa { get; set; }
    public double WindSpeedKmh { get; set; }
    public int WeatherCode { get; set; }
    public DateTime? Sunrise { get; set; }
    public DateTime? Sunset { get; set; }
    public DateTime RetrievedAt { get; set; } = DateTime.Now;

    public string Description => DescribeCode(WeatherCode);

    /// <summary>Translates a WMO weather code into a Czech description.</summary>
    public static string DescribeCode(int code) => code switch
    {
        0 => "Jasno",
        1 => "Převážně jasno",
        2 => "Polojasno",
        3 => "Zataženo",
        45 or 48 => "Mlha",
        51 or 53 or 55 => "Mrholení",
        56 or 57 => "Mrznoucí mrholení",
        61 => "Slabý déšť",
        63 => "Déšť",
        65 => "Silný déšť",
        66 or 67 => "Mrznoucí déšť",
        71 or 73 or 75 => "Sněžení",
        77 => "Sněhové zrny",
        80 or 81 or 82 => "Přeháňky",
        85 or 86 => "Sněhové přeháňky",
        95 => "Bouřka",
        96 or 99 => "Bouřka s krupobitím",
        _ => $"Jiné počasí (kód {code})"
    };
}
