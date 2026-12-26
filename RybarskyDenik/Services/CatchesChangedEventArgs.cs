using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

public enum CatchChangeType
{
    Added,
    Updated,
    Removed,
    FavoriteChanged
}

/// <summary>Arguments for <see cref="CatchStore.CatchesChanged"/>.</summary>
public class CatchesChangedEventArgs : EventArgs
{
    public CatchChangeType ChangeType { get; }
    public Catch? Catch { get; }

    public CatchesChangedEventArgs(CatchChangeType changeType, Catch? item)
    {
        ChangeType = changeType;
        Catch = item;
    }
}
