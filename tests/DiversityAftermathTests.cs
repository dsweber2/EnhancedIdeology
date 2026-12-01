namespace EnhancedIdeology.Tests;

public class DiversityAftermathTests : SeededTest
{
    private const float Third = 1f / 3f;

    [Theory]
    [InlineData("IdeoDiversity_Approved", DebateAftermath.DiversityExtremeFactor * Third)]
    [InlineData("IdeoDiversity_Respected", DebateAftermath.DiversityExtremeFactor * 2f * Third)]
    [InlineData("IdeoDiversity_Exalted", DebateAftermath.DiversityExtremeFactor)]
    [InlineData("IdeoDiversity_Disapproved", DebateAftermath.DiversityExtremeFactor * Third)]
    [InlineData("IdeoDiversity_Horrible", DebateAftermath.DiversityExtremeFactor * 2f * Third)]
    [InlineData("IdeoDiversity_Abhorrent", DebateAftermath.DiversityExtremeFactor)]
    public void CrossFaith_MoodScalesWithDistanceFromStandard(string rung, float expected)
    {
        var (world, rungs) = Setup();
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "Held", Rung(rungs, rung))).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "Other", Rung(rungs, "IdeoDiversity_Standard"))).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: false);

        Assert.Equal(expected, Assert.Single(DiversityMoodlets(initiator)).moodPowerFactor, 4);
        var opinion = Assert.Single(DiversityOpinions(initiator));
        Assert.Equal(Math.Abs(OpinionCap) * expected / OpinionStacks, Math.Abs(opinion.opinionOffset), 4);
        Assert.Equal(recipient, opinion.otherPawn);
    }

    [Theory]
    [InlineData("IdeoDiversity_Exalted", "EB_GoodDebate")]
    [InlineData("IdeoDiversity_Abhorrent", "EB_BadDebate")]
    public void Extremes_UseTheMatchingThought(string rung, string thoughtName)
    {
        var (world, rungs) = Setup();
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "Held", Rung(rungs, rung))).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "Other", Rung(rungs, "IdeoDiversity_Standard"))).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: false);

        Assert.Equal(thoughtName, Assert.Single(DiversityMoodlets(initiator)).def.defName);
        Assert.Equal(thoughtName + "Opinion", Assert.Single(DiversityOpinions(initiator)).def.defName);
    }

    [Fact]
    public void Bigoted_OpinionIsNegative_AndTheMoodHasNoPartner()
    {
        var (world, rungs) = Setup();
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "Held", Rung(rungs, "IdeoDiversity_Abhorrent"))).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "Other", Rung(rungs, "IdeoDiversity_Standard"))).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: false);

        Assert.True(Assert.Single(DiversityOpinions(initiator)).opinionOffset < 0f);
        Assert.Null(Assert.Single(DiversityMoodlets(initiator)).otherPawn);
    }

    [Fact]
    public void NoRungDispute_GivesNoMoodlet()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Bigoted", Rung(rungs, "IdeoDiversity_Abhorrent"));
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: false, sameFaith: true);

        Assert.Empty(DiversityMoodlets(initiator));
        Assert.Empty(DiversityMoodlets(recipient));
        Assert.Empty(DiversityOpinions(initiator));
        Assert.Empty(DiversityOpinions(recipient));
    }

    [Fact]
    public void Standard_GivesNoMoodlet()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Neutral", Rung(rungs, "IdeoDiversity_Standard"));
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: true);

        Assert.Empty(DiversityMoodlets(initiator));
        Assert.Empty(DiversityMoodlets(recipient));
    }

    [Fact]
    public void SameFaith_ReducesTheMoodlet()
    {
        var (world, rungs) = Setup();
        var ideo = AddIdeo(world, "Bigoted", Rung(rungs, "IdeoDiversity_Abhorrent"));
        var initiator = new PawnBuilder().WithIdeo(ideo).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(ideo).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: true);

        var expected = DebateAftermath.DiversityExtremeFactor * DebateAftermath.SameFaithDiversityFactor;
        Assert.Equal(expected, Assert.Single(DiversityMoodlets(initiator)).moodPowerFactor, 4);
        Assert.Equal(expected, Assert.Single(DiversityMoodlets(recipient)).moodPowerFactor, 4);
        Assert.Equal(OpinionCap * expected / OpinionStacks, Assert.Single(DiversityOpinions(initiator)).opinionOffset, 4);
    }

    [Fact]
    public void LadderWithoutTheExtremeRung_KeepsTheBaseMood()
    {
        var world = new SimWorld();
        world.Initialize();
        RegisterThoughts();
        var (_, rungs) = SimIssues.Ladder("IdeoDiversity",
            "IdeoDiversity_Disapproved", "IdeoDiversity_Standard", "IdeoDiversity_Approved");
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "Held", rungs[0])).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "Other", rungs[1])).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: false);

        Assert.Equal(1f, Assert.Single(DiversityMoodlets(initiator)).moodPowerFactor, 4);
    }

    private const float OpinionCap = -7f;
    private const int OpinionStacks = 3;

    private static List<Thought_MemorySocial> DiversityOpinions(Pawn pawn) =>
        [.. pawn.needs.mood.thoughts.memories.Memories.OfType<Thought_MemorySocial>().Where(memory =>
            memory.def == EnhancedIdeologyDefOf.EB_GoodDebateOpinion || memory.def == EnhancedIdeologyDefOf.EB_BadDebateOpinion)];

    private static List<Thought_Memory> DiversityMoodlets(Pawn pawn) =>
        [.. pawn.needs.mood.thoughts.memories.Memories.Where(memory =>
            memory.def == EnhancedIdeologyDefOf.EB_GoodDebate || memory.def == EnhancedIdeologyDefOf.EB_BadDebate)];

    private static PreceptDef Rung(PreceptDef[] rungs, string name) => rungs.First(def => def.defName == name);

    private static Ideo AddIdeo(SimWorld world, string name, PreceptDef diversityRung)
    {
        var ideo = new IdeoBuilder().WithName(name).AddPrecept(diversityRung).Build();
        world.AddIdeo(ideo);
        return ideo;
    }

    private static void RegisterThoughts()
    {
        EnhancedIdeologyDefOf.EB_GoodDebate = new ThoughtDef { defName = "EB_GoodDebate" };
        EnhancedIdeologyDefOf.EB_BadDebate = new ThoughtDef { defName = "EB_BadDebate" };
        EnhancedIdeologyDefOf.EB_GoodDebateOpinion = OpinionDef("EB_GoodDebateOpinion", -OpinionCap);
        EnhancedIdeologyDefOf.EB_BadDebateOpinion = OpinionDef("EB_BadDebateOpinion", OpinionCap);
    }

    private static ThoughtDef OpinionDef(string name, float opinion) => new()
    {
        defName = name,
        thoughtClass = typeof(Thought_MemorySocial),
        stackLimitForSameOtherPawn = OpinionStacks,
        stages = [new ThoughtStage { baseOpinionOffset = opinion }],
    };

    private static (SimWorld world, PreceptDef[] rungs) Setup()
    {
        var world = new SimWorld();
        world.Initialize();
        RegisterThoughts();
        var (_, rungs) = SimIssues.Ladder("IdeoDiversity",
            "IdeoDiversity_Abhorrent", "IdeoDiversity_Horrible", "IdeoDiversity_Disapproved", "IdeoDiversity_Standard",
            "IdeoDiversity_Approved", "IdeoDiversity_Respected", "IdeoDiversity_Exalted");
        return (world, rungs);
    }
}
