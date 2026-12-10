namespace EnhancedIdeology;

// Conversion logic: evaluates ideo candidates, draws the weighted outcome, executes ideo switches.
// All methods are static and receive IdeoTrackerData explicitly so the class carries no per-pawn state.
internal static class ConversionEvaluator
{
    // Relative-preference conversion probability toward `candidate`: 1 - opinionOfOwn/opinionOfCandidate,
    // and 0 unless the pawn genuinely prefers the candidate.
    internal static float ConversionProbability(IdeoTrackerData data, Ideo candidate)
    {
        var opinion = data.IdeoOpinion(candidate);
        var current = data.IdeoOpinion(data.Pawn.Ideo!);
        return opinion > current ? (opinion - current) / opinion : 0f;
    }

    // Read-only preview of CheckConversion(target, noBreakdown: true) after a won attempt applies its certainty
    // knock (Certainty *= knock). The knock scales only the certainty term of the own-ideo opinion, not the
    // personal or relationship terms. Exact for the draw itself; the stance pull before the draw is not included.
    internal static float ConversionChanceAfterKnock(IdeoTrackerData data, Ideo target, float knock)
    {
        var own = data.DetailedIdeoOpinion(data.Pawn.Ideo!);
        var current = Mathf.Max((own.BaseOpinion * knock) + own.PersonalOpinion + own.RelationshipOpinion, 0f);
        var opinion = data.IdeoOpinion(target);
        return opinion > current ? (opinion - current) / opinion : 0f;
    }

    // Discrete, one-shot conversion driven by acute social pressure (debates, directed attempts). The pawn's
    // real ideos and a "crisis of faith" pseudo-candidate compete in one weighted draw; if the crisis wins,
    // that is the IdeoChange breakdown. With noBreakdown the crisis candidate is not added, so it cannot take
    // draws from the real candidates. No time integration here — the event itself is the occurrence.
    // The bar is the lived own-ideo opinion (certainty plus personal and relationship terms) - the value the
    // player sees. The structural band only moves certainty through the setpoint, never the bar directly.
    internal static ConversionOutcome CheckConversion(
        IdeoTrackerData data,
        Ideo? priorityIdeo = null,
        bool noBreakdown = false,
        List<Ideo>? excludeIdeos = null,
        List<Ideo>? whitelistIdeos = null)
    {
        var pawn = data.Pawn;
        if (!ModLister.CheckIdeology("Ideoligion conversion") || pawn.DevelopmentalStage.Baby() || Find.IdeoManager.classicMode)
            return ConversionOutcome.Failure;

        var current = data.IdeoOpinion(pawn.Ideo!);
        var candidates = new List<(Ideo? ideo, float chance, float weight)>();

        // A directed attempt brings its ideo along. Only the undirected pool is limited by conversion reach.
        IEnumerable<Ideo> pool = whitelistIdeos
            ?? (priorityIdeo != null
                ? [priorityIdeo]
                : Find.IdeoManager.IdeosListForReading.Where(ideo => ConversionReach.IsReachable(pawn, ideo)));
        foreach (var ideo in pool)
        {
            if (ideo == pawn.Ideo || (excludeIdeos != null && excludeIdeos.Contains(ideo)))
                continue;

            var opinion = data.IdeoOpinion(ideo);
            if (opinion <= current)
                continue;

            candidates.Add((ideo, (opinion - current) / opinion, opinion - current));
        }

        var crisisThreshold = EffectiveCrisisThreshold(data);
        if (!noBreakdown)
            AddCrisisCandidate(candidates, current, crisisThreshold, w => w / crisisThreshold);

        var index = SelectWeightedConversion(candidates);
        LogCheckConversion(data, priorityIdeo, noBreakdown, current, crisisThreshold, candidates, index);
        if (index < 0)
            return ConversionOutcome.Failure;

        var chosen = candidates[index].ideo;
        if (chosen == null)
        {
            TriggerCrisisOfFaith(data);
            return ConversionOutcome.Breakdown;
        }

        ApplyConversion(data, chosen);
        return ConversionOutcome.Success;
    }

