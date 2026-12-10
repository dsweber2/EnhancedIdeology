# Source/GameComponent/

Game-level tracker registry. Maps every live pawn to its `IdeoTrackerData` and maintains the reverse ideo → pawn-set index. Nearly every HarmonyPatch does `comp.PawnTracker.EnsurePawnHasIdeoTracker(pawn)` to reach the per-pawn tracker.

- `GameComponent_EnhancedIdeology.cs` — main component; `PawnTracker` and `IdeoTracker` hold the two maps; `SetIdeo` updates membership maps; `Notify_PawnDiscarded` removes a discarded pawn from both (the ideo lists hold strong references); `ApplyMoodletConvictionShifts(tracker)` applies one pawn's mood pulls and is called from that pawn's long tick (`IdeoTracker_TickInterval`), so it has the same scope as the certainty tick and is spread across ticks by hash offset; owns `RelationalIntensityCurve`/`PracticeIntensityCurve`; `ExposeData` saves a `LadderMigration` snapshot of every ladder, read back through `SavedLadderFor` when pawn stances load
- `GameComponent_EnhancedIdeology_PawnTracker.cs` — partial: per-pawn tracker dictionary, `EnsurePawnHasIdeoTracker`, expose/load
- `GameComponent_EnhancedIdeology_Contacts.cs` — partial (not compiled into the tests): the contact scan (`ScanContacts`) on `FinalizeInit`, every long tick, and when `UI/OpinionCard` opens or changes pawn rebuilds `Presence` (colony, allied, per-map and per-caravan ideos) and credits non-hostile lords to `Contacts`; `CreditFaction` serves the event hooks in `HarmonyPatches/IdeoContact_Events`
- `IdeoContactLog.cs` — rolling one-year contact credits per ideo (`Add`, `Score`, `Prune`), lord visits (`SeeGroup`: 1 on first sight, +1 per full day), the credit constants and `ReachThreshold`; saved through the component's `ExposeData`
- `IdeoPresence.cs` — unsaved snapshot of colony-held, allied and local ideos; local sets are keyed by `Map` or `Caravan`
- `GameComponent_EnhancedIdeology_IdeoPawnTracker.cs` — partial: reverse index of ideo → pawn set, `GetIdeoPawns`
