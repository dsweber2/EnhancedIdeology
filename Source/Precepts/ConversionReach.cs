namespace EnhancedIdeology;

public enum ConversionReachMode
{
    Global,
    Exposure,
    Local,
}

internal enum Reach
{
    Reachable,
    NoContact,
    NotLocal,
}

// Decides which ideoligions a pawn can drift into without a preacher present. Only the undirected conversion
// paths (background drift, crisis of faith, ideo-change breaks, book destruction) use it. A directed attempt
// (debate, ritual, convert ability) brings its own ideo along, so it is always reachable.
internal static class ConversionReach
{
    internal static Reach Of(Pawn pawn, Ideo ideo)
    {
        var mode = EnhancedIdeologyMod.Settings.ConversionReachMode;
        if (mode == ConversionReachMode.Global || ideo == pawn.Ideo)
            return Reach.Reachable;

        var comp = Current.Game.GetComponent<GameComponent_EnhancedIdeology>();
        if (comp.Presence.IsColonyHeld(ideo) || comp.Presence.IsLocal(pawn, ideo))
            return Reach.Reachable;
        if (mode == ConversionReachMode.Local)
            return Reach.NotLocal;

        return comp.Presence.IsAllied(ideo) || comp.Contacts.Score(ideo) > IdeoContactLog.ReachThreshold
            ? Reach.Reachable
            : Reach.NoContact;
    }

    internal static bool IsReachable(Pawn pawn, Ideo ideo) => Of(pawn, ideo) == Reach.Reachable;

    // Tooltip line for an unreachable ideo; null when it is reachable.
    internal static string? UnreachableReason(Pawn pawn, Ideo ideo) => Of(pawn, ideo) switch
    {
        Reach.NoContact => "EnhancedIdeology.Unreachable.NoContact".Translate(
            Current.Game.GetComponent<GameComponent_EnhancedIdeology>().Contacts.Score(ideo).ToString("0.#", CultureInfo.InvariantCulture),
            IdeoContactLog.ReachThreshold.ToString("0.#", CultureInfo.InvariantCulture)).Resolve(),
        Reach.NotLocal => "EnhancedIdeology.Unreachable.NotLocal".Translate().Resolve(),
        _ => null,
    };
}
