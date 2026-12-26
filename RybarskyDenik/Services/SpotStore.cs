using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

/// <summary>Keeps the list of fishing spots and saves it to spots.json.</summary>
public class SpotStore
{
    private readonly string _filePath;
    private readonly List<FishingSpot> _spots = new();

    public string? LoadError { get; private set; }
    public IReadOnlyList<FishingSpot> Spots => _spots;

    /// <summary>Raised after the list of spots changes.</summary>
    public event EventHandler? SpotsChanged;

    public SpotStore(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public FishingSpot? FindById(Guid id) => _spots.FirstOrDefault(s => s.Id == id);

    public void Add(FishingSpot spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        if (spot.Id == Guid.Empty || _spots.Any(s => s.Id == spot.Id))
        {
            spot.Id = Guid.NewGuid();
        }

        _spots.Add(spot);
        SaveAndAnnounce();
    }

    public void Update(FishingSpot spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        var index = _spots.FindIndex(s => s.Id == spot.Id);
        if (index < 0)
        {
            return;
        }

        _spots[index] = spot;
        SaveAndAnnounce();
    }

    public void Remove(Guid id)
    {
        var spot = _spots.FirstOrDefault(s => s.Id == id);
        if (spot is null)
        {
            return;
        }

        _spots.Remove(spot);
        SaveAndAnnounce();
    }

    private void SaveAndAnnounce()
    {
        try
        {
            JsonFileHelper.Save(_filePath, _spots);
        }
        finally
        {
            SpotsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Load()
    {
        if (JsonFileHelper.TryLoad<List<FishingSpot>>(_filePath, out var loaded, out var error))
        {
            _spots.Clear();
            _spots.AddRange(loaded!);
            LoadError = null;
        }
        else
        {
            LoadError = error;
        }
    }
}
