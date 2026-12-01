namespace EnhancedIdeology.Tests;

public class ApostacyAftermathTests : SeededTest
{
    [Fact]
    public void RungsDiffer_ConvictionGapOnSameRung_IsNotADispute()
    {
        var (issue, _) = SimIssues.Ladder("TopicIssue", "Permissive", "Forbidding");
        Assert.False(InteractionWorker_IdeologicalDebatePrecept.RungsDiffer(issue, (0f, 5f), (0f, 25f)));
    }

    [Fact]
    public void RungsDiffer_DriftThatShowsTheSameRung_IsNotADispute()
    {
        var (issue, _) = SimIssues.Ladder("TopicIssue", "Permissive", "Forbidding");
        Assert.False(InteractionWorker_IdeologicalDebatePrecept.RungsDiffer(issue, (0f, 15f), (0.3f, 15f)));
    }

    [Fact]
    public void RungsDiffer_DifferentRungs_IsADispute()
    {
        var (issue, _) = SimIssues.Ladder("TopicIssue", "Permissive", "Forbidding");
        Assert.True(InteractionWorker_IdeologicalDebatePrecept.RungsDiffer(issue, (0f, 15f), (0.7f, 15f)));
    }

    [Fact]
    public void RungsDiffer_DontCareBetweenRungs_DiffersFromTheNeighbourRung()
    {
        var (issue, _) = ApostasyLadder();
        var dontCare = PreceptLadder.DontCareRank(issue);
        Assert.NotEqual(dontCare, Mathf.Round(dontCare));

        Assert.True(InteractionWorker_IdeologicalDebatePrecept.RungsDiffer(issue, (dontCare, 15f), (Mathf.Round(dontCare), 15f)));
    }

