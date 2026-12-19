# Source/HarmonyPatches/

Harmony patches on vanilla entry points. Each file patches one or a small cluster of related methods.

**Lifecycle / tick:**
- `IdeoTracker_TickInterval.cs` — tick hook, long tick only: `RefreshSlowInputs` (every fourth long tick, `SlowInputsInterval`, because each one calls vanilla `OpinionOf` per local pawn), mood pulls (`ApplyMoodletConvictionShifts`), conviction decay, setpoint recache, certainty drift, `TryBackgroundConversion`; the interval check takes vanilla's `delta` (1.6 ticks pawns every 1–15 ticks); also compiled into the tests (`TickScheduleTests`)
- `PawnComponentsUtility_Initialize.cs` — attaches `IdeoTrackerData` on pawn spawn
- `Pawn_Discard.cs` — on a real discard, drops the pawn from the ideo lists and the tracker table (`Notify_PawnDiscarded`); without it they leak and every scan grows
- `Pawn_ExposeData.cs` — syncs tracker on save/load; holds data for pawns loaded before the game component exists (other mods' components) until PostLoadInit
- `PawnGenerator_Generate.cs` — seeds initial stances on pawn generation
- `BackCompatibility_TypeMigration.cs` — handles save-file type renames from namespace migrations

**Certainty / ideo change interception:**
- `IdeoTracker_CertaintyChange.cs` — replaces vanilla certainty delta with `CertaintyChangeRecache`
- `IdeoTracker_SetIdeo.cs` — syncs `GameComponent` membership maps on ideo swap
- `IdeoTracker_TryJoinIdeoFromExposures.cs` — reroutes child ideo assignment to opinion-weighted `CheckConversion`
- `IdeoChangeBreak_Start.cs` — suppresses vanilla ideo-change mental break when EB handles it
- `FluidIdeoTracker_Reformed.cs` — snapshots held ranks on `Notify_PreReform`; on `Notify_Reformed` carries orthodox believers to the moved rungs (`Precepts/IdeoReform`) and recaches base opinions
- `TraitSet_TraitAdded.cs` / `TraitSet_TraitRemoved.cs` — invalidate `OpinionCache` on trait change

**Conversion / ritual reroutes:**
- `RitualOutcomeEffectWorker_Conversion_Reroute.cs` — transpiler replacing vanilla's certainty offset with `Rituals/ConversionRitual.Apply`
- `RitualOutcomeEffectWorker_Speech_Reroute.cs` — same for speech ritual
- `CompAbilityEffect_Convert_Reroute.cs` — replaces ability conversion with EB path; also patches tooltip
- `CompAbilityEffect_Reassure_Reroute.cs` — replaces ability reassure with `AbilityReassure.Resolve`; also patches validity check and tooltip

**Conversion reach contacts:**
- `IdeoContact_Events.cs` — credits faction ideos to `IdeoContactLog`: comms calls to a faction or trade ship (`Radio`), accepted quests (`Quest`, each non-hostile involved faction), caravan trade/visit arrivals (`CaravanVisit`)

**UI injection:**
- `SocialCardUtility_DrawCertainty.cs` — injects extended certainty bar and setpoint marker into the social card; refreshes the shown pawn through `RecacheSetpointIfStale`; tooltip from `UI/CertaintyBar.Tooltip`
- `SocialCardUtility_OpinionButton.cs` — when `Settings.ShowOpinionTab` is off, adds an "Ideology..." button left of vanilla "Choose role..." that toggles `UI/Window_OpinionCard`; a prefix/postfix on `DrawPawnRole` narrows the role row so vanilla's role tooltip ends before the button, and redraws the divider line at full width (only when `drawLine` is true, which only the social card passes)
- `NeedsCardUtility_DrawThoughtGroup.cs` — injects certainty bar into the needs card thought group
- `ITab_Book_Size.cs` — adjusts book inspect tab size for EB's extended content
- `JobDriver_Reading_Report.cs` — postfix on base `JobDriver.GetReport` (reading does not override it): while a pawn reads a religious book, appends "learning {IDEO}: X/hr" from `ReadingOutcomeDoer_CertaintyChange.PeakArcPerTick` × reading speed × room bonus
- `BookUIUtility_DrawBenefits_Reroute.cs` — adjusts book benefit display for EB's custom reading outcome
- `TryInteractWith_DebateLog.cs` — adds debate play-log entry after interaction resolves (`PlayLogEntry_DebateInteraction.FromLastDebate`)
- `Caravan_TickInterval_Debates.cs` — caravan pawns get vanilla's random-interaction cadence and weights; only debates resolve, then it logs and sends the letter itself (`TryInteractWith` needs spawned pawns). Rules live in `Interactions/CaravanDebates.cs`
- `InteractionDef_Symbol.cs` — patches grammar symbol resolution for debate log entries

**ArrestedDebater needs blocking:**
- `ArrestedDebater_BlockNeeds.cs` — zeroes `GetPriority` for `JobGiver_GetRest` and `JobGiver_GetFood` when pawn is in `EB_ArrestedDebater`; ensures the pawn neither sleeps nor eats during the defiant rant

**Mod compat:**
- `VIESAS_SchismStances.cs` — Splits and Schisms: on `Window_ConfigureIdeo.Close`, carries split-off colonists' orthodox stances to the new ideo (`Precepts/IdeoReform`); skipped when the mod is absent

**Misc:**
- `Ideo_Constructor.cs` — postfix to initialize EB ideo state on construction
- `ExpectationsUtility_Override.cs` — overrides expectation thresholds based on certainty
- `Bill_PawnAllowedToStartAnew.cs` — certainty gate on the "start anew" bill
- `MemoryThoughts_TryGainMemory.cs` — postfix gives cognitive dissonance / faith reaffirmed for moods from another faith's precepts; prefix assigns the relic precept as `sourcePrecept` on vanilla relic thoughts

**Relics** (logic in `Relics/RelicConviction`):
- `ThingStyleHelper_SetEverSeenByPlayer.cs` — first player sighting of a relic triggers `ApplyFindBoost`
- `Precept_Relic_NotifyThingLost.cs` — transpiler restricting relic lost/destroyed thoughts and letter to followers of the relic's ideo
- `PsychicRitualToil_Brainwipe_Start.cs` — hooks brainwipe start to reset stances
- `WorkGiver_DoBill_LeatherRestriction.cs` — enforces vegetarian/carnivore leather crafting restrictions
- `GenRecipe_MakeRecipeProducts_QualityBoost.cs` — quality bonus for crafting religious books
- `IdeoBook_ClassicModeBlock.cs` — in classic mode, removes religious books from trader stock, random book sets, reward thing sets, and hides the religious book recipes on every table (VBE, Medieval Overhaul) and the writing desk from the architect menu
