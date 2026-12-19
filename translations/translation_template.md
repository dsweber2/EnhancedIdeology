<!-- EnhancedIdeology Translation Template: English → TODO -->
<!-- Author: dsweber2 -->
<!-- Pipes in text: use \| -->

## Keyed/Books.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.BookReadingBenefit` | {IDEO} - {1} conviction shift/qd |  |
| `EnhancedIdeology.BookReadingReport` | {REPORT} (learning {IDEO}: {RATE}/hr) |  |
| `EnhancedIdeology.BookBeliefsHeader` | Beliefs advocated |  |
| `EnhancedIdeology.BookWrittenBy` | Written by {AUTHOR} |  |
| `EnhancedIdeology.ShiftRatePerQuadrum` | {0}/qd |  |
| `EnhancedIdeology.LetterReligiousBookDestroyedLabel` | Religious book destroyed |  |
| `EnhancedIdeology.LetterReligiousBookDestroyedText` | {BOOK}, an important religious book for {IDEO}, has been destroyed. Followers of {IDEO} won't be happy about it. |  |
| `EnhancedIdeology.DestroyBookByBurningItUpsetIdeo` | Destroy {BOOK} by burning it. This will upset {IDEO_memberNamePlural} of {IDEO}. |  |
| `EnhancedIdeology.DestroyBookByBurningIt` | Destroy {BOOK} by burning it. |  |
| `EnhancedIdeology.NoColonistCanDestroy` | No colonist can destroy {BOOK}. |  |
| `EnhancedIdeology.ConfirmDestroyBookByBurningItUpsetIdeo` | Are you sure you want to make {PAWN} burn {BOOK}? Doing so will greatly upset all {IDEO_memberNamePlural} of {IDEO}. |  |
| `EnhancedIdeology.ConfirmDestroyBookByBurningIt` | Are you sure you want to make {PAWN} burn {BOOK}? |  |
| `EnhancedIdeology.BookBurningSuccess` | {PAWN} has destroyed {BOOK}. This has greatly upset {IDEO_memberNamePlural} of {IDEO}. |  |

## Keyed/Contemplation.xml

| key | source | translation |
|-----|--------|-------------|
| `EB_NoPewToPrayIn` | {PAWN_nameDef} couldn't find a ritual seat to contemplate in for {IDEO_name}. |  |
| `EB_ContemplationRoomDisrespected` | {PAWN_nameDef}'s {IDEO_name} contemplation room is disrespected. |  |
| `EB_ContemplationActivityReport` | contemplating (gain: {0}/hr) |  |
| `EB_ContemplationSiteStatLabel` | Contemplation gain |  |
| `EB_ContemplationSiteStatReport` | Conviction reinforcement rate per hour during contemplation. Shown for the selected pawn, or as a base multiplier when no pawn is selected. Scales with room impressiveness and the pawn's current conviction strength. Additional +10% per fellow believer in the room. |  |
| `EB_ContemplationSiteInspect` | Contemplation gain: {0} |  |

## Keyed/Convert.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Convert.CertaintyKnock` | Temporary certainty reduction: {0} |  |
| `EnhancedIdeology.Convert.SuccessChance` | Chance to win the debate: {0} |  |
| `EnhancedIdeology.Convert.ConversionChance` | Chance to convert if you win: {0} |  |
| `EnhancedIdeology.Convert.TargetBeliefs` | Target beliefs (a random 1-{0} of): |  |
| `EnhancedIdeology.Convert.NoOpposition` | They oppose nothing your faith preaches - there is nothing to convert. |  |
| `EnhancedIdeology.Convert.Factors` | Factors (you vs. them): |  |
| `EnhancedIdeology.Convert.Factor.ConversionPower` | Conversion power: {0} vs {1} |  |
| `EnhancedIdeology.Convert.Factor.Intellectual` | Intellectual debate: {0} vs {1} |  |
| `EnhancedIdeology.Convert.Factor.Social` | Social impact: {0} vs {1} |  |

