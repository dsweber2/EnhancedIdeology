namespace EnhancedIdeology;

// Precept-driven moodlets after a debate that does not end in a fight (docs/design.md "Sources of change").
// Shared by the precept and meme debates; the conversion attempt uses the proselytizer moodlets.
internal static class DebateAftermath
{
    // Mood factor of the diversity moodlet when both pawns share a faith: a co-believer is not a different way of thinking.
    internal const float SameFaithDiversityMoodFactor = 0.5f;

    // Mood factor of the apostasy moodlet across faiths: a foreigner who disagrees is not leaving the faith, a
    // co-believer on a different rung is.
    internal const float ForeignFaithApostacyMoodFactor = 0.5f;

    // Mood factor of a diversity moodlet at an extreme rung (Exalted or Abhorrent). The factor falls linearly with
    // rung distance to 0 at Standard, so the middle rung on each side keeps the base mood of the thought.
    internal const float DiversityExtremeMoodFactor = 1.5f;

    // Diversity-of-thought aftermath: how a pawn feels about the person they just debated depends on their
    // faith's stance on IdeoDiversity, not their personal opinion. A tolerant faith reads a debate as a good
    // exchange (a mood lift + warmer opinion of the other pawn); a bigoted one reads it as an affront (the
    // mirror). A neutral or silent faith produces nothing. Applied to each pawn independently, whatever the
    // outcome, but only when they hold different rungs on a debated issue.
    internal static void ApplyDiversity(Pawn initiator, Pawn recipient, bool rungDispute, bool sameFaith)
    {
        if (!rungDispute) return;
        GainDiversityMemory(initiator, recipient, sameFaith);
        GainDiversityMemory(recipient, initiator, sameFaith);
    }

    private static void GainDiversityMemory(Pawn pawn, Pawn other, bool sameFaith)
    {
        if (DiversityAxis.Of(pawn.Ideo!) is not { } axis || Mathf.Abs(axis.HeldDelta) <= 0.5f)
            return;

        var thoughtDef = axis.HeldDelta > 0f ? EnhancedIdeologyDefOf.EB_GoodDebate : EnhancedIdeologyDefOf.EB_BadDebate;
        var precept = pawn.Ideo!.precepts.FirstOrDefault(p => p.def.issue?.defName == "IdeoDiversity");
        var thought = ThoughtMaker.MakeThought(thoughtDef, precept);
        thought.moodPowerFactor = DiversityMoodFactor(axis) * (sameFaith ? SameFaithDiversityMoodFactor : 1f);
        pawn.needs.mood?.thoughts.memories.TryGainMemory(thought, other);
    }

    // A ladder without the extreme rung on the held side keeps the base mood.
    internal static float DiversityMoodFactor(DiversityAxis axis)
    {
        var extreme = axis.DeltaOf(axis.HeldDelta > 0f ? "IdeoDiversity_Exalted" : "IdeoDiversity_Abhorrent");
        return extreme is { } edge && edge != 0f ? DiversityExtremeMoodFactor * axis.HeldDelta / edge : 1f;
    }

    // Strict-apostacy aftermath: a faith that condemns apostasy does not like to deal with dissent. Both pawns
    // are affected, whatever the outcome, but only when they hold different rungs on a debated issue. The mood
    // scales with how strict the apostasy precept is, and is smaller when the dissent comes from another faith.
    internal static void ApplyApostacy(Pawn initiator, Pawn recipient, bool rungDispute, bool sameFaith)
    {
        if (!rungDispute) return;
        GainApostacyDebatedMemory(initiator, sameFaith);
        GainApostacyDebatedMemory(recipient, sameFaith);
    }

    private static void GainApostacyDebatedMemory(Pawn pawn, bool sameFaith)
    {
        var strictness = EnhancedIdeologyUtilities.ApostacyStrictness(pawn.Ideo);
        if (strictness <= 0f)
        {
            return;
        }
        var apostacyIssue = DefDatabase<IssueDef>.GetNamedSilentFail("Apostasy");
        var precept = apostacyIssue != null ? pawn.Ideo!.precepts.FirstOrDefault(p => p.def.issue == apostacyIssue) : null;
        var thought = ThoughtMaker.MakeThought(EnhancedIdeologyDefOf.EB_ApostacyDebated, precept);
        thought.moodPowerFactor = strictness * (sameFaith ? 1f : ForeignFaithApostacyMoodFactor);
        pawn.needs.mood?.thoughts.memories.TryGainMemory(thought);
        EnhancedIdeologyMod.DebugIf(EnhancedIdeologyMod.Settings.DebugInteractionWorkers, $"ApplyApostacy: {pawn} gained EB_ApostacyDebated (moodPowerFactor={thought.moodPowerFactor:F2})");
    }

    // Proselytizer aftermath: a pawn from a proselytizing faith finds cross-ideo debates fulfilling,
    // with an even stronger boost when they successfully convert the other pawn.
    internal static void ApplyProselytizer(Pawn initiator, bool crossIdeo, bool initiatorConverted)
    {
        if (!crossIdeo) return;
        if (initiator.Ideo?.memes.Contains(EnhancedIdeologyDefOf.Proselytizer) != true) return;

        var thought = initiatorConverted
            ? EnhancedIdeologyDefOf.EB_ProselytizerConverted
            : EnhancedIdeologyDefOf.EB_ProselytizerDebated;
        GainProselytizerMemory(initiator, thought);
        EnhancedIdeologyMod.DebugIf(EnhancedIdeologyMod.Settings.DebugInteractionWorkers, $"ApplyProselytizer: {initiator} gained {thought.defName}");
    }

    internal static void GainProselytizerMemory(Pawn pawn, ThoughtDef thoughtDef)
    {
        var precept = pawn.Ideo!.precepts.FirstOrDefault(p => p.def.associatedMemes?.Contains(EnhancedIdeologyDefOf.Proselytizer) == true);
        var thought = (Thought_MemeMemory)ThoughtMaker.MakeThought(thoughtDef);
        thought.sourcePrecept = precept;
        thought.SourceMemeLabel = precept == null ? EnhancedIdeologyDefOf.Proselytizer.LabelCap : null;
        pawn.needs.mood?.thoughts.memories.TryGainMemory(thought);
    }
}
