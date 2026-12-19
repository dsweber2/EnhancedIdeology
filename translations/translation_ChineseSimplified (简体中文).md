<!-- EnhancedIdeology Translation Template: English → ChineseSimplified (简体中文) -->
<!-- Author: claude -->
<!-- Pipes in text: use \| -->

## Keyed/Books.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.BookReadingBenefit` | {IDEO} - {1} conviction shift/qd | {IDEO} - {1} 信念偏移/象 |
| `EnhancedIdeology.BookReadingReport` | {REPORT} (learning {IDEO}: {RATE}/hr) | {REPORT}（学习{IDEO}：{RATE}/小时） |
| `EnhancedIdeology.BookBeliefsHeader` | Beliefs advocated | 所倡导的信仰 |
| `EnhancedIdeology.BookWrittenBy` | Written by {AUTHOR} | 作者：{AUTHOR} |
| `EnhancedIdeology.ShiftRatePerQuadrum` | {0}/qd | {0}/象 |
| `EnhancedIdeology.LetterReligiousBookDestroyedLabel` | Religious book destroyed | 宗教书籍被毁 |
| `EnhancedIdeology.LetterReligiousBookDestroyedText` | {BOOK}, an important religious book for {IDEO}, has been destroyed. Followers of {IDEO} won't be happy about it. | {BOOK}，{IDEO}的重要宗教书籍，已被摧毁。{IDEO}的信徒对此将大为不满。 |
| `EnhancedIdeology.DestroyBookByBurningItUpsetIdeo` | Destroy {BOOK} by burning it. This will upset {IDEO_memberNamePlural} of {IDEO}. | 焚毁{BOOK}。此举将激怒{IDEO}的{IDEO_memberNamePlural}。 |
| `EnhancedIdeology.DestroyBookByBurningIt` | Destroy {BOOK} by burning it. | 焚毁{BOOK}。 |
| `EnhancedIdeology.NoColonistCanDestroy` | No colonist can destroy {BOOK}. | 没有殖民者能销毁{BOOK}。 |
| `EnhancedIdeology.ConfirmDestroyBookByBurningItUpsetIdeo` | Are you sure you want to make {PAWN} burn {BOOK}? Doing so will greatly upset all {IDEO_memberNamePlural} of {IDEO}. | 确定要让{PAWN}焚毁{BOOK}吗？此举将严重冒犯{IDEO}的所有{IDEO_memberNamePlural}。 |
| `EnhancedIdeology.ConfirmDestroyBookByBurningIt` | Are you sure you want to make {PAWN} burn {BOOK}? | 确定要让{PAWN}焚毁{BOOK}吗？ |
| `EnhancedIdeology.BookBurningSuccess` | {PAWN} has destroyed {BOOK}. This has greatly upset {IDEO_memberNamePlural} of {IDEO}. | {PAWN}已销毁{BOOK}。此举严重冒犯了{IDEO}的{IDEO_memberNamePlural}。 |

## Keyed/Contemplation.xml

| key | source | translation |
|-----|--------|-------------|
| `EB_NoPewToPrayIn` | {PAWN_nameDef} couldn't find a ritual seat to contemplate in for {IDEO_name}. | {PAWN_nameDef}找不到可供沉思{IDEO_name}的礼仪座席。 |
| `EB_ContemplationRoomDisrespected` | {PAWN_nameDef}'s {IDEO_name} contemplation room is disrespected. | {PAWN_nameDef}的{IDEO_name}沉思室遭到亵渎。 |
| `EB_ContemplationActivityReport` | contemplating (gain: {0}/hr) | 沉思中（获益：{0}/小时） |
| `EB_ContemplationSiteStatLabel` | Contemplation gain | 沉思收益 |
| `EB_ContemplationSiteStatReport` | Conviction reinforcement rate per hour during contemplation. Shown for the selected pawn, or as a base multiplier when no pawn is selected. Scales with room impressiveness and the pawn's current conviction strength. Additional +10% per fellow believer in the room. | 沉思期间每小时的信念强化速率。显示所选棋子的数值，未选中棋子时显示基础倍率。与房间印象度及棋子当前信念强度成比例。房间内每多一位同信徒额外+10%。 |
| `EB_ContemplationSiteInspect` | Contemplation gain: {0} | 沉思收益：{0} |

## Keyed/Convert.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Convert.CertaintyKnock` | Temporary certainty reduction: {0} | 临时认可度降低：{0} |
| `EnhancedIdeology.Convert.SuccessChance` | Chance to win the debate: {0} | 赢得辩论的概率：{0} |
| `EnhancedIdeology.Convert.ConversionChance` | Chance to convert if you win: {0} | 赢得后转化的概率：{0} |
| `EnhancedIdeology.Convert.TargetBeliefs` | Target beliefs (a random 1-{0} of): | 目标信仰（随机1-{0}条）： |
| `EnhancedIdeology.Convert.NoOpposition` | They oppose nothing your faith preaches - there is nothing to convert. | 对方对你信仰所宣扬的内容毫无异议——无从转化。 |
| `EnhancedIdeology.Convert.Factors` | Factors (you vs. them): | 影响因素（你 vs. 对方）： |
| `EnhancedIdeology.Convert.Factor.ConversionPower` | Conversion power: {0} vs {1} | 教化能力：{0} vs {1} |
| `EnhancedIdeology.Convert.Factor.Intellectual` | Intellectual debate: {0} vs {1} | 智识辩论：{0} vs {1} |
| `EnhancedIdeology.Convert.Factor.Social` | Social impact: {0} vs {1} | 社交影响：{0} vs {1} |

