using System.Text.Json;

namespace RybarskyDenik.Services;

/// <summary>Shared JSON load/save logic with error handling for all stores.</summary>
internal static class JsonFileHelper
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Loads a JSON file. Returns false when the file does not exist or is
    /// unreadable; in the second case <paramref name="error"/> describes why.
    /// </summary>
    public static bool TryLoad<T>(string path, out T? value, out string? error) where T : class
    {
        value = null;
        error = null;

        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            var json = File.ReadAllText(path);
            value = JsonSerializer.Deserialize<T>(json, Options);
            if (value is null)
            {
                error = "Soubor je prázdný nebo obsahuje neplatná data.";
                return false;
            }

            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>Saves a value as indented JSON. Throws <see cref="DataStorageException"/> on failure.</summary>
    public static void Save<T>(string path, T value)
    {
        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(value, Options);
            File.WriteAllText(path, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new DataStorageException(
                $"Nepodařilo se uložit soubor „{Path.GetFileName(path)}“. Zkontroluj oprávnění ke složce s daty.",
                ex);
        }
    }
}
