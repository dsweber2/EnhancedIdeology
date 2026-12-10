namespace EnhancedIdeology;

// Snapshot of which ideoligions are near the colony, rebuilt on each contact scan. Not saved: the scan runs
// again on load.
internal sealed class IdeoPresence
{
    // Held by a colonist, slave or prisoner of the colony, anywhere.
    internal HashSet<Ideo> Colony { get; } = [];

    // Held by a faction allied with the player.
    internal HashSet<Ideo> Allied { get; } = [];

    // Per map or caravan: ideos of the non-hostile pawns there, and for a caravan, of the settlement it visits.
    internal Dictionary<object, HashSet<Ideo>> Local { get; } = [];

    internal bool IsColonyHeld(Ideo ideo) => Colony.Contains(ideo);

    internal bool IsAllied(Ideo ideo) => Allied.Contains(ideo);

    internal bool IsLocal(Pawn pawn, Ideo ideo)
    {
        object? place = pawn.GetCaravan() ?? (object?)pawn.MapHeld;
        return place != null && Local.TryGetValue(place, out var ideos) && ideos.Contains(ideo);
    }

    internal void Clear()
    {
        Colony.Clear();
        Allied.Clear();
        Local.Clear();
    }
}