## Keyed/IdeoChange.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.LetterLabelIdeoChange` | Ideoligion change |  |
| `EnhancedIdeology.IdeoChange.Drift` | {PAWN_labelShort}'s doubts about {OLDIDEO_name} have grown too strong. {PAWN_pronoun} now follows {NEWIDEO_name}. |  |
| `EnhancedIdeology.IdeoChange.Crisis` | {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. |  |
| `EnhancedIdeology.IdeoChange.Ritual` | The conversion ritual worked: {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. |  |
| `EnhancedIdeology.IdeoChange.BookDestroyed` | Shaken by the destruction of {BOOK_label}, {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. |  |

## Keyed/Interaction_IdeologicalDebate.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.IdeologicalDebateOutcomeSocialFight` | {PAWN1_labelShort} tried to debate ideological views with {PAWN2_labelShort}. This led to a social fight! |  |
| `EnhancedIdeology.LetterLabelIdeologicalDebateConversion` | Ideological conversion |  |
| `EnhancedIdeology.LetterIdeologicalDebateConversionText` | After debating {ISSUE_label}, {CONVINCER_labelShort} convinced {CONVINCED_labelShort} to abandon {OLDIDEO_name} and embrace {NEWIDEO_name}. |  |
| `EnhancedIdeology.DebateLog.AboutMeme` | [INITIATOR_nameDef] debated [RECIPIENT_nameDef] about the meme [TOPIC_label]. |  |
| `EnhancedIdeology.DebateLog.AboutPrecept` | [INITIATOR_nameDef] debated [TOPIC_label] with [RECIPIENT_nameDef]. |  |
| `EnhancedIdeology.DebateLog.Generic` | [INITIATOR_nameDef] debated with [RECIPIENT_nameDef]. |  |
| `EnhancedIdeology.DebateSent.InitiatorMoved` | [INITIATOR_nameDef] moved [RECIPIENT_nameDef] towards stance "[WINNING_STANCE_label]". |  |
| `EnhancedIdeology.DebateSent.RecipientMoved` | [RECIPIENT_nameDef] moved [INITIATOR_nameDef] towards stance "[WINNING_STANCE_label]". |  |
| `EnhancedIdeology.DebateSent.WinnerPersuasive` | [WINNER_nameDef] proved more persuasive. |  |
| `EnhancedIdeology.DebateSent.Draw` | Neither changed their view. |  |
| `EnhancedIdeology.JobReport_Debating` | Debating {0} |  |
| `EnhancedIdeology.DraftDisabled_HeldInDebate` | Held in debate by {0} |  |
| `EnhancedIdeology.CrisisLog.Wander` | [INITIATOR_nameDef] experienced a crisis of faith. |  |
| `EnhancedIdeology.CrisisLog.MoodBreak` | [INITIATOR_nameDef]'s crisis of faith compounded [INITIATOR_possessive] misery. |  |

## Keyed/Reassure.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Reassure.CertaintyGain` | Certainty gain on win: +{0} |  |
| `EnhancedIdeology.Reassure.SuccessChance` | Chance to win the debate: {0} |  |
| `EnhancedIdeology.Reassure.SelfTarget` | Self-reassurance: guaranteed success |  |
| `EnhancedIdeology.Reassure.TargetBeliefs` | Beliefs to reinforce (a random 1-{0} of): |  |
| `EnhancedIdeology.Reassure.NoHeterodoxy` | Their beliefs are already orthodox - there is nothing to reinforce. |  |
| `EnhancedIdeology.Reassure.FailMessage` | {0} failed to reassure {1}. |  |

## Keyed/Settings.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TranslationCredit` | Translation: dsweber2 |  |
| `EnhancedIdeology.Section.Ideoligion` | Ideology |  |
| `EnhancedIdeology.Section.Precept` | Precept |  |
| `EnhancedIdeology.Section.Compat` | Compatibility |  |
| `EnhancedIdeology.Section.Interface` | Interface |  |
| `EnhancedIdeology.Section.Debug` | Debug |  |
| `EnhancedIdeology.SubSection.Belief` | Personal Certainty dynamics |  |
| `EnhancedIdeology.SubSection.Conversion` | Conversion effects |  |
| `EnhancedIdeology.CertaintyDriftRate` | Certainty drift rate: {0}/day |  |
| `EnhancedIdeology.CertaintyDriftRate.Tip` | How fast a pawn's certainty moves toward its target each day. Higher = faith reacts faster to circumstances. Makes for more dynamic beliefs. |  |
| `EnhancedIdeology.RelationalMaxRange` | Relational influence: ±{0} |  |
| `EnhancedIdeology.RelationalMaxRange.Tip` | The most that a pawn's opinion of their co-religionists can raise or lower their target certainty. |  |
| `EnhancedIdeology.PracticeMaxRange` | Practice influence: ±{0} |  |
| `EnhancedIdeology.PracticeMaxRange.Tip` | The most that precept moods (from rituals, veneration, taboos, etc) can raise or lower target certainty. |  |
| `EnhancedIdeology.CrisisThreshold` | Crisis of faith threshold: {0} |  |
| `EnhancedIdeology.CrisisThreshold.Tip` | When a pawn's certainty falls below this, they may have a crisis-of-faith breakdown. Higher = more crises. |  |
| `EnhancedIdeology.BookWriteMinCertainty` | Religious book writing threshold: {0} |  |
| `EnhancedIdeology.BookWriteMinCertainty.Tip` | The minimum certainty a pawn needs to write a religious book. |  |
| `EnhancedIdeology.ConversionPace` | Conversion pace: {0} |  |
| `EnhancedIdeology.ConversionPace.Tip` | How quickly pawns abandon a poorly-fitting faith on their own, relative to default. Higher = spontaneous conversions are more likely. |  |
| `EnhancedIdeology.ConversionCertaintyKnock` | Conversion attempt Certainty loss: {0} |  |
| `EnhancedIdeology.ConversionCertaintyKnock.Tip` | During a conversion attempt, if it's successful but doesn't immediately flip the pawn, multiply by this. 0.8x = an 80%-certain pawn drops to 64%. Lower = conversion attempts more impactful. Conversion rituals apply this twice per outcome step on success, and its inverse once per step on failure. |  |
| `EnhancedIdeology.ConversionReach` | Conversion reach |  |
| `EnhancedIdeology.ConversionReach.Tip` | Which ideoligions a pawn can drift into on their own, or turn to in a crisis of faith. |  |
| `EnhancedIdeology.ConversionReach.Global` | Global |  |
| `EnhancedIdeology.ConversionReach.Global.Tip` | Every ideoligion in the world is a possible target. |  |
| `EnhancedIdeology.ConversionReach.Exposure` | Exposure |  |
| `EnhancedIdeology.ConversionReach.Exposure.Tip` | An ideoligion is a possible target if the colony has had enough contact in the past year: visitors, traders and guests, caravan visits, quests, and comms calls all contribute. Allied factions and map non-hostile pawns always count. |  |
| `EnhancedIdeology.ConversionReach.Local` | Local only |  |
| `EnhancedIdeology.ConversionReach.Local.Tip` | An ideoligion is a possible target only if held by a non-hostile pawn on the same map or caravan. |  |
| `EnhancedIdeology.ConvictionDecayRate` | Conviction decay: {0}/quadrum |  |
| `EnhancedIdeology.ConvictionDecayRate.Tip` | How much conviction strength precepts lose per quadrum. Precepts linked to a trait drift toward the trait's stance instead. Note that 100% conviction is at a precept average of 20, max is 50. Higher = stronger need for reinforcing beliefs. |  |
| `EnhancedIdeology.PreceptOppositionScale` | Opposite-stance opposition: {0} |  |
| `EnhancedIdeology.PreceptOppositionScale.Tip` | How strongly a pawn opposes the stance at the opposite extreme of an issue, as a fraction of their conviction. At 100%, a pawn with Cannibalism: Disapproved 12 has opinion -12 of Cannibalism: Required (ravenous). 0% = indifferent to opposing stances; 100% = equal and opposite to their support for their own at the furthest extreme precept. |  |
| `EnhancedIdeology.ConversionStancePull` | Conversion strength: {0} |  |
| `EnhancedIdeology.ConversionStancePull.Tip` | How much harder a successful conversion attempt (a moral guide's directed action) pushes a pawn's beliefs than an ordinary conversion attempt. Higher = faster conversions. |  |
| `EnhancedIdeology.DebateConvictionChange` | Debate conviction change: {0} |  |
| `EnhancedIdeology.DebateConvictionChange.Tip` | How far a single won argument moves belief on the issue, relative to default. Shifts both the precept and the conviction in that precept simultaneously. Higher = each won debate persuades more. Leads to faster conversions. |  |
| `EnhancedIdeology.ConversionOpinionMultiplier` | Friendship bonus (conversion): {0} |  |
| `EnhancedIdeology.ConversionOpinionMultiplier.Tip` | How much a pawn's opinion of someone trying to change their precept amplifies the effect. At 1x and opinion +100, both the certainty knock and the belief pull are doubled. At 0x, opinion has no effect. Not used when Peer Pressure is installed — that mod's own multiplier setting takes over instead. |  |
| `EnhancedIdeology.SaveCompatMinCertainty` | Save-load minimum certainty: {0} |  |
| `EnhancedIdeology.SaveCompatMinCertainty.Tip` | When loading a vanilla or pre-mod save, pawns whose certainty is below this have their beliefs seeded to at least this target instead of zero. Prevents a pawn with 0% certainty from being left with no convictions whatsoever. |  |
| `EnhancedIdeology.ShowOpinionTab` | Show Ideology tab |  |
| `EnhancedIdeology.ShowOpinionTab.Tip` | Show the Ideology tab on pawns and caravans. When off, the Social tab gets an Ideology button instead, which opens the same view in a window that follows the selected pawn. |  |
| `EnhancedIdeology.IdeoChangeNotification` | Ideoligion change notifications: |  |
| `EnhancedIdeology.IdeoChangeNotification.Tip` | How you are told when a colonist, prisoner or slave changes ideoligion. Rituals, speeches, the convert ability and mental breaks still mention conversions in their own letters and messages. |  |
| `EnhancedIdeology.IdeoChangeNotification.Letter` | Letter |  |
| `EnhancedIdeology.IdeoChangeNotification.Message` | Message |  |
| `EnhancedIdeology.IdeoChangeNotification.Off` | Off |  |
| `EnhancedIdeology.DebugInteractionWorkers` | DEV: Debug Interaction Workers |  |
| `EnhancedIdeology.DebugInteractionWorkers.Tip` | Enables debug logging for interaction workers when dev mode is active. I suggest you leave this off unless debugging Enhanced Ideology specifically. |  |

## Keyed/TabOpinion.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TabOpinion` | Ideology |  |
| `EnhancedIdeology.OpenOpinionCard` | Ideology... |  |
| `EnhancedIdeology.IdeologyOpinions` | Ideology Opinions |  |
| `EnhancedIdeology.ColIssue` | Issue |  |
| `EnhancedIdeology.ColStance` | Stance |  |
| `EnhancedIdeology.ColStrength` | Strength |  |
| `EnhancedIdeology.StanceDontCare` | Don't care |  |
| `EnhancedIdeology.StanceTooltip` | On the issue of {1}, {PAWN_nameDef} has the stance {2} with conviction {3}. {IDEO_name} preaches {5}; {PAWN_nameDef}'s opinion of that stance: {6}. |  |
| `EnhancedIdeology.StanceChangedRung` | Since yesterday, {PAWN_nameDef}'s stance has moved from {1} to {2}. |  |
| `EnhancedIdeology.StanceChangedStrength` | Since yesterday, {PAWN_nameDef}'s conviction has gone from {1} to {2}. |  |
| `EnhancedIdeology.TraitFavors` | {PAWN_nameDef}'s trait {1} favors {2}, drawing {PAWN_objective} toward it. |  |
| `EnhancedIdeology.TraitOpposes` | {PAWN_nameDef}'s trait {1} opposes {2}, pushing {PAWN_objective} away from it. |  |
| `EnhancedIdeology.TraitMemeApproves` | {PAWN_nameDef}'s trait {1} approves of the {2} meme, drawing {PAWN_objective} toward {3}. |  |
| `EnhancedIdeology.TraitMemeDisapproves` | {PAWN_nameDef}'s trait {1} disapproves of the {2} meme, pushing {PAWN_objective} away from {3}. |  |
| `EnhancedIdeology.PawnOpinionTooltip` | {PAWN_nameDef}'s opinion of {IDEO_name}: {2} |  |
| `EnhancedIdeology.PawnOptionToolTip.FromMemesAndPrecepts` | From memes and precepts: {0} |  |
| `EnhancedIdeology.PawnOptionToolTip.FromPersonalBeliefs` | From personal beliefs: {0} |  |
| `EnhancedIdeology.PawnOptionToolTip.FromInterpersonalRelationships` | From interpersonal relationships: {0} |  |
| `EnhancedIdeology.Unreachable.NoContact` | Too little contact with this ideoligion in the past year to convert to it (contact {0}, needs more than {1}). |  |
| `EnhancedIdeology.Unreachable.NotLocal` | Nobody nearby holds this ideoligion, so it is not a conversion target. |  |

## Keyed/TabSocial.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.PawnCertaintyTooltip` | {PAWN_nameDef}'s certainty in {IDEO_name}: {2} |  |
| `EnhancedIdeology.CertaintyTarget` | Target certainty: {0} |  |
| `EnhancedIdeology.CertainChangePerDay` | Drifting toward it at {0}/day |  |
| `EnhancedIdeology.CertaintyBandStructural` | Structural (beliefs & nature): {0} |  |
| `EnhancedIdeology.CertaintyBandRelational` | Congregation: {0} |  |
| `EnhancedIdeology.CertaintyBandPractice` | Practice (recent rites): {0} |  |
| `EnhancedIdeology.CouplingPenalty` | Opposed practices |  |
| `EnhancedIdeology.DietGeneAntiMeat` | Obligate herbivore |  |
| `EnhancedIdeology.DietGeneProMeat` | Obligate carnivore |  |
| `EnhancedIdeology.XenotypePreferred` | Preferred xenotype |  |
| `EnhancedIdeology.XenotypeDisapproved` | Disapproved xenotype |  |

## Keyed/Work_CompleteReligiousBook.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.InsufficientCertaintyToWrite` | Certainty must be above {0} to write religious texts. |  |

## DefInjected/RecipeDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) |  |
| `EB_WriteIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) |  |
| `EB_WriteIllustratedIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) |  |
| `EB_WriteIllustratedIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) |  |
| `EB_WriteIllustratedIdeobook.ingredients.2.filter.customSummary` | precious materials |  |
| `EB_WriteIdeobook.label` | write religious book |  |
| `EB_WriteIdeobook.description` | Write a religious book detailing your ideology's beliefs. Requires high certainty in one's ideoligion. |  |
| `EB_WriteIdeobook.jobString` | writing a religious book. |  |
| `EB_WriteIllustratedIdeobook.label` | write illustrated religious book |  |
| `EB_WriteIllustratedIdeobook.description` | Write an illuminated religious book adorned with jems and inks. The quality of materials increases the devotional aspects of reading it. Requires high certainty in one's ideoligion. |  |
| `EB_WriteIllustratedIdeobook.jobString` | illustrating religious book. |  |

## DefInjected/ThingDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Ideobook.label` | religious book |  |
| `EB_Ideobook.description` | A book containing fictional or true stories for the pleasure and edification of the reader. |  |
| `EB_UnfinishedDeskIdeobook.label` | unfinished religious book |  |
| `EB_UnfinishedDeskIdeobook.description` | An unfinished religious book being written at the writing desk. |  |
| `EB_WritingDesk.label` | writing desk |  |
| `EB_WritingDesk.description` | A desk for composing ideological texts. Only colonists with deep conviction in their beliefs can write at it. |  |

## DefInjected/HistoryEventDef

| key | source | translation |
|-----|--------|-------------|
| `EB_DestroyedReligiousBook.label` | destroyed religious book |  |
| `EB_BookDestroyed.label` | religious book was destroyed |  |
| `EB_Contemplated.label` | contemplated |  |

## DefInjected/HediffDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BrainwipeRecovery.label` | belief reformation |  |
| `EB_BrainwipeRecovery.description` | This person's beliefs were shattered by a psychic brainwipe. Their convictions are weak and unfocused, leaving them unusually open to ideological influence. |  |

## DefInjected/InspirationDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ReligiousEnlightenment.label` | religious enlightenment |  |
| `EB_ReligiousEnlightenment.beginLetter` | [PAWN_pronoun] feels a moment of divine clarity and is compelled to write a religious text. |  |
| `EB_ReligiousEnlightenment.baseInspectLine` | Inspired: Religious enlightenment |  |
| `EB_ReligiousEnlightenment.endMessage` | [PAWN_nameDef]'s moment of religious enlightenment has passed. |  |

## DefInjected/InteractionDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ConversionLog.label` | conversion |  |
| `EB_ConversionLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] converted to a new faith. |  |
| `EB_CrisisOfFaithLog.label` | crisis of faith |  |
| `EB_CrisisOfFaithLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] experienced a crisis of faith. |  |
| `EB_IdeologicalDebateMeme.label` | ideological debate over memes |  |
| `EB_IdeologicalDebateMeme.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated memes. |  |
| `EB_IdeologicalDebatePrecept.label` | ideological debate over precepts |  |
| `EB_IdeologicalDebatePrecept.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated beliefs. |  |

## DefInjected/RulePackDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Sentence_DebateWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] won the debate. |  |
| `EB_Sentence_InitiatorWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] proved more persuasive. |  |
| `EB_Sentence_RecipientWon.rulePack.rulesStrings.0` | sent->[RECIPIENT_nameDef] proved more persuasive. |  |
| `EB_Sentence_DebateDraw.rulePack.rulesStrings.0` | sent->Neither changed their view. |  |

## DefInjected/JobDef

| key | source | translation |
|-----|--------|-------------|
| `EB_IconoclastDebate.reportString` | haranguing TargetA about ideology. |  |
| `EB_IconoclastAgitate.reportString` | haranguing TargetA about ideology. |  |
| `EB_PlaceAndBurnUntilDestroyed.reportString` | placing TargetA on the ground to burn. |  |
| `EB_DebateRelax.reportString` | debating ideology. |  |
| `EB_Pray.reportString` | contemplating. |  |

## DefInjected/WorkGiverDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobookAtDesk.label` | write religious books |  |
| `EB_WriteIdeobookAtDesk.verb` | write |  |
| `EB_WriteIdeobookAtDesk.gerund` | writing religious books |  |

## DefInjected/MentalStateDef

| key | source | translation |
|-----|--------|-------------|
| `EB_CrisisOfFaith.label` | crisis of faith |  |
| `EB_CrisisOfFaith.beginLetterLabel` | crisis of faith |  |
| `EB_CrisisOfFaith.beginLetter` | {0} is having a crisis of faith.\n\n[PAWN_pronoun] will spend the next day or two in contemplation, questioning [PAWN_possessive] beliefs. |  |
| `EB_CrisisOfFaith.recoveryMessage` | {0}'s crisis of faith has passed. |  |
| `EB_CrisisOfFaith.baseInspectLine` | Mental state: Crisis of faith |  |
| `EB_Iconoclast.label` | iconoclast |  |
| `EB_Iconoclast.beginLetter` | {0} had a mental break and is being an iconoclast.\n\n[PAWN_pronoun] is going try and burn religious books. |  |
| `EB_Iconoclast.recoveryMessage` | {0} is no longer being an iconoclast. |  |
| `EB_Iconoclast.baseInspectLine` | Mental state: Iconoclast |  |
| `EB_ArrestedDebater.label` | defiant rant |  |
| `EB_ArrestedDebater.recoveryMessage` | {0} has exhausted their ideological fury. |  |
| `EB_ArrestedDebater.baseInspectLine` | Mental state: Defiant rant |  |

## DefInjected/IssueDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation |  |

## DefInjected/NeedDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation |  |
| `EB_Contemplation.description` | This pawn's ideology requires regular contemplation. Neglecting it erodes their sense of devotion. |  |

## DefInjected/PreceptDef

| key | source | translation |
|-----|--------|-------------|
| `Contemplation_Required.label` | required |  |
| `Contemplation_Required.description` | Contemplation is a sacred obligation. Members must contemplate regularly, and the moral guide is expected to lead by example. |  |
| `Contemplation_Respected.label` | respected |  |
| `Contemplation_Respected.description` | Contemplation is a meaningful practice, and those who contemplate regularly are held in higher regard. |  |
| `Contemplation_Normal.label` | acceptable |  |
| `Contemplation_Normal.description` | Contemplation is a personal matter — neither encouraged nor discouraged. |  |
| `Contemplation_Disapproved.label` | disapproved |  |
| `Contemplation_Disapproved.description` | Contemplation is seen as weakness or superstition. Members who contemplate are viewed unfavorably. |  |
| `Contemplation_Forbidden.label` | forbidden |  |
| `Contemplation_Forbidden.description` | Contemplation is strictly forbidden. Any member caught contemplating will be shunned. |  |

## DefInjected/ThoughtDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ContemplationNeed.stages.0.label` | contemplated regularly |  |
| `EB_ContemplationNeed.stages.0.description` | I've been faithful in my contemplations. It brings me peace. |  |
| `EB_ContemplationNeed.stages.1.label` | contemplation neglected |  |
| `EB_ContemplationNeed.stages.1.description` | I haven't found time to contemplate. My devotion is slipping. |  |
| `EB_ContemplationNeed.stages.2.label` | contemplation severely neglected |  |
| `EB_ContemplationNeed.stages.2.description` | I've gone far too long without contemplation. I feel spiritually adrift. |  |
| `EB_WitnessedContemplation_Approved.stages.0.label` | contemplated devoutly |  |
| `EB_WitnessedContemplation_Disapproved.stages.0.label` | engaged in contemplation |  |
| `EB_WitnessedContemplation_Forbidden.stages.0.label` | defied the ban on contemplation |  |
| `EB_ReligiousBookDestroyed.stages.0.label` | religious book destroyed |  |
| `EB_ReligiousBookDestroyed.stages.0.description` | Our religious book was destroyed. That is absolutely inexcusable. |  |
| `EB_WroteSacrilegousBinding.stages.0.label` | defiled a sacred text |  |
| `EB_WroteSacrilegousBinding.stages.0.description` | I bound a holy book in animal hide. That was wrong. |  |
| `EB_ReadingLeatherboundBook.stages.0.label` | reading leather-bound scripture |  |
| `EB_ReadingLeatherboundBook.stages.0.description` | This holy text is bound in animal hide. Holding it feels wrong. |  |
| `EB_GoodDebate.stages.0.label` | good debate |  |
| `EB_GoodDebate.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. |  |
| `EB_BadDebate.stages.0.label` | heretical debate |  |
| `EB_BadDebate.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. |  |
| `EB_GoodDebateOpinion.stages.0.label` | good debate |  |
| `EB_GoodDebateOpinion.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. |  |
| `EB_BadDebateOpinion.stages.0.label` | heretical debate |  |
| `EB_BadDebateOpinion.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. |  |
| `EB_ProselytizerDebated.stages.0.label` | spread the word |  |
| `EB_ProselytizerDebated.stages.0.description` | I argued for the truth of my faith. Whatever the outcome, the attempt itself was a righteous act. |  |
| `EB_ProselytizerConverted.stages.0.label` | brought a soul to the faith |  |
| `EB_ProselytizerConverted.stages.0.description` | I brought someone into the light of our faith. There is no greater calling. |  |
| `EB_ProselytizerFailedConversion.stages.0.label` | failed to convert |  |
| `EB_ProselytizerFailedConversion.stages.0.description` | I tried to bring someone to the faith and failed. They remain in their ignorance. |  |
| `EB_ApostacyDebated.stages.0.label` | faith challenged |  |
| `EB_ApostacyDebated.stages.0.description` | I had to defend the truth of my faith against a challenger. The very fact they dared question it is an insult. |  |
| `EB_HereticCoBeliever.stages.0.label` | heretic |  |
| `EB_HereticCoBeliever.stages.0.description` | They claim to share my faith, yet they stray from its teachings. |  |
| `EB_CognitiveDissonance.stages.0.label` | cognitive dissonance |  |
| `EB_CognitiveDissonance.stages.0.description` | I shouldn't be participating in other ideoligion's practices. |  |
| `EB_FaithReaffirmed.stages.0.label` | faith reaffirmed |  |
| `EB_FaithReaffirmed.stages.0.description` | Seeing another tradition's way of doing things reminds me why I value my own path. |  |
| `EB_LowCertaintyCoBeliever.stages.0.label` | wavering co-believer |  |
| `EB_LowCertaintyCoBeliever.stages.1.label` | faithless co-believer |  |
| `EB_LowCertaintyCoBeliever.stages.2.label` | apostate-hearted co-believer |  |

## DefInjected/RitualAttachableOutcomeEffectDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BeliefReinforcement.label` | belief reinforcement |  |
| `EB_BeliefReinforcement.effectDesc` | participants' convictions will be reinforced toward orthodoxy. |  |
| `EB_BeliefReinforcement.letterInfoText` | The ritual deepened the participants' convictions. |  |
