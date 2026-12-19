# Source/Rituals/

Ritual outcome logic: belief reinforcement and the conversion ritual.

- `ConversionRitual.cs` — Harmony-free conversion ritual outcome, called by `HarmonyPatches/RitualOutcomeEffectWorker_Conversion_Reroute`; compiled into the tests. Good outcome: 4× ritual pull toward the ritual faith, certainty × `CertaintyFactor` (knock^(2·idx)), then `CheckConversion`. Bad outcome: 1.5× pull toward the convertee's own rung at full conviction, certainty × knock^idx (a boost)

- `RitualAttachableOutcomeEffectWorker_BeliefReinforcement.cs` — attachable outcome; pulls all participants' Moral stances via `ConvictionMath.ApplyRitualPull`: toward the faith's rung on a good outcome, and toward `AwayFromFaithRank` on a bad one (orthodox stances leave the rung toward a random ladder end, heterodox ones move out on their own side)
