namespace EnhancedIdeology;

// Precept-driven moodlets after a debate that does not end in a fight (docs/design.md "Sources of change").
// Shared by the precept and meme debates; the conversion attempt uses the proselytizer moodlets.
internal static class DebateAftermath
{
    // Factor of the diversity mood and opinion when both pawns share a faith: a co-believer is not a different way
    // of thinking.
    internal const float SameFaithDiversityFactor = 0.5f;

    // Mood factor of the apostasy moodlet across faiths: a foreigner who disagrees is not leaving the faith, a
    // co-believer on a different rung is.
    internal const float ForeignFaithApostacyMoodFactor = 0.5f;

    // Factor of the diversity mood and opinion at an extreme rung (Exalted or Abhorrent). The factor falls linearly
    // with rung distance to 0 at Standard, so the middle rung on each side keeps the base values of the thoughts.
    internal const float DiversityExtremeFactor = 1.5f;

    // Diversity-of-thought aftermath: how a pawn feels about the person they just debated depends on their
    // faith's stance on IdeoDiversity, not their personal opinion. A tolerant faith reads a debate as a good
    // exchange (a mood lift + warmer opinion of the other pawn); a bigoted one reads it as an affront (the
    // mirror). A neutral or silent faith produces nothing. Applied to each pawn independently, whatever the
    // outcome, but only when they hold different rungs on a debated issue. The mood stacks over all partners; the
    // opinion of one partner caps at the opinion stage of the thought, times the same factor as the mood.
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

        var tolerant = axis.HeldDelta > 0f;
        var precept = pawn.Ideo!.precepts.FirstOrDefault(p => p.def.issue?.defName == "IdeoDiversity");
        var factor = DiversityFactor(axis) * (sameFaith ? SameFaithDiversityFactor : 1f);

        var mood = ThoughtMaker.MakeThought(tolerant ? EnhancedIdeologyDefOf.EB_GoodDebate : EnhancedIdeologyDefOf.EB_BadDebate, precept);
        mood.moodPowerFactor = factor;
        pawn.needs.mood?.thoughts.memories.TryGainMemory(mood);

        var opinionDef = tolerant ? EnhancedIdeologyDefOf.EB_GoodDebateOpinion : EnhancedIdeologyDefOf.EB_BadDebateOpinion;
        GainOpinionShare(pawn, other, opinionDef, precept, opinionDef.stages[0].baseOpinionOffset * factor);
    }

    // A ladder without the extreme rung on the held side keeps the base values.
    internal static float DiversityFactor(DiversityAxis axis)
    {
        var extreme = axis.DeltaOf(axis.HeldDelta > 0f ? "IdeoDiversity_Exalted" : "IdeoDiversity_Abhorrent");
        return extreme is { } edge && edge != 0f ? DiversityExtremeFactor * axis.HeldDelta / edge : 1f;
    }

    // One debate adds an equal share of `cap`, so the stack limit for one partner reaches it exactly.
    private static void GainOpinionShare(Pawn pawn, Pawn other, ThoughtDef def, Precept? precept, float cap)
    {
        var thought = (Thought_MemorySocial)ThoughtMaker.MakeThought(def, precept);
        thought.opinionOffset = cap / def.stackLimitForSameOtherPawn;
        pawn.needs.mood?.thoughts.memories.TryGainMemory(thought, other);
    }

    // Strict-apostacy aftermath: a faith that condemns apostasy does not like to deal with dissent. Both pawns
    // are affected, whatever the outcome, but only when they hold different rungs on a debated issue. The mood
    // scales with how strict the apostasy precept is, and is smaller when the dissent comes from another faith.
    // A co-believer on a different rung is also a heretic: the opinion of them caps at the faith's apostate opinion.
    internal static void ApplyApostacy(Pawn initiator, Pawn recipient, bool rungDispute, bool sameFaith)
    {
        if (!rungDispute) return;
        GainApostacyMemories(initiator, recipient, sameFaith);
        GainApostacyMemories(recipient, initiator, sameFaith);
    }

    private static void GainApostacyMemories(Pawn pawn, Pawn other, bool sameFaith)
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

        if (sameFaith)
            GainOpinionShare(pawn, other, EnhancedIdeologyDefOf.EB_HereticCoBeliever, precept, ApostateOpinion(precept, strictness));
    }

    // The faith's opinion of an apostate, from the social thought of its apostasy precept (vanilla: -3, -5, -10).
    // A rung without that thought scales the heretic thought's stage by strictness.
    internal static float ApostateOpinion(Precept? precept, float strictness) =>
        precept?.def.comps.OfType<PreceptComp_SituationalThought>()
            .Select(comp => comp.thought)
            .FirstOrDefault(thought => thought?.workerClass == typeof(ThoughtWorker_Precept_IsApostate_Social))?
            .stages[0].baseOpinionOffset
        ?? EnhancedIdeologyDefOf.EB_HereticCoBeliever.stages[0].baseOpinionOffset * strictness;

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