    // Continuous, spontaneous conversion integrated over elapsed time. Each candidate's chance is its
    // ConversionProbability treated as a hazard over ConversionInterval days, so it is invariant to how
    // finely time is sampled — tick batching never silently sets the conversion rate.
    internal static void TryBackgroundConversion(IdeoTrackerData data, float deltaDays)
    {
        var pawn = data.Pawn;
        if (deltaDays <= 0f || !ModLister.CheckIdeology("Ideoligion conversion")
            || pawn.DevelopmentalStage.Baby() || Find.IdeoManager.classicMode)
        {
            return;
        }

        var interval = EnhancedIdeologyMod.Settings.ConversionInterval;
        var current = data.IdeoOpinion(pawn.Ideo!);
        var candidates = new List<(Ideo? ideo, float chance, float weight)>();

        foreach (var ideo in Find.IdeoManager.IdeosListForReading)
        {
            if (ideo == pawn.Ideo)
                continue;

            var opinion = data.IdeoOpinion(ideo);
            if (opinion <= current || !ConversionReach.IsReachable(pawn, ideo))
                continue;

            var chance = HazardConversionChance((opinion - current) / opinion, deltaDays, interval);
            candidates.Add((ideo, chance, opinion - current));
        }

        var crisisThreshold = EffectiveCrisisThreshold(data);
        AddCrisisCandidate(candidates, current, crisisThreshold,
            w => HazardConversionChance(w / crisisThreshold, deltaDays, interval));

        // CertaintyLossFactor scales the conversion/breakdown hazard: a resistant pawn (factor < 1) clings
        // to their faith, a fragile one (factor > 1) drifts away faster. Certainty itself also damps the
        // rate: a fully certain pawn (certainty >= 1) has no spontaneous drift. An ideo that condemns
        // apostacy further resists — same scaling as PullStance (0.25x at Abhorrent). Only the spontaneous
        // path applies these; acute-event callers already fold CertaintyLossFactor into the certainty shed.
        var certaintyResistance = Mathf.Clamp01(1f - Mathf.Clamp01(data.ExtendedCertainty));
        var apostacyResistance = 1f - (EnhancedIdeologyUtilities.ApostacyStrictness(pawn.Ideo) * 0.75f);
        var index = SelectWeightedConversion(candidates,
            CertaintyLoss.Factor(pawn) * certaintyResistance * apostacyResistance);
        if (index < 0)
            return;

        var chosen = candidates[index].ideo;
        if (chosen == null)
        {
            TriggerCrisisOfFaith(data);
            return;
        }

        var oldIdeo = pawn.Ideo!;
        var oldRole = oldIdeo.GetRole(pawn);
        ApplyConversion(data, chosen);
        IdeoChangeNotifier.NotifyConversion(pawn, oldIdeo, oldRole, "EnhancedIdeology.IdeoChange.Drift");
    }

