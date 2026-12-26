using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

/// <summary>
/// Talks to the public Open-Meteo API (no API key needed). It provides two
/// different queries: place search (geocoding) and current weather (forecast).
/// </summary>
public class WeatherService
{
    private const string GeocodingUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";

    private static readonly HttpClient SharedClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private readonly HttpClient _httpClient;

    /// <summary>Raised after a successful forecast request with fresh weather data.</summary>
    public event WeatherReceivedEventHandler? WeatherReceived;

    public WeatherService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? SharedClient;
    }

    /// <summary>
    /// Query 1 - geocoding: finds places matching the given name (with coordinates).
    /// </summary>
    public async Task<IReadOnlyList<PlaceResult>> SearchPlacesAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<PlaceResult>();
        }

        var url = $"{GeocodingUrl}?name={Uri.EscapeDataString(query.Trim())}&count=5&language=cs&format=json";

        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<GeocodingResponse>(stream, cancellationToken: cancellationToken);

            var results = data?.Results ?? new List<GeocodingResult>();
            return results
                .Where(r => !string.IsNullOrWhiteSpace(r.Name))
                .Select(r => new PlaceResult
                {
                    Name = r.Name!,
                    Country = r.Country ?? string.Empty,
                    Region = r.Admin1 ?? string.Empty,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude
                })
                .ToList();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException ex)
        {
            throw new WeatherServiceException("Vyhledávání trvalo příliš dlouho. Zkus to prosím znovu.", ex);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is not null)
        {
            throw new WeatherServiceException($"Server Open-Meteo vrátil chybu ({(int)ex.StatusCode}). Zkus to prosím za chvíli.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new WeatherServiceException("Nepodařilo se připojit k serveru Open-Meteo. Zkontroluj připojení k internetu.", ex);
        }
        catch (IOException ex)
        {
            throw new WeatherServiceException("Spojení se serverem Open-Meteo bylo přerušeno. Zkus to prosím znovu.", ex);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            throw new WeatherServiceException("Server Open-Meteo vrátil data, kterým nerozumíme.", ex);
        }
    }

    /// <summary>
    /// Query 2 - forecast: gets the current weather (temperature, pressure, wind,
    /// weather code) and today's sunrise/sunset for the given spot.
    /// </summary>
    public async Task<WeatherInfo> GetCurrentWeatherAsync(FishingSpot spot, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(spot);

        var latitude = spot.Latitude.ToString("F4", CultureInfo.InvariantCulture);
        var longitude = spot.Longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url = $"{ForecastUrl}?latitude={latitude}&longitude={longitude}" +
                  "&current=temperature_2m,surface_pressure,wind_speed_10m,weather_code" +
                  "&daily=sunrise,sunset&timezone=auto&forecast_days=1";

        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<ForecastResponse>(stream, cancellationToken: cancellationToken);

            var current = data?.Current;
            if (current is null ||
                current.Temperature is null ||
                current.Pressure is null ||
                current.WindSpeed is null ||
                current.WeatherCode is null)
            {
                throw new WeatherServiceException("Server Open-Meteo vrátil neúplná data o počasí.");
            }

            var info = new WeatherInfo
            {
                TemperatureC = current.Temperature.Value,
                PressureHpa = current.Pressure.Value,
                WindSpeedKmh = current.WindSpeed.Value,
                WeatherCode = current.WeatherCode.Value,
                Sunrise = ParseDailyTime(data?.Daily?.Sunrise?.FirstOrDefault()),
                Sunset = ParseDailyTime(data?.Daily?.Sunset?.FirstOrDefault()),
                RetrievedAt = DateTime.Now
            };

            WeatherReceived?.Invoke(this, new WeatherReceivedEventArgs(spot.Id, spot.Name, info));
            return info;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException ex)
        {
            throw new WeatherServiceException("Načítání počasí trvalo příliš dlouho. Zkus to prosím znovu.", ex);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is not null)
        {
            throw new WeatherServiceException($"Server Open-Meteo vrátil chybu ({(int)ex.StatusCode}). Zkus to prosím za chvíli.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new WeatherServiceException("Nepodařilo se připojit k serveru Open-Meteo. Zkontroluj připojení k internetu.", ex);
        }
        catch (IOException ex)
        {
            throw new WeatherServiceException("Spojení se serverem Open-Meteo bylo přerušeno. Zkus to prosím znovu.", ex);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            throw new WeatherServiceException("Server Open-Meteo vrátil data, kterým nerozumíme.", ex);
        }
    }

    private static DateTime? ParseDailyTime(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            ? value
            : null;
    }

    // --- JSON shapes returned by Open-Meteo ---------------------------------

    private sealed class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingResult>? Results { get; set; }
    }

    private sealed class GeocodingResult
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }

    private sealed class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyWeather? Daily { get; set; }
    }

    private sealed class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double? Temperature { get; set; }

        [JsonPropertyName("surface_pressure")]
        public double? Pressure { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed { get; set; }

        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; set; }
    }

    private sealed class DailyWeather
    {
        [JsonPropertyName("sunrise")]
        public List<string>? Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public List<string>? Sunset { get; set; }
    }
}
