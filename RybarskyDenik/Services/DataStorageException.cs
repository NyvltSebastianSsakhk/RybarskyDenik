namespace RybarskyDenik.Services;

/// <summary>Thrown when reading or writing a local JSON file fails.</summary>
public class DataStorageException : Exception
{
    public DataStorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
