# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.4.1] - 2026-12-19

### Changed
- Conversion rituals now affect certainty. An Effective ritual cuts the convertee's certainty to 64% of its value and a Masterful one to 41% (twice the Convert ability's knock per step, tied to the same setting). An Ineffective ritual raises it by 25% and a Terrible one by 56%.

### Fixed
- A failed conversion ritual no longer weakens the convertee's belief in their own faith. It now entrenches them in it.
- Cybranian - Ideology Biomes: biome precepts no longer give faiths an arbitrary stance on one shared "biomes" axis that skewed opinions and debates. They no longer affect structural opinion.
- Cybranian - Ideology Milestones: milestones are treated like Heroes and no longer affect structural opinion.

## [1.4.0] - 2026-12-09

### Added
- Conversion reach setting: pawns can only drift into, or turn to in a crisis, faiths they have met. Exposure (default) needs allies, someone on the map, or enough positive contact in the past year (visitors, traders, caravan visits, quests, comms calls); Local only needs someone on the map; Global keeps the old behaviour. Debates, rituals and the Convert ability are not limited.
- The opinion card greys out faiths a pawn cannot convert to and says why.

## [1.3.15] - 2026-12-09

### Fixed
- Cybranian - Ideology Heroes no longer logs an "unclassified multi-rung issue" error at startup.

## [1.3.14] - 2026-12-07

### Added
- Map Vehicles – Ocean Expansion support: the ocean connection and cramped quarters precepts now affect opinion like other moral precepts.

## [1.3.13] - 2026-12-04

### Fixed
- Marked Obsidian (Odyssy DLC) as an optional ingredient for book cover.

## [1.3.12] - 2026-12-01

### Changed

- Debate moodlets ("faith challenged", "good debate", "heretical debate") only come from debates where the two pawns hold different stances, not only different conviction.
- The "faith challenged" moodlet now scales with how strictly the faith condemns apostasy, and is half as strong against pawns of another faith.
- The "good debate" and "heretical debate" moodlets now scale with the faith's diversity precept: mild at the first rung past neutral, stronger than before at exalted or intense bigotry.
  They are half as strong between co-believers.
- The opinion part of "good debate" and "heretical debate" is now a separate thought with a cap per partner, so repeated debates no longer make bitter enemies.
- New "heretic" opinion: a faith that condemns apostasy thinks less of a co-believer who disputes a stance with them, up to its opinion of an apostate.

## [1.3.11] - 2026-11-30

### Added

- Support for Ghost in the Machine.

## [1.3.10] - 2026-11-09

### Added

- Support for Nuanced Child Raiders.

## [1.3.9] - 2026-11-07

### Added

- Support for Way Better Romance.

## [1.3.8] - 2026-11-06

### Added

- Support for Medieval Overhaul.
  Ideobook writing recipes are added to its book scribe table.
- Optional notification letters for conversions, with settings to control them.

## [1.3.7] - 2026-11-03

### Added

- A "Show Ideology tab" setting.
  When off, the Social tab gets an Ideology button that opens the same view in a window.

### Changed

- Better handling of precepts and issues from mods that Enhanced Ideology has no hand-written rules for.

## [1.3.6] - 2026-11-02

### Changed

- Writing ideoligious books takes more time and work.

### Fixed

- An occasional bug in book authorship.

## [1.3.5] - 2026-11-01

### Added

- Support for Mount Ownership.

## [1.3.4] - 2026-11-01

### Added

- Translations for the trait to meme and precept links.

## [1.3.3] - 2026-11-01

### Added

- Support for netrun, Birds of a Feather, Venerated Xenotype Flexibility, several Warhammer 40k mods, and Rim of Ice and Fire.

### Fixed

- The certainty loss factor was applied backwards in several places.
- Certainty loss factors of zero or below are handled.
  Innate certainty loss is now separate from the certainty loss that comes from the ideoligion.

## [1.3.2] - 2026-10-22

### Changed

- Tied debates are less likely to end in a fight.

## [1.3.1] - 2026-10-21

### Added

- Patches for various mods.
- A dev-mode action that logs all precepts.
- RimWorld 1.7 is listed as supported.

## [1.3.0] - 2026-10-20

### Added

- Much deeper trait integration.
- An option for the certainty a pawn needs to write books.
- Support for more mods that add precepts.
- The Ideology tab shows how issue stances and their strength changed over the past day.

### Changed

- Prisoners can always read.

## [1.2.1] - 2026-10-11

### Added

- Ideoligious books can be written at the typewriter's table.
  The illuminated book can be made at both Vanilla Books Expanded tables.

## [1.2.0] - 2026-10-10

### Added

