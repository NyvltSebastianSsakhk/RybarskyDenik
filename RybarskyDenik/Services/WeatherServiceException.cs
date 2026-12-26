namespace RybarskyDenik.Services;

/// <summary>Thrown when a call to the Open-Meteo API fails.</summary>
public class WeatherServiceException : Exception
{
    public WeatherServiceException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
