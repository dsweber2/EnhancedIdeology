namespace EnhancedIdeology;

// Per-issue precept "ladder" and the distance-based opinion falloff (docs/design.md "Opinion of a rung").
//
// An issue (IssueDef) is a ladder of mutually-exclusive stance precepts ordered by
// PreceptDef.displayOrderInIssue. Rank 0 = lowest order = most permissive/approving; the top rank is
// the most forbidding. A pawn stores one preferred rung + strength per issue, and their opinion of any
// other rung on that issue is derived from rung distance rather than stored per precept.
internal static class PreceptLadder
{
    private static readonly Dictionary<IssueDef, List<PreceptDef>> _rungsCache = [];
    private static readonly Dictionary<IssueDef, float> _dontCareCache = [];
    private static readonly Dictionary<PreceptDef, float> _rankCache = [];

    // Stance rungs of an issue, permissive/pro -> forbidding/anti. This is the canonical filter vanilla's own
    // RandomizePrecepts uses (issue equality); reaction thoughts are ThoughtDefs, not PreceptDefs, so they
    // never pollute the ladder. Invisible precepts (Cannibalism_Classic, Execution_Classic, ...) are the
    // classic-mode fallback that no ideo can select; they are excluded so they do not add a phantom rung that
    // shifts every real rank. Visible classic precepts (Lovin_Free, SpouseCount_Male_MaxOne, ...) are ordinary
    // rungs: "classic" only means the precept exists without the Ideology DLC. For issues whose
    // displayOrderInIssue scrambles the axis once stacked, a PreceptPolicy order override pins the sequence.
    // LadderHeuristic gives the sequence of an issue that no table lists.
    // Rungs in PreceptPolicy.TiedRungs are left out: they share their anchor's rank, so the ladder holds one
    // rung per rank.
    public static List<PreceptDef> Rungs(IssueDef issue)
    {
        if (_rungsCache.TryGetValue(issue, out var cached))
            return cached;

        var rungs = DefDatabase<PreceptDef>.AllDefs.Where(precept => precept.issue == issue
            && precept.visible
            && !PreceptPolicy.TiedRungs.ContainsKey(precept.defName));
        List<PreceptDef> result;

        var order = PreceptPolicy.OrderOverrides.TryGetValue(issue.defName, out var overridden)
            ? overridden
            : PreceptPolicy.ConfidentGuess(issue)?.Order.ToArray();
        if (order != null)
        {
            result = [.. rungs.OrderBy(precept =>
            {
                var ix = Array.IndexOf(order, precept.defName);
                return ix >= 0 ? ix : order.Length + precept.displayOrderInIssue;
            })];
        }
        else
        {
            result = [.. rungs.OrderBy(precept => precept.displayOrderInIssue)];
        }

        _rungsCache[issue] = result;
        return result;
    }

    // Rank of a held stance within its issue ladder (index in the ordered rungs). Memoized like Rungs, which it
    // derives from: HeldRank calls it for every issue an ideo holds, on the structural opinion hot path.
    public static float RankOf(PreceptDef precept)
    {
        if (_rankCache.TryGetValue(precept, out var cached))
            return cached;

        var rank = PreceptPolicy.TiedRungs.TryGetValue(precept.defName, out var anchor)
            ? RankOfName(precept.issue!, anchor)
            : Rungs(precept.issue!).IndexOf(precept);
        _rankCache[precept] = rank;
        return rank;
    }

    // Rank of a rung by defName within its issue's (reordered) ladder, or -1f if that rung is absent (mod
    // not loaded). Used by DontCareSpec to resolve neighbour-keyed placements against the live ladder.
    public static float RankOfName(IssueDef issue, string defName)
    {
        var target = PreceptPolicy.TiedRungs.GetValueOrDefault(defName, defName);
        return Rungs(issue).FindIndex(precept => precept.defName == target);
    }

    // Rank of the neutral stance on an issue (docs/preceptPolicy.md "Don't-care placement rule"). A
    // PreceptPolicy.DontCare entry comes first, then the placement from LadderHeuristic. Otherwise an issue with
    // default rungs uses NeutralOfDefaults,
    // else -1f, one step below the most permissive explicit rung.
    public static float DontCareRank(IssueDef issue)
    {
        if (_dontCareCache.TryGetValue(issue, out var cached))
            return cached;

        var rank = PreceptPolicy.DontCare.TryGetValue(issue.defName, out var spec)
            ? spec.Resolve(issue)
            : PreceptPolicy.ConfidentGuess(issue)?.NeutralRank ?? DefaultRank(issue) ?? -1f;
        _dontCareCache[issue] = rank;
        return rank;
    }

