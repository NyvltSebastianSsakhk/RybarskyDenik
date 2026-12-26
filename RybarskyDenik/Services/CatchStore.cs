using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

/// <summary>
/// Keeps the list of catches, saves it to catches.json and announces every
/// change through the CatchesChanged event.
/// </summary>
public class CatchStore
{
    private readonly string _filePath;
    private readonly List<Catch> _catches = new();

    public string? LoadError { get; private set; }
    public IReadOnlyList<Catch> Catches => _catches;

    /// <summary>Raised after any catch was added, updated, removed or toggled as favourite.</summary>
    public event EventHandler<CatchesChangedEventArgs>? CatchesChanged;

    public CatchStore(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public void Add(Catch item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Id == Guid.Empty || _catches.Any(c => c.Id == item.Id))
        {
            item.Id = Guid.NewGuid();
        }

        _catches.Add(item);
        SaveAndAnnounce(CatchChangeType.Added, item);
    }

    public void Update(Catch item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _catches.FindIndex(c => c.Id == item.Id);
        if (index < 0)
        {
            return;
        }

        _catches[index] = item;
        SaveAndAnnounce(CatchChangeType.Updated, item);
    }

    public void Remove(Guid id)
    {
        var item = _catches.FirstOrDefault(c => c.Id == id);
        if (item is null)
        {
            return;
        }

        _catches.Remove(item);
        SaveAndAnnounce(CatchChangeType.Removed, item);
    }

    public void ToggleFavorite(Guid id)
    {
        var item = _catches.FirstOrDefault(c => c.Id == id);
        if (item is null)
        {
            return;
        }

        item.IsFavorite = !item.IsFavorite;
        SaveAndAnnounce(CatchChangeType.FavoriteChanged, item);
    }

    private void SaveAndAnnounce(CatchChangeType changeType, Catch item)
    {
        try
        {
            JsonFileHelper.Save(_filePath, _catches);
        }
        finally
        {
            // The UI is refreshed even when saving failed, so it never shows stale data.
            CatchesChanged?.Invoke(this, new CatchesChangedEventArgs(changeType, item));
        }
    }

    private void Load()
    {
        if (JsonFileHelper.TryLoad<List<Catch>>(_filePath, out var loaded, out var error))
        {
            _catches.Clear();
            _catches.AddRange(loaded!);
            LoadError = null;
        }
        else
        {
            LoadError = error;
        }
    }
}
