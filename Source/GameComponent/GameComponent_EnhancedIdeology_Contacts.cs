namespace EnhancedIdeology;

// Partial: the contact scan that feeds Presence and Contacts. It runs on load, on every long tick, and when the
// opinion card opens or changes pawn, so the card never shows a stale reach.
internal sealed partial class GameComponent_EnhancedIdeology
{
    private readonly HashSet<int> liveLords = [];
    private readonly HashSet<Ideo> groupIdeos = [];

    public override void FinalizeInit() => ScanContacts();

    public override void GameComponentTick()
    {
        if (Find.TickManager.TicksGame % GenTicks.TickLongInterval == 0)
            ScanContacts();
    }

    // Credits every ideo of a non-hostile faction. Used by the event hooks (comms, trade ships, quests, caravans).
    internal void CreditFaction(Faction? faction, float value)
    {
        if (faction == null || faction.IsPlayer || faction.HostileTo(Faction.OfPlayer) || faction.ideos == null)
            return;
        var tick = Find.TickManager.TicksGame;
        foreach (var ideo in faction.ideos.AllIdeos)
            Contacts.Add(ideo, value, tick);
    }

    internal void ScanContacts()
    {
        if (!ModsConfig.IdeologyActive || Find.IdeoManager.classicMode)
            return;

        var tick = Find.TickManager.TicksGame;
        Presence.Clear();
        liveLords.Clear();

        foreach (var pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_OfPlayerFaction)
            AddIdeo(Presence.Colony, pawn);
        foreach (var pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_PrisonersOfColony)
            AddIdeo(Presence.Colony, pawn);

        foreach (var faction in Find.FactionManager.AllFactionsListForReading)
        {
            if (!faction.IsPlayer && faction.ideos != null && faction.PlayerRelationKind == FactionRelationKind.Ally)
                Presence.Allied.UnionWith(faction.ideos.AllIdeos);
        }

        foreach (var map in Find.Maps)
            ScanMap(map, tick);

        foreach (var caravan in Find.WorldObjects.Caravans)
        {
            if (!caravan.IsPlayerControlled)
                continue;
            var local = new HashSet<Ideo>();
            foreach (var pawn in caravan.PawnsListForReading)
                AddIdeo(local, pawn);
            if (Find.WorldObjects.SettlementAt(caravan.Tile) is { Faction: { } faction }
                && !faction.IsPlayer && !faction.HostileTo(Faction.OfPlayer) && faction.ideos != null)
            {
                local.UnionWith(faction.ideos.AllIdeos);
            }
            Presence.Local[caravan] = local;
        }

        Contacts.Prune(tick, liveLords);
    }

    private void ScanMap(Map map, int tick)
    {
        var local = new HashSet<Ideo>();
        foreach (var pawn in map.mapPawns.AllPawnsSpawned)
        {
            if (pawn.Faction == Faction.OfPlayer || pawn.IsPrisonerOfColony || !pawn.HostileTo(Faction.OfPlayer))
                AddIdeo(local, pawn);
        }
        Presence.Local[map] = local;

        foreach (var lord in map.lordManager.lords)
        {
            if (lord.faction is not { } faction || faction.IsPlayer || faction.HostileTo(Faction.OfPlayer))
                continue;

            groupIdeos.Clear();
            foreach (var pawn in lord.ownedPawns)
                AddIdeo(groupIdeos, pawn);
            if (groupIdeos.Count == 0)
                continue;

            _ = liveLords.Add(lord.loadID);
            Contacts.SeeGroup(lord.loadID, groupIdeos, tick);
        }
    }

    private static void AddIdeo(HashSet<Ideo> ideos, Pawn pawn)
    {
        if (pawn.Ideo is { } ideo)
            _ = ideos.Add(ideo);
    }
}