    // When the crisis-of-faith candidate wins: if the pawn's mood is already below their minor break
    // threshold, the crisis collapses into a normal mood break. Otherwise, convert to the most-preferred
    // ideo if it outrates the current, land certainty at 1.5x the crisis threshold, then enter the wander
    // mental state.
    internal static void TriggerCrisisOfFaith(IdeoTrackerData data)
    {
        var pawn = data.Pawn;
        var mood = pawn.needs.mood;
        if (mood != null && mood.CurLevel < pawn.mindState.mentalBreaker.BreakThresholdMinor)
        {
            Find.PlayLog.Add(new PlayLogEntry_CrisisOfFaith(pawn, CrisisOutcome.MoodBreak));
            pawn.mindState.mentalBreaker.TryDoRandomMoodCausedMentalBreak();
            return;
        }

        var crisisThreshold = EffectiveCrisisThreshold(data);
        var currentOpinion = data.IdeoOpinion(pawn.Ideo!);

        var bestIdeo = Find.IdeoManager.IdeosListForReading
            .Where(ii => ii != pawn.Ideo && ConversionReach.IsReachable(pawn, ii))
            .MaxByWithFallback(ii => data.IdeoOpinion(ii!));

        // The conversion is told in the crisis letter, so it gets no notification of its own.
        string? conversionText = null;
        if (bestIdeo != null && data.IdeoOpinion(bestIdeo) > currentOpinion)
        {
            var oldIdeo = pawn.Ideo!;
            var oldRole = oldIdeo.GetRole(pawn);
            ApplyConversion(data, bestIdeo);
            conversionText = "EnhancedIdeology.IdeoChange.Crisis".Translate(
                pawn.Named("PAWN"), oldIdeo.Named("OLDIDEO"), bestIdeo.Named("NEWIDEO")).Resolve()
                + IdeoChangeNotifier.RoleLostPostfix(pawn, oldIdeo, oldRole);
        }

        data.SetExtendedCertainty(1.5f * crisisThreshold);

        Find.PlayLog.Add(new PlayLogEntry_CrisisOfFaith(pawn, CrisisOutcome.Wander));
        _ = pawn.mindState.mentalStateHandler.TryStartMentalState(EnhancedIdeologyDefOf.EB_CrisisOfFaith, conversionText);
    }

    // CrisisThreshold scaled by sqrt(CertaintyLossFactor). sqrt dampens the raw stat: at 3x volatile the
    // threshold rises to ~1.73x, not the full 3x a linear scale would produce.
    internal static float EffectiveCrisisThreshold(IdeoTrackerData data) =>
        Mathf.Clamp01(EnhancedIdeologyMod.Settings.CrisisThreshold * Mathf.Sqrt(CertaintyLoss.Factor(data.Pawn)));

    // A per-window probability p, integrated over deltaDays as a hazard with the given interval.
    // Survival is multiplicative in time, so sampling the same span more finely yields the same total
    // probability — the roll cadence cannot silently change the conversion rate.
    public static float HazardConversionChance(float p, float deltaDays, float intervalDays) =>
        1f - Mathf.Pow(1f - p, deltaDays / intervalDays);

    // Adds the crisis-of-faith pseudo-candidate (null ideo) when certainty has fallen below the crisis
    // threshold. Competes in the same draw as real ideos with the same gap-based weight.
    private static void AddCrisisCandidate(
        List<(Ideo? ideo, float chance, float weight)> candidates,
        float current,
        float crisisThreshold,
        Func<float, float> chanceOf)
    {
        if (current >= crisisThreshold)
            return;

        var weight = crisisThreshold - current;
        candidates.Add((null, chanceOf(weight), weight));
    }

    // Weighted conversion draw. First rolls the competing-risks probability that *any* candidate fires
    // (1 minus the product of each candidate's survival), then picks which one proportional to weight.
    // Splitting "whether" (chance) from "which" (weight) lets the target stay discriminating by opinion
    // gap even when certainty is near zero, where ratio-based chances all saturate toward 1.
    // chanceFactor is a plain multiplier on fire probability (clamped to [0,1]).
    // Returns the chosen candidate's index, or -1 if nothing fired.
    private static int SelectWeightedConversion(
        List<(Ideo? ideo, float chance, float weight)> candidates,
        float chanceFactor = 1f)
    {
        float survival = 1f;
        foreach (var candidate in candidates)
            survival *= 1f - candidate.chance;

        var fireChance = Mathf.Clamp01((1f - survival) * chanceFactor);
        if (Rand.Value >= fireChance)
            return -1;

        float totalWeight = 0f;
        foreach (var candidate in candidates)
            totalWeight += candidate.weight;

        if (totalWeight <= 0f)
            return -1;

        var roll = Rand.Value * totalWeight;
        for (var ii = 0; ii < candidates.Count; ii++)
        {
            roll -= candidates[ii].weight;
            if (roll <= 0f)
                return ii;
        }

        return candidates.Count - 1;
    }

