namespace EnhancedIdeology.HarmonyPatches;

// Contact events that are not a group on a map: each credits every ideo of the faction involved.
// Groups on a map are credited by the contact scan in GameComponent_EnhancedIdeology_Contacts.
internal static class IdeoContactEvents
{
    internal static void Credit(Faction? faction, float value) =>
        Current.Game.GetComponent<GameComponent_EnhancedIdeology>().CreditFaction(faction, value);
}

[HarmonyPatch(typeof(Faction), nameof(Faction.TryOpenComms))]
internal static class Faction_TryOpenComms_Contact
{
    private static void Postfix(Faction __instance) =>
        IdeoContactEvents.Credit(__instance, IdeoContactLog.Radio);
}

[HarmonyPatch(typeof(TradeShip), nameof(TradeShip.TryOpenComms))]
internal static class TradeShip_TryOpenComms_Contact
{
    private static void Postfix(TradeShip __instance) =>
        IdeoContactEvents.Credit(__instance.Faction, IdeoContactLog.Radio);
}

[HarmonyPatch(typeof(Quest), nameof(Quest.Accept))]
internal static class Quest_Accept_Contact
{
    // Accept is a no-op unless the quest is still on offer, so only that first call counts.
    private static void Prefix(Quest __instance, out bool __state) =>
        __state = __instance.State == QuestState.NotYetAccepted;

    private static void Postfix(Quest __instance, bool __state)
    {
        if (!__state)
            return;
        foreach (var faction in __instance.InvolvedFactions)
            IdeoContactEvents.Credit(faction, IdeoContactLog.Quest);
    }
}

[HarmonyPatch(typeof(CaravanArrivalAction_Trade), nameof(CaravanArrivalAction_Trade.Arrived))]
internal static class CaravanArrivalAction_Trade_Contact
{
    private static void Postfix(Settlement ___settlement) =>
        IdeoContactEvents.Credit(___settlement.Faction, IdeoContactLog.CaravanVisit);
}

[HarmonyPatch(typeof(CaravanArrivalAction_VisitSettlement), nameof(CaravanArrivalAction_VisitSettlement.Arrived))]
internal static class CaravanArrivalAction_VisitSettlement_Contact
{
    private static void Postfix(Settlement ___settlement) =>
        IdeoContactEvents.Credit(___settlement.Faction, IdeoContactLog.CaravanVisit);
}
