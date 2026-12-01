namespace EnhancedIdeology.Tests;

public class DiversityAftermathTests : SeededTest
{
    private const float Third = 1f / 3f;

    [Theory]
    [InlineData("IdeoDiversity_Approved", DebateAftermath.DiversityExtremeMoodFactor * Third)]
    [InlineData("IdeoDiversity_Respected", DebateAftermath.DiversityExtremeMoodFactor * 2f * Third)]
    [InlineData("IdeoDiversity_Exalted", DebateAftermath.DiversityExtremeMoodFactor)]
    [InlineData("IdeoDiversity_Disapproved", DebateAftermath.DiversityExtremeMoodFactor * Third)]
    [InlineData("IdeoDiversity_Horrible", DebateAftermath.DiversityExtremeMoodFactor * 2f * Third)]
    [InlineData("IdeoDiversity_Abhorrent", DebateAftermath.DiversityExtremeMoodFactor)]
    public void CrossFaith_MoodScalesWithDistanceFromStandard(string rung, float expected)
    {
        var (world, rungs) = Setup();
        var initiator = new PawnBuilder().WithIdeo(AddIdeo(world, "Held", Rung(rungs, rung))).WithLabel("Init").Build(world);
        var recipient = new PawnBuilder().WithIdeo(AddIdeo(world, "Other", Rung(rungs, "IdeoDiversity_Standard"))).WithLabel("Recip").Build(world);

        DebateAftermath.ApplyDiversity(initiator, recipient, rungDispute: true, sameFaith: false);

        Assert.Equal(expected, Assert.Single(DiversityMoodlets(initiator)).moodPowerFactor, 4);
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

        var expected = DebateAftermath.DiversityExtremeMoodFactor * DebateAftermath.SameFaithDiversityMoodFactor;
        Assert.Equal(expected, Assert.Single(DiversityMoodlets(initiator)).moodPowerFactor, 4);
        Assert.Equal(expected, Assert.Single(DiversityMoodlets(recipient)).moodPowerFactor, 4);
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
    }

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