## Keyed/IdeoChange.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.LetterLabelIdeoChange` | Ideoligion change | 文化转变 |
| `EnhancedIdeology.IdeoChange.Drift` | {PAWN_labelShort}'s doubts about {OLDIDEO_name} have grown too strong. {PAWN_pronoun} now follows {NEWIDEO_name}. | {PAWN_labelShort}对{OLDIDEO_name}的怀疑已无法压抑，如今转而信奉{NEWIDEO_name}。 |
| `EnhancedIdeology.IdeoChange.Crisis` | {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | {PAWN_labelShort}放弃了{OLDIDEO_name}，如今信奉{NEWIDEO_name}。 |
| `EnhancedIdeology.IdeoChange.Ritual` | The conversion ritual worked: {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | 教化仪式成功了：{PAWN_labelShort}放弃了{OLDIDEO_name}，如今信奉{NEWIDEO_name}。 |
| `EnhancedIdeology.IdeoChange.BookDestroyed` | Shaken by the destruction of {BOOK_label}, {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | {BOOK_label}被毁使{PAWN_labelShort}深受动摇，放弃了{OLDIDEO_name}，如今信奉{NEWIDEO_name}。 |

## Keyed/Interaction_IdeologicalDebate.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.IdeologicalDebateOutcomeSocialFight` | {PAWN1_labelShort} tried to debate ideological views with {PAWN2_labelShort}. This led to a social fight! | {PAWN1_labelShort}试图与{PAWN2_labelShort}就意识形态观点展开辩论，结果引发了肢体冲突！ |
| `EnhancedIdeology.LetterLabelIdeologicalDebateConversion` | Ideological conversion | 意识形态教化 |
| `EnhancedIdeology.LetterIdeologicalDebateConversionText` | After debating {ISSUE_label}, {CONVINCER_labelShort} convinced {CONVINCED_labelShort} to abandon {OLDIDEO_name} and embrace {NEWIDEO_name}. | 在就{ISSUE_label}展开辩论后，{CONVINCER_labelShort}说服{CONVINCED_labelShort}放弃了{OLDIDEO_name}，转而信仰{NEWIDEO_name}。 |
| `EnhancedIdeology.DebateLog.AboutMeme` | [INITIATOR_nameDef] debated [RECIPIENT_nameDef] about the meme [TOPIC_label]. | [INITIATOR_nameDef]与[RECIPIENT_nameDef]就模因[TOPIC_label]展开辩论。 |
| `EnhancedIdeology.DebateLog.AboutPrecept` | [INITIATOR_nameDef] debated [TOPIC_label] with [RECIPIENT_nameDef]. | [INITIATOR_nameDef]与[RECIPIENT_nameDef]就[TOPIC_label]展开辩论。 |
| `EnhancedIdeology.DebateLog.Generic` | [INITIATOR_nameDef] debated with [RECIPIENT_nameDef]. | [INITIATOR_nameDef]与[RECIPIENT_nameDef]展开辩论。 |
| `EnhancedIdeology.DebateSent.InitiatorMoved` | [INITIATOR_nameDef] moved [RECIPIENT_nameDef] towards stance "[WINNING_STANCE_label]". | [INITIATOR_nameDef]使[RECIPIENT_nameDef]向立场"[WINNING_STANCE_label]"靠近。 |
| `EnhancedIdeology.DebateSent.RecipientMoved` | [RECIPIENT_nameDef] moved [INITIATOR_nameDef] towards stance "[WINNING_STANCE_label]". | [RECIPIENT_nameDef]使[INITIATOR_nameDef]向立场"[WINNING_STANCE_label]"靠近。 |
| `EnhancedIdeology.DebateSent.WinnerPersuasive` | [WINNER_nameDef] proved more persuasive. | [WINNER_nameDef]更具说服力。 |
| `EnhancedIdeology.DebateSent.Draw` | Neither changed their view. | 双方均未改变立场。 |
| `EnhancedIdeology.JobReport_Debating` | Debating {0} | 正在与{0}辩论 |
| `EnhancedIdeology.DraftDisabled_HeldInDebate` | Held in debate by {0} | 被{0}困在辩论中 |
| `EnhancedIdeology.CrisisLog.Wander` | [INITIATOR_nameDef] experienced a crisis of faith. | [INITIATOR_nameDef]经历了信仰危机。 |
| `EnhancedIdeology.CrisisLog.MoodBreak` | [INITIATOR_nameDef]'s crisis of faith compounded [INITIATOR_possessive] misery. | [INITIATOR_nameDef]的信仰危机加剧了[INITIATOR_possessive]的痛苦。 |

## Keyed/Reassure.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Reassure.CertaintyGain` | Certainty gain on win: +{0} | 赢得后的认可度获益：+{0} |
| `EnhancedIdeology.Reassure.SuccessChance` | Chance to win the debate: {0} | 赢得辩论的概率：{0} |
| `EnhancedIdeology.Reassure.SelfTarget` | Self-reassurance: guaranteed success | 自我安慰：必然成功 |
| `EnhancedIdeology.Reassure.TargetBeliefs` | Beliefs to reinforce (a random 1-{0} of): | 待强化的信仰（随机1-{0}条）： |
| `EnhancedIdeology.Reassure.NoHeterodoxy` | Their beliefs are already orthodox - there is nothing to reinforce. | 对方的信仰已是正统——无需强化。 |
| `EnhancedIdeology.Reassure.FailMessage` | {0} failed to reassure {1}. | {0}未能安慰{1}。 |

## Keyed/Settings.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TranslationCredit` | Translation: dsweber2 | 翻译：claude |
| `EnhancedIdeology.Section.Ideoligion` | Ideology | 文化 |
| `EnhancedIdeology.Section.Precept` | Precept | 戒律 |
| `EnhancedIdeology.Section.Compat` | Compatibility | 兼容性 |
| `EnhancedIdeology.Section.Interface` | Interface | 界面 |
| `EnhancedIdeology.Section.Debug` | Debug | 调试 |
| `EnhancedIdeology.SubSection.Belief` | Personal Certainty dynamics | 个人认可度动态 |
| `EnhancedIdeology.SubSection.Conversion` | Conversion effects | 教化效果 |
| `EnhancedIdeology.CertaintyDriftRate` | Certainty drift rate: {0}/day | 认可度漂移速率：{0}/天 |
| `EnhancedIdeology.CertaintyDriftRate.Tip` | How fast a pawn's certainty moves toward its target each day. Higher = faith reacts faster to circumstances. Makes for more dynamic beliefs. | 棋子的认可度每天向目标值靠近的速度。越高表示信仰对环境的反应越快，信仰变化更为动态。 |
| `EnhancedIdeology.RelationalMaxRange` | Relational influence: ±{0} | 关系影响：±{0} |
| `EnhancedIdeology.RelationalMaxRange.Tip` | The most that a pawn's opinion of their co-religionists can raise or lower their target certainty. | 棋子对同信徒的看法能够提升或降低目标认可度的最大幅度。 |
| `EnhancedIdeology.PracticeMaxRange` | Practice influence: ±{0} | 实践影响：±{0} |
| `EnhancedIdeology.PracticeMaxRange.Tip` | The most that precept moods (from rituals, veneration, taboos, etc) can raise or lower target certainty. | 戒律情绪（来自仪式、崇拜、禁忌等）能够提升或降低目标认可度的最大幅度。 |
| `EnhancedIdeology.CrisisThreshold` | Crisis of faith threshold: {0} | 信仰危机阈值：{0} |
| `EnhancedIdeology.CrisisThreshold.Tip` | When a pawn's certainty falls below this, they may have a crisis-of-faith breakdown. Higher = more crises. | 当棋子的认可度低于此值时，可能发生信仰危机崩溃。越高则危机越频繁。 |
| `EnhancedIdeology.BookWriteMinCertainty` | Religious book writing threshold: {0} | 撰写宗教书籍阈值：{0} |
| `EnhancedIdeology.BookWriteMinCertainty.Tip` | The minimum certainty a pawn needs to write a religious book. | 棋子撰写宗教书籍所需的最低认可度。 |
| `EnhancedIdeology.ConversionPace` | Conversion pace: {0} | 教化速度：{0} |
| `EnhancedIdeology.ConversionPace.Tip` | How quickly pawns abandon a poorly-fitting faith on their own, relative to default. Higher = spontaneous conversions are more likely. | 棋子自发放弃不适合信仰的速度（相对于默认值）。越高则自发转化越容易发生。 |
| `EnhancedIdeology.ConversionCertaintyKnock` | Conversion attempt Certainty loss: {0} | 教化尝试认可度损失：{0} |
| `EnhancedIdeology.ConversionCertaintyKnock.Tip` | During a conversion attempt, if it's successful but doesn't immediately flip the pawn, multiply by this. 0.8x = an 80%-certain pawn drops to 64%. Lower = conversion attempts more impactful. Conversion rituals apply this twice per outcome step on success, and its inverse once per step on failure. | 教化尝试成功但未立即转化棋子时，对方认可度乘以此系数。0.8倍=认可度80%的棋子降至64%。越低则教化尝试影响越大。教化仪式成功时每级结果应用此系数两次，失败时每级应用其倒数一次。 |
| `EnhancedIdeology.ConversionReach` | Conversion reach | 教化范围 |
| `EnhancedIdeology.ConversionReach.Tip` | Which ideoligions a pawn can drift into on their own, or turn to in a crisis of faith. | 角色可自行转向、或在信仰危机中投向哪些文化。 |
| `EnhancedIdeology.ConversionReach.Global` | Global | 全局 |
| `EnhancedIdeology.ConversionReach.Global.Tip` | Every ideoligion in the world is a possible target. | 世界上的任何文化都是可能的目标。 |
| `EnhancedIdeology.ConversionReach.Exposure` | Exposure | 接触 |
| `EnhancedIdeology.ConversionReach.Exposure.Tip` | An ideoligion is a possible target if the colony has had enough contact in the past year: visitors, traders and guests, caravan visits, quests, and comms calls all contribute. Allied factions and map non-hostile pawns always count. | 若殖民地在过去一年中与某文化有足够接触，该文化即为可能的目标：访客、商人与客人、远行队拜访、任务以及通讯台通话都会累计。盟友派系以及地图上的非敌对人员始终计入。 |
| `EnhancedIdeology.ConversionReach.Local` | Local only | 仅限本地 |
| `EnhancedIdeology.ConversionReach.Local.Tip` | An ideoligion is a possible target only if held by a non-hostile pawn on the same map or caravan. | 仅当同一地图或同一远行队中有非敌对人员信奉某文化时，该文化才是可能的目标。 |
| `EnhancedIdeology.ConvictionDecayRate` | Conviction decay: {0}/quadrum | 信念衰减：{0}/象 |
| `EnhancedIdeology.ConvictionDecayRate.Tip` | How much conviction strength precepts lose per quadrum. Precepts linked to a trait drift toward the trait's stance instead. Note that 100% conviction is at a precept average of 20, max is 50. Higher = stronger need for reinforcing beliefs. | 戒律每象损失的信念强度。与特性相关的戒律则会向该特性的立场漂移。注意：100%信念对应戒律平均值20，上限为50。越高则越需要强化信仰。 |
| `EnhancedIdeology.PreceptOppositionScale` | Opposite-stance opposition: {0} | 对立立场反对度：{0} |
| `EnhancedIdeology.PreceptOppositionScale.Tip` | How strongly a pawn opposes the stance at the opposite extreme of an issue, as a fraction of their conviction. At 100%, a pawn with Cannibalism: Disapproved 12 has opinion -12 of Cannibalism: Required (ravenous). 0% = indifferent to opposing stances; 100% = equal and opposite to their support for their own at the furthest extreme precept. | 棋子对某议题极端对立立场的反对强度，以其信念的分数表示。100%时，持有"食人：不赞成 12"的棋子对"食人：必须（饥渴）"的看法为-12。0%=对对立立场漠不关心；100%=与其对最极端戒律的支持等量且相反。 |
| `EnhancedIdeology.ConversionStancePull` | Conversion strength: {0} | 教化强度：{0} |
| `EnhancedIdeology.ConversionStancePull.Tip` | How much harder a successful conversion attempt (a moral guide's directed action) pushes a pawn's beliefs than an ordinary conversion attempt. Higher = faster conversions. | 一次成功的教化尝试（道德向导的定向行动）比普通转化尝试更有力地推动棋子信仰改变的程度。越高则教化越快。 |
| `EnhancedIdeology.DebateConvictionChange` | Debate conviction change: {0} | 辩论信念变化：{0} |
| `EnhancedIdeology.DebateConvictionChange.Tip` | How far a single won argument moves belief on the issue, relative to default. Shifts both the precept and the conviction in that precept simultaneously. Higher = each won debate persuades more. Leads to faster conversions. | 单次赢得的辩论使该议题信仰移动的程度（相对于默认值）。同时改变戒律及其信念强度。越高则每次赢得的辩论说服力越强，教化速度越快。 |
| `EnhancedIdeology.ConversionOpinionMultiplier` | Friendship bonus (conversion): {0} | 友谊加成（教化）：{0} |
| `EnhancedIdeology.ConversionOpinionMultiplier.Tip` | How much a pawn's opinion of someone trying to change their precept amplifies the effect. At 1x and opinion +100, both the certainty knock and the belief pull are doubled. At 0x, opinion has no effect. Not used when Peer Pressure is installed — that mod's own multiplier setting takes over instead. | 棋子对试图改变其戒律者的看法对效果的放大程度。1倍且好感度+100时，认可度降低和信仰牵引均翻倍。0倍时好感度无效果。安装"同伴压力"模组时不生效——改由该模组自身的倍率设置接管。 |
| `EnhancedIdeology.SaveCompatMinCertainty` | Save-load minimum certainty: {0} | 存档兼容最低认可度：{0} |
| `EnhancedIdeology.SaveCompatMinCertainty.Tip` | When loading a vanilla or pre-mod save, pawns whose certainty is below this have their beliefs seeded to at least this target instead of zero. Prevents a pawn with 0% certainty from being left with no convictions whatsoever. | 加载原版或模组前存档时，认可度低于此值的棋子将以此值为最低目标播种信念，而非归零。防止0%认可度的棋子完全失去一切信念。 |
| `EnhancedIdeology.ShowOpinionTab` | Show Ideology tab | 显示文化标签页 |
| `EnhancedIdeology.ShowOpinionTab.Tip` | Show the Ideology tab on pawns and caravans. When off, the Social tab gets an Ideology button instead, which opens the same view in a window that follows the selected pawn. | 在角色和远行队上显示文化标签页。关闭后，社交标签页中会出现一个文化按钮，在一个跟随所选角色的窗口中打开相同的内容。 |
| `EnhancedIdeology.IdeoChangeNotification` | Ideoligion change notifications: | 文化转变通知： |
| `EnhancedIdeology.IdeoChangeNotification.Tip` | How you are told when a colonist, prisoner or slave changes ideoligion. Rituals, speeches, the convert ability and mental breaks still mention conversions in their own letters and messages. | 殖民者、囚犯或奴隶改变文化时的通知方式。仪式、演讲、教化能力和精神崩溃仍会在各自的信件和消息中提及教化。 |
| `EnhancedIdeology.IdeoChangeNotification.Letter` | Letter | 信件 |
| `EnhancedIdeology.IdeoChangeNotification.Message` | Message | 消息 |
| `EnhancedIdeology.IdeoChangeNotification.Off` | Off | 关闭 |
| `EnhancedIdeology.DebugInteractionWorkers` | DEV: Debug Interaction Workers | 开发：调试交互处理器 |
| `EnhancedIdeology.DebugInteractionWorkers.Tip` | Enables debug logging for interaction workers when dev mode is active. I suggest you leave this off unless debugging Enhanced Ideology specifically. | 开发模式激活时启用交互处理器的调试日志。建议保持关闭，除非专门调试"增强意识形态"模组。 |

## Keyed/TabOpinion.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TabOpinion` | Ideology | 文化 |
| `EnhancedIdeology.OpenOpinionCard` | Ideology... | 文化... |
| `EnhancedIdeology.IdeologyOpinions` | Ideology Opinions | 文化看法 |
| `EnhancedIdeology.ColIssue` | Issue | 议题 |
| `EnhancedIdeology.ColStance` | Stance | 立场 |
| `EnhancedIdeology.ColStrength` | Strength | 强度 |
| `EnhancedIdeology.StanceDontCare` | Don't care | 无所谓 |
| `EnhancedIdeology.StanceTooltip` | On the issue of {1}, {PAWN_nameDef} has the stance {2} with conviction {3}. {IDEO_name} preaches {5}; {PAWN_nameDef}'s opinion of that stance: {6}. | 在{1}议题上，{PAWN_nameDef}持有立场{2}，信念强度为{3}。{IDEO_name}宣扬{5}；{PAWN_nameDef}对该立场的看法：{6}。 |
| `EnhancedIdeology.StanceChangedRung` | Since yesterday, {PAWN_nameDef}'s stance has moved from {1} to {2}. | 自昨天起，{PAWN_nameDef}的立场已从{1}转为{2}。 |
| `EnhancedIdeology.StanceChangedStrength` | Since yesterday, {PAWN_nameDef}'s conviction has gone from {1} to {2}. | 自昨天起，{PAWN_nameDef}的信念强度已从{1}变为{2}。 |
| `EnhancedIdeology.TraitFavors` | {PAWN_nameDef}'s trait {1} favors {2}, drawing {PAWN_objective} toward it. | {PAWN_nameDef}的特性{1}偏向{2}，使其向此倾斜。 |
| `EnhancedIdeology.TraitOpposes` | {PAWN_nameDef}'s trait {1} opposes {2}, pushing {PAWN_objective} away from it. | {PAWN_nameDef}的特性{1}反对{2}，使其远离此立场。 |
| `EnhancedIdeology.TraitMemeApproves` | {PAWN_nameDef}'s trait {1} approves of the {2} meme, drawing {PAWN_objective} toward {3}. | {PAWN_nameDef}的特性{1}认同模因{2}，使其倾向于{3}。 |
| `EnhancedIdeology.TraitMemeDisapproves` | {PAWN_nameDef}'s trait {1} disapproves of the {2} meme, pushing {PAWN_objective} away from {3}. | {PAWN_nameDef}的特性{1}不认同模因{2}，使其远离{3}。 |
| `EnhancedIdeology.PawnOpinionTooltip` | {PAWN_nameDef}'s opinion of {IDEO_name}: {2} | {PAWN_nameDef}对{IDEO_name}的看法：{2} |
| `EnhancedIdeology.PawnOptionToolTip.FromMemesAndPrecepts` | From memes and precepts: {0} | 来自模因与戒律：{0} |
| `EnhancedIdeology.PawnOptionToolTip.FromPersonalBeliefs` | From personal beliefs: {0} | 来自个人信仰：{0} |
| `EnhancedIdeology.PawnOptionToolTip.FromInterpersonalRelationships` | From interpersonal relationships: {0} | 来自人际关系：{0} |
| `EnhancedIdeology.Unreachable.NoContact` | Too little contact with this ideoligion in the past year to convert to it (contact {0}, needs more than {1}). | 过去一年与该文化接触太少，无法改信（接触 {0}，需要大于 {1}）。 |
| `EnhancedIdeology.Unreachable.NotLocal` | Nobody nearby holds this ideoligion, so it is not a conversion target. | 附近无人信奉该文化，因此它不是教化目标。 |

## Keyed/TabSocial.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.PawnCertaintyTooltip` | {PAWN_nameDef}'s certainty in {IDEO_name}: {2} | {PAWN_nameDef}对{IDEO_name}的认可度：{2} |
| `EnhancedIdeology.CertaintyTarget` | Target certainty: {0} | 目标认可度：{0} |
| `EnhancedIdeology.CertainChangePerDay` | Drifting toward it at {0}/day | 以{0}/天的速率向其漂移 |
| `EnhancedIdeology.CertaintyBandStructural` | Structural (beliefs & nature): {0} | 结构性（信仰与本性）：{0} |
| `EnhancedIdeology.CertaintyBandRelational` | Congregation: {0} | 会众：{0} |
| `EnhancedIdeology.CertaintyBandPractice` | Practice (recent rites): {0} | 实践（近期仪式）：{0} |
| `EnhancedIdeology.CouplingPenalty` | Opposed practices | 相悖实践 |
| `EnhancedIdeology.DietGeneAntiMeat` | Obligate herbivore | 纯食草者 |
| `EnhancedIdeology.DietGeneProMeat` | Obligate carnivore | 纯食肉者 |
| `EnhancedIdeology.XenotypePreferred` | Preferred xenotype | 偏好的异种型 |
| `EnhancedIdeology.XenotypeDisapproved` | Disapproved xenotype | 不赞成的异种型 |

## Keyed/Work_CompleteReligiousBook.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.InsufficientCertaintyToWrite` | Certainty must be above {0} to write religious texts. | 撰写宗教文本要求认可度高于{0}。 |

## DefInjected/RecipeDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) | 书页（纺织品、皮革或木材，不含羊毛） |
| `EB_WriteIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) | 封面（皮革或金属） |
| `EB_WriteIllustratedIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) | 书页（纺织品、皮革或木材，不含羊毛） |
| `EB_WriteIllustratedIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) | 封面（皮革或金属） |
| `EB_WriteIllustratedIdeobook.ingredients.2.filter.customSummary` | precious materials | 贵重材料 |
| `EB_WriteIdeobook.label` | write religious book | 撰写宗教书籍 |
| `EB_WriteIdeobook.description` | Write a religious book detailing your ideology's beliefs. Requires high certainty in one's ideoligion. | 撰写一本详述文化信仰的宗教书籍。要求对自身文化有高度认可度。 |
| `EB_WriteIdeobook.jobString` | writing a religious book. | 正在撰写宗教书籍。 |
| `EB_WriteIllustratedIdeobook.label` | write illustrated religious book | 撰写插图宗教书籍 |
| `EB_WriteIllustratedIdeobook.description` | Write an illuminated religious book adorned with jems and inks. The quality of materials increases the devotional aspects of reading it. Requires high certainty in one's ideoligion. | 撰写一本以宝石和彩墨装饰的彩绘宗教书籍。材料质量越高，阅读时的虔诚效果越强。要求对自身文化有高度认可度。 |
| `EB_WriteIllustratedIdeobook.jobString` | illustrating religious book. | 正在为宗教书籍绘制插图。 |

## DefInjected/ThingDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Ideobook.label` | religious book | 宗教书籍 |
| `EB_Ideobook.description` | A book containing fictional or true stories for the pleasure and edification of the reader. | 一本包含虚构或真实故事的书籍，供读者消遣与启迪。 |
| `EB_UnfinishedDeskIdeobook.label` | unfinished religious book | 未完成的宗教书籍 |
| `EB_UnfinishedDeskIdeobook.description` | An unfinished religious book being written at the writing desk. | 一本正在写作桌上撰写的未完成宗教书籍。 |
| `EB_WritingDesk.label` | writing desk | 写作桌 |
| `EB_WritingDesk.description` | A desk for composing ideological texts. Only colonists with deep conviction in their beliefs can write at it. | 用于撰写意识形态文本的桌子。只有对信仰有深厚信念的殖民者才能在此写作。 |

## DefInjected/HistoryEventDef

| key | source | translation |
|-----|--------|-------------|
| `EB_DestroyedReligiousBook.label` | destroyed religious book | 毁坏宗教书籍 |
| `EB_BookDestroyed.label` | religious book was destroyed | 宗教书籍遭到毁坏 |
| `EB_Contemplated.label` | contemplated | 进行了沉思 |

## DefInjected/HediffDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BrainwipeRecovery.label` | belief reformation | 信仰重塑 |
| `EB_BrainwipeRecovery.description` | This person's beliefs were shattered by a psychic brainwipe. Their convictions are weak and unfocused, leaving them unusually open to ideological influence. | 此人的信仰因精神洗脑而支离破碎。其信念薄弱且涣散，使其对意识形态影响异常敏感。 |

## DefInjected/InspirationDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ReligiousEnlightenment.label` | religious enlightenment | 宗教顿悟 |
| `EB_ReligiousEnlightenment.beginLetter` | [PAWN_pronoun] feels a moment of divine clarity and is compelled to write a religious text. | [PAWN_pronoun]感受到一刻神圣的顿悟，被迫驱动去撰写一部宗教文本。 |
| `EB_ReligiousEnlightenment.baseInspectLine` | Inspired: Religious enlightenment | 灵感迸发：宗教顿悟 |
| `EB_ReligiousEnlightenment.endMessage` | [PAWN_nameDef]'s moment of religious enlightenment has passed. | [PAWN_nameDef]的宗教顿悟时刻已过去。 |

## DefInjected/InteractionDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ConversionLog.label` | conversion | 教化 |
| `EB_ConversionLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] converted to a new faith. | r_logentry->[INITIATOR_nameDef]皈依了新信仰。 |
| `EB_CrisisOfFaithLog.label` | crisis of faith | 信仰危机 |
| `EB_CrisisOfFaithLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] experienced a crisis of faith. | r_logentry->[INITIATOR_nameDef]经历了信仰危机。 |
| `EB_IdeologicalDebateMeme.label` | ideological debate over memes | 关于模因的意识形态辩论 |
| `EB_IdeologicalDebateMeme.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated memes. | r_logentry->[INITIATOR_nameDef]与[RECIPIENT_nameDef]就模因展开辩论。 |
| `EB_IdeologicalDebatePrecept.label` | ideological debate over precepts | 关于戒律的意识形态辩论 |
| `EB_IdeologicalDebatePrecept.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated beliefs. | r_logentry->[INITIATOR_nameDef]与[RECIPIENT_nameDef]就信仰展开辩论。 |

## DefInjected/RulePackDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Sentence_DebateWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] won the debate. | sent->[INITIATOR_nameDef]赢得了辩论。 |
| `EB_Sentence_InitiatorWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] proved more persuasive. | sent->[INITIATOR_nameDef]更具说服力。 |
| `EB_Sentence_RecipientWon.rulePack.rulesStrings.0` | sent->[RECIPIENT_nameDef] proved more persuasive. | sent->[RECIPIENT_nameDef]更具说服力。 |
| `EB_Sentence_DebateDraw.rulePack.rulesStrings.0` | sent->Neither changed their view. | sent->双方均未改变立场。 |

## DefInjected/JobDef

| key | source | translation |
|-----|--------|-------------|
| `EB_IconoclastDebate.reportString` | haranguing TargetA about ideology. | 正就理念训斥TargetA。 |
| `EB_IconoclastAgitate.reportString` | haranguing TargetA about ideology. | 正就理念训斥TargetA。 |
| `EB_PlaceAndBurnUntilDestroyed.reportString` | placing TargetA on the ground to burn. | 将TargetA放置于地面焚烧。 |
| `EB_DebateRelax.reportString` | debating ideology. | 辩论理念中。 |
| `EB_Pray.reportString` | contemplating. | 沉思中。 |

## DefInjected/WorkGiverDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobookAtDesk.label` | write religious books | 撰写宗教书籍 |
| `EB_WriteIdeobookAtDesk.verb` | write | 撰写 |
| `EB_WriteIdeobookAtDesk.gerund` | writing religious books | 撰写宗教书籍 |

## DefInjected/MentalStateDef

| key | source | translation |
|-----|--------|-------------|
| `EB_CrisisOfFaith.label` | crisis of faith | 信仰危机 |
| `EB_CrisisOfFaith.beginLetterLabel` | crisis of faith | 信仰危机 |
| `EB_CrisisOfFaith.beginLetter` | {0} is having a crisis of faith.\n\n[PAWN_pronoun] will spend the next day or two in contemplation, questioning [PAWN_possessive] beliefs. | {0}正在经历信仰危机。\n\n[PAWN_pronoun]将在接下来的一两天内沉思，质疑[PAWN_possessive]的信仰。 |
| `EB_CrisisOfFaith.recoveryMessage` | {0}'s crisis of faith has passed. | {0}的信仰危机已过去。 |
| `EB_CrisisOfFaith.baseInspectLine` | Mental state: Crisis of faith | 精神状态：信仰危机 |
| `EB_Iconoclast.label` | iconoclast | 偶像破坏者 |
| `EB_Iconoclast.beginLetter` | {0} had a mental break and is being an iconoclast.\n\n[PAWN_pronoun] is going try and burn religious books. | {0}精神崩溃，正在充当偶像破坏者。\n\n[PAWN_pronoun]将尝试焚烧宗教书籍。 |
| `EB_Iconoclast.recoveryMessage` | {0} is no longer being an iconoclast. | {0}不再充当偶像破坏者。 |
| `EB_Iconoclast.baseInspectLine` | Mental state: Iconoclast | 精神状态：偶像破坏者 |
| `EB_ArrestedDebater.label` | defiant rant | 抗命激辩 |
| `EB_ArrestedDebater.recoveryMessage` | {0} has exhausted their ideological fury. | {0}的理念怒火已经耗尽。 |
| `EB_ArrestedDebater.baseInspectLine` | Mental state: Defiant rant | 精神状态：抗命激辩 |

## DefInjected/IssueDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation | 沉思 |

## DefInjected/NeedDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation | 沉思 |
| `EB_Contemplation.description` | This pawn's ideology requires regular contemplation. Neglecting it erodes their sense of devotion. | 此棋子的文化要求定期沉思。忽视此需求将侵蚀其虔诚感。 |

## DefInjected/PreceptDef

| key | source | translation |
|-----|--------|-------------|
| `Contemplation_Required.label` | required | 必须 |
| `Contemplation_Required.description` | Contemplation is a sacred obligation. Members must contemplate regularly, and the moral guide is expected to lead by example. | 沉思是神圣的义务。成员必须定期沉思，道德向导应以身作则。 |
| `Contemplation_Respected.label` | respected | 受尊重 |
| `Contemplation_Respected.description` | Contemplation is a meaningful practice, and those who contemplate regularly are held in higher regard. | 沉思是有意义的修行，定期沉思者备受尊崇。 |
| `Contemplation_Normal.label` | acceptable | 可接受 |
| `Contemplation_Normal.description` | Contemplation is a personal matter — neither encouraged nor discouraged. | 沉思是个人事务——不予鼓励，也不予阻止。 |
| `Contemplation_Disapproved.label` | disapproved | 不赞成 |
| `Contemplation_Disapproved.description` | Contemplation is seen as weakness or superstition. Members who contemplate are viewed unfavorably. | 沉思被视为软弱或迷信。进行沉思的成员将受到负面评价。 |
| `Contemplation_Forbidden.label` | forbidden | 禁止 |
| `Contemplation_Forbidden.description` | Contemplation is strictly forbidden. Any member caught contemplating will be shunned. | 沉思被严格禁止。任何被发现沉思的成员将遭到排斥。 |

## DefInjected/ThoughtDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ContemplationNeed.stages.0.label` | contemplated regularly | 定期沉思 |
| `EB_ContemplationNeed.stages.0.description` | I've been faithful in my contemplations. It brings me peace. | 我一直忠实地进行沉思，这给我带来了平静。 |
| `EB_ContemplationNeed.stages.1.label` | contemplation neglected | 忽视了沉思 |
| `EB_ContemplationNeed.stages.1.description` | I haven't found time to contemplate. My devotion is slipping. | 我没有找到时间沉思，我的虔诚正在消退。 |
| `EB_ContemplationNeed.stages.2.label` | contemplation severely neglected | 严重忽视了沉思 |
| `EB_ContemplationNeed.stages.2.description` | I've gone far too long without contemplation. I feel spiritually adrift. | 我已经太久没有沉思了，感到精神上漂泊无依。 |
| `EB_WitnessedContemplation_Approved.stages.0.label` | contemplated devoutly | 虔诚地沉思 |
| `EB_WitnessedContemplation_Disapproved.stages.0.label` | engaged in contemplation | 参与了沉思 |
| `EB_WitnessedContemplation_Forbidden.stages.0.label` | defied the ban on contemplation | 违反了沉思禁令 |
| `EB_ReligiousBookDestroyed.stages.0.label` | religious book destroyed | 宗教书籍遭到毁坏 |
| `EB_ReligiousBookDestroyed.stages.0.description` | Our religious book was destroyed. That is absolutely inexcusable. | 我们的宗教书籍遭到毁坏，这绝对无可宽恕。 |
| `EB_WroteSacrilegousBinding.stages.0.label` | defiled a sacred text | 玷污了圣典 |
| `EB_WroteSacrilegousBinding.stages.0.description` | I bound a holy book in animal hide. That was wrong. | 我用兽皮装订了一本圣书，那是错误的。 |
| `EB_ReadingLeatherboundBook.stages.0.label` | reading leather-bound scripture | 阅读皮革装订的经典 |
| `EB_ReadingLeatherboundBook.stages.0.description` | This holy text is bound in animal hide. Holding it feels wrong. | 这本圣典用兽皮装订，握持它令人感到不安。 |
| `EB_GoodDebate.stages.0.label` | good debate | 良好的辩论 |
| `EB_GoodDebate.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. | 我们就信仰进行了一场激烈的辩论，是开放思想的交流。 |
| `EB_BadDebate.stages.0.label` | heretical debate | 异端辩论 |
| `EB_BadDebate.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. | 我不得不驳斥他们的异端信仰，思想多元化是毒药。 |
| `EB_GoodDebateOpinion.stages.0.label` | good debate | 良好的辩论 |
| `EB_GoodDebateOpinion.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. | 我们就信仰进行了一场激烈的辩论，是开放思想的交流。 |
| `EB_BadDebateOpinion.stages.0.label` | heretical debate | 异端辩论 |
| `EB_BadDebateOpinion.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. | 我不得不驳斥他们的异端信仰，思想多元化是毒药。 |
| `EB_ProselytizerDebated.stages.0.label` | spread the word | 传播信仰 |
| `EB_ProselytizerDebated.stages.0.description` | I argued for the truth of my faith. Whatever the outcome, the attempt itself was a righteous act. | 我为信仰的真理而辩论。无论结果如何，此举本身便是正义之举。 |
| `EB_ProselytizerConverted.stages.0.label` | brought a soul to the faith | 引领灵魂入信 |
| `EB_ProselytizerConverted.stages.0.description` | I brought someone into the light of our faith. There is no greater calling. | 我将某人引领到我们信仰的光明之中，没有比这更崇高的使命了。 |
| `EB_ProselytizerFailedConversion.stages.0.label` | failed to convert | 教化失败 |
| `EB_ProselytizerFailedConversion.stages.0.description` | I tried to bring someone to the faith and failed. They remain in their ignorance. | 我试图引领某人入信，但失败了，他们仍沉浸在无知之中。 |
| `EB_ApostacyDebated.stages.0.label` | faith challenged | 信仰受到挑战 |
| `EB_ApostacyDebated.stages.0.description` | I had to defend the truth of my faith against a challenger. The very fact they dared question it is an insult. | 我不得不对挑战者捍卫信仰的真理，他们胆敢质疑本身便是一种侮辱。 |
| `EB_HereticCoBeliever.stages.0.label` | heretic | 异端 |
| `EB_HereticCoBeliever.stages.0.description` | They claim to share my faith, yet they stray from its teachings. | 他们声称与我信仰相同，却背离了它的教诲。 |
| `EB_CognitiveDissonance.stages.0.label` | cognitive dissonance | 认知失调 |
| `EB_CognitiveDissonance.stages.0.description` | I shouldn't be participating in other ideoligion's practices. | 我不应该参与其他文化的仪式实践。 |
| `EB_FaithReaffirmed.stages.0.label` | faith reaffirmed | 信仰得到重申 |
| `EB_FaithReaffirmed.stages.0.description` | Seeing another tradition's way of doing things reminds me why I value my own path. | 看到另一传统的处事方式，让我想起了为何我珍视自己的道路。 |
| `EB_LowCertaintyCoBeliever.stages.0.label` | wavering co-believer | 动摇的同信徒 |
| `EB_LowCertaintyCoBeliever.stages.1.label` | faithless co-believer | 无信的同信徒 |
| `EB_LowCertaintyCoBeliever.stages.2.label` | apostate-hearted co-believer | 心怀叛教的同信徒 |

## DefInjected/RitualAttachableOutcomeEffectDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BeliefReinforcement.label` | belief reinforcement | 信仰强化 |
| `EB_BeliefReinforcement.effectDesc` | participants' convictions will be reinforced toward orthodoxy. | 参与者的信念将被强化，趋向正统。 |
| `EB_BeliefReinforcement.letterInfoText` | The ritual deepened the participants' convictions. | 仪式加深了参与者的信念。 |
