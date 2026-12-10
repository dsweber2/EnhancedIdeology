namespace EnhancedIdeology.Tests;

// Covers conversion reach: the rolling contact log, the per-mode reach rules, and that only the undirected
// conversion paths respect reach.
public class ConversionReachTests : SeededTest
{
    private const int Day = GenDate.TicksPerDay;

    private static (SimWorld world, IdeoTrackerData tracker, SimPawn pawn, Ideo alt) TwoIdeoWorld(
        float certainty = 0.3f, int alternativeOpinion = 90)
    {
        var world = new SimWorld();
        world.Initialize();
        var own = new IdeoBuilder().WithName("Own").Build();
        var alt = new IdeoBuilder().WithName("Alt").Build();
        world.AddIdeo(own);
        world.AddIdeo(alt);
        var pawn = new PawnBuilder().WithIdeo(own).WithCertainty(certainty).WithLabel("P").Build(world);
        var tracker = world.Comp.PawnTracker.EnsurePawnHasIdeoTracker(pawn);
        tracker.SetIdeoBaseOpinion(alt, alternativeOpinion);
        return (world, tracker, pawn, alt);
    }

    private static bool ConvertsWithin(IdeoTrackerData tracker, SimPawn pawn, Ideo alt, int attempts)
    {
        for (var ii = 0; ii < attempts && pawn.Ideo != alt; ii++)
            tracker.TryBackgroundConversion(1000f);
        return pawn.Ideo == alt;
    }

    [Fact]
    public void ContactLog_CreditsExpireAfterOneYear()
    {
        var (_, _, _, alt) = TwoIdeoWorld();
        var log = new IdeoContactLog();
        log.Add(alt, 1f, tick: 0);
        log.Add(alt, 1f, tick: 10 * Day);

        log.Prune(IdeoContactLog.WindowTicks + (5 * Day), []);

        Assert.Equal(1f, log.Score(alt), precision: 5);
    }

    [Fact]
    public void Group_CreditsOnFirstSightThenPerFullDay_WithoutCap()
    {
        var (_, _, _, alt) = TwoIdeoWorld();
        var log = new IdeoContactLog();
        Ideo[] ideos = [alt];

        log.SeeGroup(7, ideos, tick: 0);
        log.SeeGroup(7, ideos, tick: Day / 2);
        Assert.Equal(1f, log.Score(alt), precision: 5);

        log.SeeGroup(7, ideos, tick: (2 * Day) + 100);
        Assert.Equal(3f, log.Score(alt), precision: 5);

        log.SeeGroup(7, ideos, tick: 10 * Day);
        Assert.Equal(11f, log.Score(alt), precision: 5);
    }

    [Fact]
    public void Group_ThatLeftIsCreditedAgainOnReturn()
    {
        var (_, _, _, alt) = TwoIdeoWorld();
        var log = new IdeoContactLog();
        Ideo[] ideos = [alt];

        log.SeeGroup(7, ideos, tick: 0);
        log.Prune(Day / 4, []);
        log.SeeGroup(7, ideos, tick: Day / 2);

        Assert.Equal(2f, log.Score(alt), precision: 5);
    }

    [Fact]
    public void Exposure_NeedsMoreThanThreshold()
    {
        var (world, _, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Exposure;

        world.Comp.Contacts.Add(alt, IdeoContactLog.ReachThreshold, tick: 0);
        Assert.Equal(Reach.NoContact, ConversionReach.Of(pawn, alt));

        world.Comp.Contacts.Add(alt, IdeoContactLog.Radio, tick: 0);
        Assert.Equal(Reach.Reachable, ConversionReach.Of(pawn, alt));
    }

    [Fact]
    public void Exposure_AlliedColonyAndLocalIdeosAreReachableWithoutContact()
    {
        var (world, _, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Exposure;
        var presence = world.Comp.Presence;

        _ = presence.Allied.Add(alt);
        Assert.True(ConversionReach.IsReachable(pawn, alt));

        presence.Clear();
        _ = presence.Colony.Add(alt);
        Assert.True(ConversionReach.IsReachable(pawn, alt));

        presence.Clear();
        presence.Local[pawn.MapHeld!] = [alt];
        Assert.True(ConversionReach.IsReachable(pawn, alt));
    }

    [Fact]
    public void Local_IgnoresContactAndAlliance()
    {
        var (world, _, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Local;
        world.Comp.Contacts.Add(alt, IdeoContactLog.ReachThreshold * 2f, tick: 0);
        _ = world.Comp.Presence.Allied.Add(alt);

        Assert.Equal(Reach.NotLocal, ConversionReach.Of(pawn, alt));

        world.Comp.Presence.Local[pawn.MapHeld!] = [alt];
        Assert.Equal(Reach.Reachable, ConversionReach.Of(pawn, alt));
    }

    [Fact]
    public void Local_CaravanUsesItsOwnSetNotTheMap()
    {
        var (world, _, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Local;
        world.Comp.Presence.Local[pawn.MapHeld!] = [alt];
        var caravan = new Caravan();
        caravan.AddPawn(pawn, addCarriedPawnToWorldPawnsIfAny: false);

        Assert.Equal(Reach.NotLocal, ConversionReach.Of(pawn, alt));

        world.Comp.Presence.Local[caravan] = [alt];
        Assert.Equal(Reach.Reachable, ConversionReach.Of(pawn, alt));
    }

    [Fact]
    public void OwnIdeoIsAlwaysReachable()
    {
        var (_, _, pawn, _) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Local;

        Assert.True(ConversionReach.IsReachable(pawn, pawn.Ideo!));
    }

    [Fact]
    public void BackgroundDrift_SkipsUnreachableIdeo()
    {
        var (_, tracker, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Exposure;

        Assert.False(ConvertsWithin(tracker, pawn, alt, attempts: 50));
    }

    [Fact]
    public void BackgroundDrift_ConvertsOnceContactIsEnough()
    {
        var (world, tracker, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Exposure;
        world.Comp.Contacts.Add(alt, IdeoContactLog.ReachThreshold + 1f, tick: 0);

        Assert.True(ConvertsWithin(tracker, pawn, alt, attempts: 50));
    }

    [Fact]
    public void UndirectedCheckConversion_SkipsUnreachableIdeo()
    {
        var (_, tracker, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Local;

        for (var ii = 0; ii < 50; ii++)
            _ = tracker.CheckConversion(noBreakdown: true);

        Assert.NotEqual(alt, pawn.Ideo);
    }

    [Fact]
    public void DirectedCheckConversion_IgnoresReach()
    {
        var (_, tracker, pawn, alt) = TwoIdeoWorld();
        EnhancedIdeologyMod.Settings.ConversionReachMode = ConversionReachMode.Local;

        for (var ii = 0; ii < 50 && pawn.Ideo != alt; ii++)
            _ = tracker.CheckConversion(alt, noBreakdown: true);

        Assert.Equal(alt, pawn.Ideo);
    }
}