    // Rank of a pawn with no objections on the issue. It is the neutral stance unless PreceptPolicy.Indifference
    // places it elsewhere. Indifferent trait links vote for it.
    public static float IndifferentRank(IssueDef issue) =>
        PreceptPolicy.Indifference.TryGetValue(issue.defName, out var spec) ? spec.Resolve(issue) : DontCareRank(issue);

    // When an ideo loses its rung on an issue with default rungs, vanilla adds one of them back, picked at random
    // by defaultSelectionWeight (Ideo.RemovePrecept).
    private static float? DefaultRank(IssueDef issue) =>
        NeutralOfDefaults(DefDatabase<PreceptDef>.AllDefs
            .Where(precept => precept.issue == issue && precept.visible && precept.defaultSelectionWeight > 0f)
            .Select(precept => (RankOf(precept), precept.defaultSelectionWeight))
            .ToList());

    // The rung with the highest weight is the mod author's expected stance, so it is neutral. A smaller weight only
    // lets an occasional faith take that rung. If several rungs share the highest weight, neutral is the weighted
    // mean rank of all default rungs. Null when the issue has no default rungs.
    internal static float? NeutralOfDefaults(List<(float rank, float weight)> defaults)
    {
        if (defaults.Count == 0)
            return null;

        var highest = defaults.Max(entry => entry.weight);
        var modes = defaults.Where(entry => entry.weight == highest).ToList();
        return modes.Count == 1
            ? modes[0].rank
            : defaults.Sum(entry => entry.weight * entry.rank) / defaults.Sum(entry => entry.weight);
    }

    // Index of the rung that the UI shows for a stance at `rank`. Null when the stance shows as Don't care: an
    // empty ladder, a rank below rung 0, or a Don't-care or indifferent rank that is between two rungs.
    public static int? DisplayedRung(IssueDef issue, float rank)
    {
        var rungs = Rungs(issue);
        var offRung = rank != Mathf.Round(rank) && (rank == DontCareRank(issue) || rank == IndifferentRank(issue));
        if (rank < 0f || rungs.Count == 0 || offRung)
            return null;

        return Mathf.Clamp(Mathf.RoundToInt(rank), 0, rungs.Count - 1);
    }

    // Invisible classic precept for an issue, or null if none exists. Display code uses its label for an ideo with
    // no rung on the issue (classic mode, or an issue added by a mod after the ideo was made).
    public static PreceptDef? ClassicFallback(IssueDef issue) =>
        DefDatabase<PreceptDef>.AllDefs.FirstOrDefault(precept =>
            precept.issue == issue && precept.classic && !precept.visible && !precept.label.NullOrEmpty());

    // Opinion of targetRank given the pawn prefers preferredRank with the given strength, over a ladder
    // spanning [minRank, maxRank] (extent includes the virtual Don't-care rung when the issue is absent-able).
    // Falloff is linear in rung distance: +strength at the preferred rung, falling to
    // -oppositionScale·strength at the FARTHER ladder end (t = 1), crossing zero at 1/(1+oppositionScale) of
    // the way out. The nearer extreme comes out softer, scaled by its shorter distance - it is closer to the
    // pawn's view. oppositionScale (0-1) sets how strongly the far extreme is opposed: 0 fades to mere
    // indifference there, 1 is full opposition. (docs/design.md "Opinion of a rung")
    public static float OpinionOnPrecept(
        float preferredRank, float targetRank, float minRank, float maxRank, float strength, float oppositionScale)
    {
        var maxDist = Mathf.Max(preferredRank - minRank, maxRank - preferredRank);
        if (maxDist <= 0f)
        {
            // Single-rung issue (or preferred sits alone): no spread, holding it is pure agreement.
            return strength;
        }

        var t = Mathf.Abs(targetRank - preferredRank) / maxDist;
        return strength * (1f - (t * (1f + oppositionScale)));
    }
}
