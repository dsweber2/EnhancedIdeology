namespace EnhancedIdeology.Tests;

// The conversion ritual outcome. The convertee is very certain of a faith that opposes the ritual's faith on
// every issue, so a single ritual cannot convert them and the certainty change is exact.
public class ConversionRitualTests : SeededTest
{
    [Theory]
    [InlineData(2, 0.4096f)]
    [InlineData(1, 0.64f)]
    [InlineData(-1, 1.25f)]
    [InlineData(-2, 1.5625f)]
    public void CertaintyFactor_ScalesTheAbilityKnockByOutcome(int positivityIndex, float expected)
    {
        Assert.Equal(expected, ConversionRitual.CertaintyFactor(positivityIndex, 0.8f), 4);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void GoodOutcome_PullsTowardRitualFaith_AndKnocksCertainty(int positivityIndex)
    {
        var (world, ritualIdeo, convertee, issues) = OpposedFaiths();
        var tracker = world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(convertee);
        var ranksBefore = issues.ToDictionary(issue => issue, issue => Stance(tracker, issue).rank);
        var ownIdeo = convertee.Ideo;
        var certaintyBefore = tracker.ExtendedCertainty;

        ConversionRitual.Apply(convertee, ritualIdeo, positivityIndex);

        Assert.Equal(ownIdeo, convertee.Ideo);
        foreach (var issue in issues)
        {
            Assert.True(Stance(tracker, issue).rank < ranksBefore[issue], $"Expected {issue.defName} to move toward the ritual's rung.");
        }
        Assert.Equal(certaintyBefore * ConversionRitual.CertaintyFactor(positivityIndex, 0.8f), tracker.ExtendedCertainty, 4);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-2)]
    public void BadOutcome_EntrenchesInOwnFaith_AndRaisesCertainty(int positivityIndex)
    {
        var (world, ritualIdeo, convertee, issues) = OpposedFaiths();
        var tracker = world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(convertee);
        var before = issues.ToDictionary(issue => issue, issue => Stance(tracker, issue));
        var certaintyBefore = tracker.ExtendedCertainty;

        ConversionRitual.Apply(convertee, ritualIdeo, positivityIndex);

        foreach (var issue in issues)
        {
            var after = Stance(tracker, issue);
            Assert.Equal(before[issue].rank, after.rank);
            Assert.True(after.strength > before[issue].strength, $"Expected {issue.defName} conviction to harden.");
        }
        Assert.Equal(certaintyBefore * ConversionRitual.CertaintyFactor(positivityIndex, 0.8f), tracker.ExtendedCertainty, 4);
    }

    [Fact]
    public void NeutralOutcome_ChangesNothing()
    {
        var (world, ritualIdeo, convertee, issues) = OpposedFaiths();
        var tracker = world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(convertee);
        var before = issues.ToDictionary(issue => issue, issue => Stance(tracker, issue));
        var certaintyBefore = tracker.ExtendedCertainty;

        ConversionRitual.Apply(convertee, ritualIdeo, 0);

        foreach (var issue in issues)
        {
            Assert.Equal(before[issue], Stance(tracker, issue));
        }
        Assert.Equal(certaintyBefore, tracker.ExtendedCertainty);
    }

    private static (SimWorld world, Ideo ritualIdeo, Pawn convertee, IReadOnlyList<IssueDef> issues) OpposedFaiths()
    {
        var world = new SimWorld();
        world.Initialize();

        var (issueA, rungsA) = SimIssues.Ladder("RitualA", "Aa", "Ab", "Ac");
        var (issueB, rungsB) = SimIssues.Ladder("RitualB", "Ba", "Bb", "Bc");

        var ritualIdeo = new IdeoBuilder().WithName("Preacher")
            .AddPrecept(rungsA[0], issueA, displayOrderInIssue: 0)
            .AddPrecept(rungsB[0], issueB, displayOrderInIssue: 0).Build();
        var ownIdeo = new IdeoBuilder().WithName("Flock")
            .AddPrecept(rungsA[2], issueA, displayOrderInIssue: 20)
            .AddPrecept(rungsB[2], issueB, displayOrderInIssue: 20).Build();
        world.AddIdeo(ritualIdeo);
        world.AddIdeo(ownIdeo);

        var convertee = new PawnBuilder().WithIdeo(ownIdeo).WithCertainty(0.6f).WithLabel("Convertee").Build(world);
        var tracker = world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(convertee);
        tracker.SetIssueStance(issueA, IssueStanceTracker.HeldRank(ownIdeo, issueA), 5f);
        tracker.SetIssueStance(issueB, IssueStanceTracker.HeldRank(ownIdeo, issueB), 5f);
        return (world, ritualIdeo, convertee, [issueA, issueB]);
    }

    private static (IssueDef issue, float rank, float strength) Stance(IdeoTrackerData tracker, IssueDef issue)
    {
        var stance = tracker.IssueStances().First(candidate => candidate.issue == issue);
        return (stance.issue, stance.rank, stance.strength);
    }
}
