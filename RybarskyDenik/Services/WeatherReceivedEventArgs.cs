namespace RybarskyDenik.Services;

/// <summary>Arguments for <see cref="WeatherService.WeatherReceived"/>.</summary>
public class WeatherReceivedEventArgs : EventArgs
{
    public Guid SpotId { get; }
    public string SpotName { get; }
    public Models.WeatherInfo Weather { get; }

    public WeatherReceivedEventArgs(Guid spotId, string spotName, Models.WeatherInfo weather)
    {
        SpotId = spotId;
        SpotName = spotName;
        Weather = weather;
    }
}

/// <summary>Custom delegate used by the WeatherReceived event.</summary>
public delegate void WeatherReceivedEventHandler(object? sender, WeatherReceivedEventArgs e);