    [Fact]
    public void NoRungDispute_GivesNoMoodlet()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Strict", rungs[2]);
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: false, sameFaith: true);

        Assert.Empty(ApostasyMoodlets(initiator));
        Assert.Empty(ApostasyMoodlets(recipient));
        Assert.Empty(HereticOpinions(initiator));
        Assert.Empty(HereticOpinions(recipient));
    }

    [Fact]
    public void StrictestRung_CrossFaith_GivesBothPawnsTheForeignFaithMoodlet()
    {
        var (world, rungs) = Setup();
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "StrictA", rungs[2])).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "StrictB", rungs[2])).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: true, sameFaith: false);

        var expected = DebateAftermath.ForeignFaithApostacyMoodFactor;
        Assert.Equal(expected, Assert.Single(ApostasyMoodlets(initiator)).moodPowerFactor, 5);
        Assert.Equal(expected, Assert.Single(ApostasyMoodlets(recipient)).moodPowerFactor, 5);
        Assert.Empty(HereticOpinions(initiator));
        Assert.Empty(HereticOpinions(recipient));
    }

    [Fact]
    public void SameFaith_HereticOpinionIsAShareOfTheApostateOpinion()
    {
        var (world, rungs) = Setup();
        const float apostateOpinion = -5f;
        rungs[2].comps.Add(new PreceptComp_SituationalThought
        {
            thought = new ThoughtDef
            {
                defName = "IsApostate_Test_Social",
                workerClass = typeof(ThoughtWorker_Precept_IsApostate_Social),
                stages = [new ThoughtStage { baseOpinionOffset = apostateOpinion }],
            },
        });
        var ideo = AddIdeo(world, "Strict", rungs[2]);
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: true, sameFaith: true);

        var opinion = Assert.Single(HereticOpinions(initiator));
        Assert.Equal(apostateOpinion / HereticStacks, opinion.opinionOffset, 5);
        Assert.Equal(recipient, opinion.otherPawn);
        Assert.Equal(initiator, Assert.Single(HereticOpinions(recipient)).otherPawn);
    }

    [Fact]
    public void SameFaith_RungWithoutApostateThought_ScalesTheHereticStageByStrictness()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Middle", rungs[1]);
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);
        var strictness = EnhancedIdeologyUtilities.ApostacyStrictness(ideo);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: true, sameFaith: true);

        Assert.Equal(HereticStage * strictness / HereticStacks, Assert.Single(HereticOpinions(initiator)).opinionOffset, 5);
    }

    [Fact]
    public void MiddleRung_ScalesTheMoodletByStrictness()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Middle", rungs[1]);
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);
        var strictness = EnhancedIdeologyUtilities.ApostacyStrictness(ideo);
        Assert.InRange(strictness, 0.01f, 0.99f);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: true, sameFaith: true);

        Assert.Equal(strictness, Assert.Single(ApostasyMoodlets(initiator)).moodPowerFactor, 5);
    }

    [Fact]
    public void PermissiveRung_GivesNoMoodlet()
    {
        var (world, rungs) = Setup();
        var permissive = new PawnBuilder().WithIdeo(AddIdeo(world, "Permissive", rungs[0])).WithLabel("Init").Build(world);
        var strict = new PawnBuilder().WithIdeo(AddIdeo(world, "Strict", rungs[2])).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyApostacy(permissive, strict, rungDispute: true, sameFaith: false);

        Assert.Empty(ApostasyMoodlets(permissive));
        Assert.Single(ApostasyMoodlets(strict));
    }

    [Fact]
    public void SameFaith_GivesTheFullMoodlet()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Strict", rungs[2]);
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyApostacy(initiator, recipient, rungDispute: true, sameFaith: true);

        Assert.Equal(1f, Assert.Single(ApostasyMoodlets(initiator)).moodPowerFactor, 5);
    }

    [Fact]
    public void SameFaithDebate_ConvictionGapOnly_GivesNoMoodlet()
    {
        var (world, rungs) = Setup();
        var (topicIssue, topicRungs) = SimIssues.Ladder("TopicIssue", "Permissive", "Forbidding");
        var ideo = new IdeoBuilder().WithName("Shared").AddPrecept(topicRungs[0]).AddPrecept(rungs[2]).Build();
        world.AddIdeo(ideo);
        var initiator = new PawnBuilder()
            .WithIdeo(ideo).WithCertainty(1f).WithConversionPower(5f).WithSocialImpact(2f).WithLabel("Strong").Build(world);
        var recipient = new PawnBuilder()
            .WithIdeo(ideo).WithCertainty(0.3f).WithConversionPower(0.1f).WithLabel("Weak").Build(world);
        world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(initiator).ShiftIssueStance(topicIssue, 0f, 0f, +50f);
        world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(recipient).ShiftIssueStance(topicIssue, 0f, 0f, -50f);

        var worker = new InteractionWorker_IdeologicalDebatePrecept();
        worker.Interacted(initiator, recipient, [], out _, out _, out _, out _);

        Assert.Equal(topicIssue, worker.topic);
        Assert.Empty(ApostasyMoodlets(initiator));
        Assert.Empty(ApostasyMoodlets(recipient));
    }

    [Fact]
    public void CrossFaithDebate_DifferentRungs_GivesBothPawnsTheMoodlet()
    {
        var (world, rungs) = Setup();
        var (topicIssue, topicRungs) = SimIssues.Ladder("TopicIssue", "Permissive", "Forbidding");
        var initiatorIdeo = new IdeoBuilder().WithName("Evangelist").AddPrecept(topicRungs[0]).AddPrecept(rungs[2]).Build();
        var recipientIdeo = new IdeoBuilder().WithName("Skeptic").AddPrecept(topicRungs[1]).AddPrecept(rungs[2]).Build();
        world.AddIdeo(initiatorIdeo);
        world.AddIdeo(recipientIdeo);
        var initiator = new PawnBuilder()
            .WithIdeo(initiatorIdeo).WithCertainty(1f).WithConversionPower(5f).WithSocialImpact(2f).WithLabel("Strong").Build(world);
        var recipient = new PawnBuilder()
            .WithIdeo(recipientIdeo).WithCertainty(0.3f).WithConversionPower(0.1f).WithLabel("Weak").Build(world);

        var worker = new InteractionWorker_IdeologicalDebatePrecept();
        worker.Interacted(initiator, recipient, [], out _, out _, out _, out _);

        Assert.Equal(topicIssue, worker.topic);
        Assert.Equal(initiator, worker.lastWinner);
        Assert.Single(ApostasyMoodlets(initiator));
        Assert.Single(ApostasyMoodlets(recipient));
    }

    private const float HereticStage = -10f;
    private const int HereticStacks = 3;

    private static List<Thought_MemorySocial> HereticOpinions(Pawn pawn) =>
        [.. pawn.needs.mood.thoughts.memories.Memories.OfType<Thought_MemorySocial>()
            .Where(memory => memory.def == EnhancedIdeologyDefOf.EB_HereticCoBeliever)];

    private static List<Thought_Memory> ApostasyMoodlets(Pawn pawn) =>
        [.. pawn.needs.mood.thoughts.memories.Memories.Where(memory => memory.def == EnhancedIdeologyDefOf.EB_ApostacyDebated)];

    private static Ideo AddIdeo(SimWorld world, string name, PreceptDef apostasyRung)
    {
        var ideo = new IdeoBuilder().WithName(name).AddPrecept(apostasyRung).Build();
        world.AddIdeo(ideo);
        return ideo;
    }

    // Apostasy is not a debate topic here, so the only debatable issue is the one a test adds.
    private static (IssueDef issue, PreceptDef[] rungs) ApostasyLadder()
    {
        var ladder = SimIssues.Ladder("Apostasy", "VME_Apostasy_Accepted", "Apostasy_Disapproved", "ApostasyStrict");
        PreceptPolicy.RegisterCategory("Apostasy", PreceptCategory.PositiveOnly);
        return ladder;
    }

    private static (SimWorld world, PreceptDef[] rungs) Setup()
    {
        EnhancedIdeologyDefOf.EB_ApostacyDebated = new ThoughtDef { defName = "EB_ApostacyDebated" };
        EnhancedIdeologyDefOf.EB_HereticCoBeliever = new ThoughtDef
        {
            defName = "EB_HereticCoBeliever",
            thoughtClass = typeof(Thought_MemorySocial),
            stackLimitForSameOtherPawn = HereticStacks,
            stages = [new ThoughtStage { baseOpinionOffset = HereticStage }],
        };
        var world = new SimWorld();
        world.Initialize();
        return (world, ApostasyLadder().rungs);
    }
}