    // Performs the actual conversion to newIdeo. Side-effectful by nature: swaps the pawn's ideo, reseeds
    // certainty from opinion, preserves the old ideo's standing as personal opinion, records history.
    // A convert overshoots: they arrive at their old certainty plus twice the margin by which they preferred
    // the new faith, so switching feels like a step up rather than a lateral move.
    private static void ApplyConversion(IdeoTrackerData data, Ideo newIdeo)
    {
        var pawn = data.Pawn;
        var oldCertainty = pawn.ideo.Certainty;
        var oldIdeo = pawn.Ideo;
        var oldIdeoContains = pawn.ideo.PreviousIdeos.Contains(newIdeo);

        var opinionOfNew = data.IdeoOpinion(newIdeo);
        var newCertainty = Mathf.Clamp01(oldCertainty + (2f * (opinionOfNew - oldCertainty)));

        pawn.ideo.SetIdeo(newIdeo);
        newIdeo.Notify_MemberGainedByConversion();

        data.SetExtendedCertainty(newCertainty);
        data.Opinions.PersonalIdeoOpinions[newIdeo] = 0;

        // Recache first: before it, the old ideo's cached base is still the old certainty (its value while
        // it was the own ideo), so the offset below would always be zero.
        data.RecacheAllBaseOpinions();
        var oldBase = data.DetailedIdeoOpinion(oldIdeo!).BaseOpinion;
        data.AdjustPersonalOpinion(oldIdeo!, oldCertainty - oldBase);

        EnhancedIdeologyMod.DebugIf(EnhancedIdeologyMod.Settings.DebugInteractionWorkers,
            $"ApplyConversion: {pawn} {oldIdeo} -> {newIdeo}, certainty {oldCertainty:F3} -> {newCertainty:F3} " +
            $"(opinionOfNew {opinionOfNew:F3}), old ideo structural {oldBase:F3}, personal offset {oldCertainty - oldBase:+0.000;-0.000}");

        Find.PlayLog.Add(new PlayLogEntry_Conversion(pawn, newIdeo));

        if (!oldIdeoContains)
        {
            Find.HistoryEventsManager.RecordEvent(new HistoryEvent(
                HistoryEventDefOf.ConvertedNewMember,
                pawn.Named(HistoryEventArgsNames.Doer),
                newIdeo.Named(HistoryEventArgsNames.Ideo)));
        }
    }

    private static void LogCheckConversion(
        IdeoTrackerData data,
        Ideo? priorityIdeo,
        bool noBreakdown,
        float current,
        float crisisThreshold,
        List<(Ideo? ideo, float chance, float weight)> candidates,
        int index)
    {
        if (!EnhancedIdeologyMod.Settings.DebugInteractionWorkers)
            return;

        var pawn = data.Pawn;
        var own = data.DetailedIdeoOpinion(pawn.Ideo!);
        var survival = candidates.Aggregate(1f, (acc, candidate) => acc * (1f - candidate.chance));
        var candidateText = candidates.Count == 0
            ? "none"
            : string.Join("; ", candidates.Select(candidate => candidate.ideo == null
                ? $"CRISIS chance={candidate.chance:F3} weight={candidate.weight:F3}"
                : $"{candidate.ideo} opinion={data.IdeoOpinion(candidate.ideo):F3} chance={candidate.chance:F3} weight={candidate.weight:F3}"));
        var chosenText = index < 0 ? "nothing fired" : candidates[index].ideo?.ToString() ?? "CRISIS";

        EnhancedIdeologyMod.Debug(
            $"CheckConversion: pawn={pawn}, priority={priorityIdeo?.ToString() ?? "none"}, noBreakdown={noBreakdown}, " +
            $"current={current:F3} (certainty={own.BaseOpinion:F3}, personal={own.PersonalOpinion:+0.000;-0.000}, " +
            $"relationships={own.RelationshipOpinion:+0.000;-0.000}), " +
            $"structural={data.CachedStructural:F3}, setpoint={data.CachedTargetCertainty:F3}, crisisThreshold={crisisThreshold:F3}, " +
            $"candidates=[{candidateText}], fireChance={1f - survival:F3}, result={chosenText}");
    }
}
