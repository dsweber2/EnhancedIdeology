namespace EnhancedIdeology;

// Rolling one-year record of positive contact with each ideoligion. Each credit keeps its own tick, so it
// expires on its own. In Exposure mode an ideo is reachable while its summed credit is above ReachThreshold.
internal sealed class IdeoContactLog : IExposable
{
    internal const float ReachThreshold = 6f;
    internal const int WindowTicks = GenDate.TicksPerYear;

    // A non-hostile group on a player map: credited when first seen, then again for each full day it stays.
    internal const float GroupPerDay = 1f;
    internal const float CaravanVisit = 2f;
    internal const float Quest = 1f;
    // A fifth of a trader visit: a voice on the radio, not a person in the room.
    internal const float Radio = 0.4f;

    private readonly record struct Credit(Ideo Ideo, int Tick, float Value);

    private List<Credit> credits = [];
    private readonly Dictionary<Ideo, float> scores = [];

    // Lord loadID to the tick it was first seen and the full days already credited.
    private Dictionary<int, int> lordFirstSeen = [];
    private Dictionary<int, int> lordDaysCredited = [];

    internal float Score(Ideo ideo) => scores.GetValueOrDefault(ideo);

    internal void Add(Ideo ideo, float value, int tick)
    {
        credits.Add(new Credit(ideo, tick, value));
        scores[ideo] = Score(ideo) + value;
    }

    // Credits each ideo of a non-hostile group once on first sight, then once more per full day on the map.
    internal void SeeGroup(int lordId, IReadOnlyCollection<Ideo> ideos, int tick)
    {
        if (!lordFirstSeen.TryGetValue(lordId, out var firstSeen))
        {
            lordFirstSeen[lordId] = tick;
            lordDaysCredited[lordId] = 0;
            foreach (var ideo in ideos)
                Add(ideo, GroupPerDay, tick);
            return;
        }

        var days = (tick - firstSeen) / GenDate.TicksPerDay;
        var credited = lordDaysCredited[lordId];
        for (; credited < days; credited++)
        {
            foreach (var ideo in ideos)
                Add(ideo, GroupPerDay, tick);
        }
        lordDaysCredited[lordId] = credited;
    }

    // Drops credits older than the window, and groups that have left every map.
    internal void Prune(int tick, ICollection<int> liveLords)
    {
        credits.RemoveAll(credit => tick - credit.Tick > WindowTicks);
        foreach (var lordId in lordFirstSeen.Keys.Where(id => !liveLords.Contains(id)).ToList())
        {
            _ = lordFirstSeen.Remove(lordId);
            _ = lordDaysCredited.Remove(lordId);
        }
        RecomputeScores();
    }

    private void RecomputeScores()
    {
        scores.Clear();
        foreach (var credit in credits)
            scores[credit.Ideo] = Score(credit.Ideo) + credit.Value;
    }

    public void ExposeData()
    {
        List<Ideo> ideos = [];
        List<int> ticks = [];
        List<float> values = [];
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            ideos = credits.Select(credit => credit.Ideo).ToList();
            ticks = credits.Select(credit => credit.Tick).ToList();
            values = credits.Select(credit => credit.Value).ToList();
        }

        Scribe_Collections.Look(ref ideos, "contactIdeos", LookMode.Reference);
        Scribe_Collections.Look(ref ticks, "contactTicks", LookMode.Value);
        Scribe_Collections.Look(ref values, "contactValues", LookMode.Value);
        Scribe_Collections.Look(ref lordFirstSeen, "contactLordFirstSeen", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref lordDaysCredited, "contactLordDaysCredited", LookMode.Value, LookMode.Value);

        if (Scribe.mode != LoadSaveMode.PostLoadInit)
            return;

        lordFirstSeen ??= [];
        lordDaysCredited ??= [];
        credits = [];
        if (ideos != null && ticks != null && values != null)
        {
            // A deleted ideoligion resolves to null; its credits go with it.
            for (var ii = 0; ii < ideos.Count; ii++)
            {
                if (ideos[ii] != null)
                    credits.Add(new Credit(ideos[ii], ticks[ii], values[ii]));
            }
        }
        RecomputeScores();
    }
}