- More trait to meme and precept links.
  They bias pawns' opinions when a faith is created, and how well a faith fits them structurally.
  This is the first step toward RimPsyche integration.

### Changed

- Performance improvements, mostly caching and memoizing.
  The crisis of faith pathfinding is much cheaper.

## [1.1.3] - 2026-10-05

### Fixed

- Pawn stances now stay on the same belief when an issue's stances are reordered, or when a mod adds or removes one.
  Precept settings are stored in saves to make this possible.
  Before, a reorder could flip a pawn to the opposite view (for example, a faith that holds blinding horrible ended up with followers who found blindness sublime).
  Saves from before this fix cannot be repaired automatically; use the new dev-mode action "Reset stances to orthodox" to move pawns back onto their faith's views without changing how strongly they hold them.

## [1.1.2] - 2026-10-04

### Changed

- About 30 issues that make a real value claim now shape a pawn's opinion of other faiths and can be debated meaningfully.
  This includes armour, barracks, pain, research, blindness, proselytizing, contemplation, and single-rung stances such as "madness exalted" or "recruiting forbidden".
  Pure stat bonuses (crop yields, crafting speed, and so on) still do not.
- Debates no longer argue over pure stat bonuses (crop yields, crafting speed, and so on), which changed nothing.
- The three armour specialties (blunt, sharp, heat) count as the same belief.
- "Pain required" now implies welcoming rough living, as "pain idealized" already did.
  Hunting sanguophages or raiding their camps now implies reviling bloodfeeders.

## [1.1.1] - 2026-10-04

## [1.1.0] - 2026-10-03

## [1.0.1] - 2026-08-31

## [1.0.0] - 2026-08-31

Initial release of Enhanced Ideology.

## Enhanced Beliefs history

The entries below are from Enhanced Beliefs (Updated), the mod that Enhanced Ideology forked from.
They do not describe Enhanced Ideology.

## [0.4.3] - 2025-09-11

### Fixed

-   Don't run debug text producing code when dev mode is enabled when it's not needed.

## [0.4.2] - 2025-09-10

### Fixed

-   Opinions about other pawns wasn't correctly being taken into account when calculating ideoligion opinions.

## [0.4.1] - 2025-08-16

### Fixed

-   Improved error handling for pawn data scribing.

## [0.4.0] - 2025-08-11

### Added

-   When a religious book is destroyed, the mood debuff that is applied to followers of the affected ideology now has an icon showing which ideology’s book was lost. (NOTE: This is a temporary feature while we add proper book burning precepts in an upcoming version.)

### Changed

-   The "Iconoclast" mental break has been completely reworked. Pawns experiencing this state will now actively seek out religious books and attempt to burn them, rather than simply destroying ones reachable outside containers directly. Book burning is now a visible, multi-step process: pawns will place the book on the ground and attempt to ignite it, making the act more immersive and dramatic.

## [0.3.1] - 2025-08-09

### Fixed

-   Error in translation string invocation.
-   Removed accidentally left in debug logging.

## [0.3.0] - 2025-08-09

### Added

-   Added job fail reasons to the 'complete religious book' work giver so you get an explanation why a given pawn can't do the work to complete the book.

### Changed

-   Moved ideoligion opinion information into its own pawn tab.
-   The finishing a book job is now much improved; there's an effecter active while the book is being written, providing sound and visual effects and the book is now placed onto the lectern to be worked on.
-   Replaced hard-coded English text with translatable text.

### Fixed

-   Add a null checks for when calculating a pawn's mood.
-   When Royalty was active, base-game patches were not applied due to accidental filename clobbering.
-   Bug with being able to access the correct defs.

## [0.2.0] - 2025-08-08

### Fixed

-   Conversion ability now actually causes reduction in certainty on targeted pawn.

## [0.1.1] - 2025-08-04

### Changed

-   Changed back to original packageId for better future compatibility with original.

## [0.1.0] - 2025-08-04

### Added

-   Update mod to work on RimWorld 1.6.

### Changed

-   Project layout changed to match how ilyvion works.

[0.4.3]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.4.2..v0.4.3
[0.4.2]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.4.1..v0.4.2
[0.4.1]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.4.0..v0.4.1
[0.4.0]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.3.1..v0.4.0
[0.3.1]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.3.0..v0.3.1
[0.3.0]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.2.0..v0.3.0
[0.2.0]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.1.1..v0.2.0
[0.1.1]: https://github.com/ilyvion/EnhancedBeliefs-Updated/compare/v0.1.0..v0.1.1
[0.1.0]: https://github.com/ilyvion/EnhancedBeliefs-Updated/releases/tag/v0.1.0
