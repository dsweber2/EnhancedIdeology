namespace EnhancedIdeology;

// The conversion ritual outcome (docs/design.md "Belief change"). Kept free of Harmony and ritual types so it
// compiles into the tests; HarmonyPatches/RitualOutcomeEffectWorker_Conversion_Reroute calls it.
// A good outcome pulls the convertee's Moral stances toward the ritual's faith, knocks certainty, then checks
// conversion. A bad outcome entrenches the convertee in their own faith and raises certainty.
internal static class ConversionRitual
{
    internal const float PullMultiplier = 4f;
    internal const float EntrenchMultiplier = 1.5f;

    // Certainty multiplier for an outcome. A good outcome is twice the Convert ability's knock per positivity step.
    // A bad outcome inverts the knock once per step, so the boost stays smaller than the loss.
    internal static float CertaintyFactor(int positivityIndex, float knock) =>
        positivityIndex > 0
            ? Mathf.Pow(knock, 2f * positivityIndex)
            : Mathf.Pow(knock, positivityIndex);

    internal static void Apply(Pawn convertee, Ideo ritualIdeo, int positivityIndex)
    {
        var ownIdeo = convertee.Ideo;
        if (positivityIndex == 0 || ownIdeo == null)
        {
            return;
        }

        var comp = Current.Game.GetComponent<GameComponent_EnhancedIdeology>();
        var tracker = comp.PawnTracker.EnsurePawnHasIdeoTracker(convertee);
        var success = positivityIndex > 0;
        var stanceIdeo = success ? ritualIdeo : ownIdeo;
        var step = ConvictionMath.RitualBaseArc
            * Math.Abs(positivityIndex)
            * CertaintyLoss.Factor(convertee)
            * (success ? PullMultiplier : EntrenchMultiplier);

        foreach (var precept in stanceIdeo.precepts)
        {
            var issue = precept.def.issue;
            if (issue == null || PreceptPolicy.CategoryOf(issue) != PreceptCategory.Moral)
            {
                continue;
            }

            ConvictionMath.ApplyRitualPull(comp, convertee, issue, IssueStanceTracker.HeldRank(stanceIdeo, issue),
                ConvictionScale.AbsoluteMaxConvictionStrength, step);
        }

        var certaintyBefore = tracker.ExtendedCertainty;
        tracker.SetExtendedCertainty(certaintyBefore * CertaintyFactor(positivityIndex, EnhancedIdeologyMod.Settings.ConversionCertaintyKnock));
        EnhancedIdeologyMod.DebugIf(EnhancedIdeologyMod.Settings.DebugInteractionWorkers,
            $"ConversionRitual {positivityIndex}: {convertee} toward {stanceIdeo}, certainty {certaintyBefore:F3} -> {tracker.ExtendedCertainty:F3}");

        if (!success)
        {
            return;
        }

        var oldRole = ownIdeo.GetRole(convertee);
        if (tracker.CheckConversion(ritualIdeo, noBreakdown: true) == ConversionOutcome.Success)
        {
            IdeoChangeNotifier.NotifyConversion(convertee, ownIdeo, oldRole, "EnhancedIdeology.IdeoChange.Ritual");
        }
    }
}
