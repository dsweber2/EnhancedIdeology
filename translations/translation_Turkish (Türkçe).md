<!-- EnhancedIdeology Translation Template: English → Turkish (Türkçe) -->
<!-- Author: claude -->
<!-- Pipes in text: use \| -->

## Keyed/Books.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.BookReadingBenefit` | {IDEO} - {1} conviction shift/qd | {IDEO} - {1} inanç değişimi/çeyrek |
| `EnhancedIdeology.BookReadingReport` | {REPORT} (learning {IDEO}: {RATE}/hr) | {REPORT} ({IDEO} öğreniyor: {RATE}/sa) |
| `EnhancedIdeology.BookBeliefsHeader` | Beliefs advocated | Savunulan inançlar |
| `EnhancedIdeology.BookWrittenBy` | Written by {AUTHOR} | Yazar: {AUTHOR} |
| `EnhancedIdeology.ShiftRatePerQuadrum` | {0}/qd | {0}/çeyrek |
| `EnhancedIdeology.LetterReligiousBookDestroyedLabel` | Religious book destroyed | Dini kitap yok edildi |
| `EnhancedIdeology.LetterReligiousBookDestroyedText` | {BOOK}, an important religious book for {IDEO}, has been destroyed. Followers of {IDEO} won't be happy about it. | {IDEO} için önemli bir dini kitap olan {BOOK} yok edildi. {IDEO} mensupları bundan memnun olmayacak. |
| `EnhancedIdeology.DestroyBookByBurningItUpsetIdeo` | Destroy {BOOK} by burning it. This will upset {IDEO_memberNamePlural} of {IDEO}. | {BOOK}'u yakarak yok et. Bu, {IDEO} mensupları olan {IDEO_memberNamePlural}'ı rahatsız edecek. |
| `EnhancedIdeology.DestroyBookByBurningIt` | Destroy {BOOK} by burning it. | {BOOK}'u yakarak yok et. |
| `EnhancedIdeology.NoColonistCanDestroy` | No colonist can destroy {BOOK}. | Hiçbir kolonici {BOOK}'u yok edemez. |
| `EnhancedIdeology.ConfirmDestroyBookByBurningItUpsetIdeo` | Are you sure you want to make {PAWN} burn {BOOK}? Doing so will greatly upset all {IDEO_memberNamePlural} of {IDEO}. | {PAWN}'ı {BOOK}'u yakmaya göndermek istediğinizden emin misiniz? Bu, {IDEO}'nun tüm mensuplarını ({IDEO_memberNamePlural}) derinden rahatsız edecek. |
| `EnhancedIdeology.ConfirmDestroyBookByBurningIt` | Are you sure you want to make {PAWN} burn {BOOK}? | {PAWN}'ı {BOOK}'u yakmaya göndermek istediğinizden emin misiniz? |
| `EnhancedIdeology.BookBurningSuccess` | {PAWN} has destroyed {BOOK}. This has greatly upset {IDEO_memberNamePlural} of {IDEO}. | {PAWN}, {BOOK}'u yok etti. Bu, {IDEO}'nun mensuplarını ({IDEO_memberNamePlural}) derinden rahatsız etti. |

## Keyed/Contemplation.xml

| key | source | translation |
|-----|--------|-------------|
| `EB_NoPewToPrayIn` | {PAWN_nameDef} couldn't find a ritual seat to contemplate in for {IDEO_name}. | {PAWN_nameDef}, {IDEO_name} için tefekkür edecek ritüel koltuğu bulamadı. |
| `EB_ContemplationRoomDisrespected` | {PAWN_nameDef}'s {IDEO_name} contemplation room is disrespected. | {PAWN_nameDef}'in {IDEO_name} tefekkür odası saygısızlığa uğruyor. |
| `EB_ContemplationActivityReport` | contemplating (gain: {0}/hr) | tefekkür ediyor (kazanım: {0}/sa) |
| `EB_ContemplationSiteStatLabel` | Contemplation gain | Tefekkür kazanımı |
| `EB_ContemplationSiteStatReport` | Conviction reinforcement rate per hour during contemplation. Shown for the selected pawn, or as a base multiplier when no pawn is selected. Scales with room impressiveness and the pawn's current conviction strength. Additional +10% per fellow believer in the room. | Tefekkür sırasında saatte inanç pekiştirme oranı. Seçili karakter için gösterilir; karakter seçili değilse temel çarpan olarak gösterilir. Odanın etkileyiciliğine ve karakterin mevcut inanç gücüne göre ölçeklenir. Odadaki her din kardeşi için ek +%10. |
| `EB_ContemplationSiteInspect` | Contemplation gain: {0} | Tefekkür kazanımı: {0} |

## Keyed/Convert.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Convert.CertaintyKnock` | Temporary certainty reduction: {0} | Geçici iman azalması: {0} |
| `EnhancedIdeology.Convert.SuccessChance` | Chance to win the debate: {0} | Tartışmayı kazanma ihtimali: {0} |
| `EnhancedIdeology.Convert.ConversionChance` | Chance to convert if you win: {0} | Kazanırsanız din değiştirme ihtimali: {0} |
| `EnhancedIdeology.Convert.TargetBeliefs` | Target beliefs (a random 1-{0} of): | Hedef inançlar (rastgele 1-{0} tanesi): |
| `EnhancedIdeology.Convert.NoOpposition` | They oppose nothing your faith preaches - there is nothing to convert. | İnancınızın öğrettiklerine karşı çıkan hiçbir şeyleri yok — dönüştürecek bir şey bulunmuyor. |
| `EnhancedIdeology.Convert.Factors` | Factors (you vs. them): | Etkenler (siz - karşı taraf): |
| `EnhancedIdeology.Convert.Factor.ConversionPower` | Conversion power: {0} vs {1} | Dönüştürme gücü: {0} - {1} |
| `EnhancedIdeology.Convert.Factor.Intellectual` | Intellectual debate: {0} vs {1} | Entelektüel tartışma: {0} - {1} |
| `EnhancedIdeology.Convert.Factor.Social` | Social impact: {0} vs {1} | Sosyal etki: {0} - {1} |

## Keyed/IdeoChange.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.LetterLabelIdeoChange` | Ideoligion change | İdeodin değişikliği |
| `EnhancedIdeology.IdeoChange.Drift` | {PAWN_labelShort}'s doubts about {OLDIDEO_name} have grown too strong. {PAWN_pronoun} now follows {NEWIDEO_name}. | {PAWN_labelShort} adlı kişinin {OLDIDEO_name} hakkındaki şüpheleri fazla güçlendi. Artık {NEWIDEO_name} ideodinini izliyor. |
| `EnhancedIdeology.IdeoChange.Crisis` | {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | {PAWN_labelShort}, {OLDIDEO_name} ideodinini bıraktı ve artık {NEWIDEO_name} ideodinini izliyor. |
| `EnhancedIdeology.IdeoChange.Ritual` | The conversion ritual worked: {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | İhtidâ ritüeli işe yaradı: {PAWN_labelShort}, {OLDIDEO_name} ideodinini bıraktı ve artık {NEWIDEO_name} ideodinini izliyor. |
| `EnhancedIdeology.IdeoChange.BookDestroyed` | Shaken by the destruction of {BOOK_label}, {PAWN_labelShort} has abandoned {OLDIDEO_name} and now follows {NEWIDEO_name}. | {BOOK_label} yok edilince sarsılan {PAWN_labelShort}, {OLDIDEO_name} ideodinini bıraktı ve artık {NEWIDEO_name} ideodinini izliyor. |

## Keyed/Interaction_IdeologicalDebate.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.IdeologicalDebateOutcomeSocialFight` | {PAWN1_labelShort} tried to debate ideological views with {PAWN2_labelShort}. This led to a social fight! | {PAWN1_labelShort}, {PAWN2_labelShort} ile ideolojik görüşler üzerine tartışmaya çalıştı. Bu sosyal bir kavgaya yol açtı! |
| `EnhancedIdeology.LetterLabelIdeologicalDebateConversion` | Ideological conversion | İdeolojik ihtidâ |
| `EnhancedIdeology.LetterIdeologicalDebateConversionText` | After debating {ISSUE_label}, {CONVINCER_labelShort} convinced {CONVINCED_labelShort} to abandon {OLDIDEO_name} and embrace {NEWIDEO_name}. | {ISSUE_label} üzerine tartışmanın ardından {CONVINCER_labelShort}, {CONVINCED_labelShort}'ı {OLDIDEO_name}'i terk edip {NEWIDEO_name}'i benimsemeye ikna etti. |
| `EnhancedIdeology.DebateLog.AboutMeme` | [INITIATOR_nameDef] debated [RECIPIENT_nameDef] about the meme [TOPIC_label]. | [INITIATOR_nameDef], [RECIPIENT_nameDef] ile [TOPIC_label] ilkesi üzerine tartıştı. |
| `EnhancedIdeology.DebateLog.AboutPrecept` | [INITIATOR_nameDef] debated [TOPIC_label] with [RECIPIENT_nameDef]. | [INITIATOR_nameDef], [RECIPIENT_nameDef] ile [TOPIC_label] öğretisi üzerine tartıştı. |
| `EnhancedIdeology.DebateLog.Generic` | [INITIATOR_nameDef] debated with [RECIPIENT_nameDef]. | [INITIATOR_nameDef], [RECIPIENT_nameDef] ile tartıştı. |
| `EnhancedIdeology.DebateSent.InitiatorMoved` | [INITIATOR_nameDef] moved [RECIPIENT_nameDef] towards stance "[WINNING_STANCE_label]". | [INITIATOR_nameDef], [RECIPIENT_nameDef]'ı "[WINNING_STANCE_label]" tutumuna doğru yöneltti. |
| `EnhancedIdeology.DebateSent.RecipientMoved` | [RECIPIENT_nameDef] moved [INITIATOR_nameDef] towards stance "[WINNING_STANCE_label]". | [RECIPIENT_nameDef], [INITIATOR_nameDef]'ı "[WINNING_STANCE_label]" tutumuna doğru yöneltti. |
| `EnhancedIdeology.DebateSent.WinnerPersuasive` | [WINNER_nameDef] proved more persuasive. | [WINNER_nameDef] daha ikna edici olduğunu kanıtladı. |
| `EnhancedIdeology.DebateSent.Draw` | Neither changed their view. | Hiçbiri görüşünü değiştirmedi. |
| `EnhancedIdeology.JobReport_Debating` | Debating {0} | {0} ile tartışıyor |
| `EnhancedIdeology.DraftDisabled_HeldInDebate` | Held in debate by {0} | {0} tarafından tartışmada tutuluyor |
| `EnhancedIdeology.CrisisLog.Wander` | [INITIATOR_nameDef] experienced a crisis of faith. | [INITIATOR_nameDef] bir iman krizi yaşadı. |
| `EnhancedIdeology.CrisisLog.MoodBreak` | [INITIATOR_nameDef]'s crisis of faith compounded [INITIATOR_possessive] misery. | [INITIATOR_nameDef]'in iman krizi [INITIATOR_possessive] ıstırabını daha da artırdı. |

## Keyed/Reassure.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.Reassure.CertaintyGain` | Certainty gain on win: +{0} | Kazanıldığında iman kazanımı: +{0} |
| `EnhancedIdeology.Reassure.SuccessChance` | Chance to win the debate: {0} | Tartışmayı kazanma ihtimali: {0} |
| `EnhancedIdeology.Reassure.SelfTarget` | Self-reassurance: guaranteed success | Kendi kendini güçlendirme: kesin başarı |
| `EnhancedIdeology.Reassure.TargetBeliefs` | Beliefs to reinforce (a random 1-{0} of): | Pekiştirilecek inançlar (rastgele 1-{0} tanesi): |
| `EnhancedIdeology.Reassure.NoHeterodoxy` | Their beliefs are already orthodox - there is nothing to reinforce. | İnançları zaten ortodoks — pekiştirilecek bir şey yok. |
| `EnhancedIdeology.Reassure.FailMessage` | {0} failed to reassure {1}. | {0}, {1}'i güçlendirmeyi başaramadı. |

## Keyed/Settings.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TranslationCredit` | Translation: dsweber2 | Çeviri: claude |
| `EnhancedIdeology.Section.Ideoligion` | Ideology | İdeoloji |
| `EnhancedIdeology.Section.Precept` | Precept | Öğreti |
| `EnhancedIdeology.Section.Compat` | Compatibility | Uyumluluk |
| `EnhancedIdeology.Section.Interface` | Interface | Arayüz |
| `EnhancedIdeology.Section.Debug` | Debug | Hata Ayıklama |
| `EnhancedIdeology.SubSection.Belief` | Personal Certainty dynamics | Kişisel iman dinamikleri |
| `EnhancedIdeology.SubSection.Conversion` | Conversion effects | İhtidâ etkileri |
| `EnhancedIdeology.CertaintyDriftRate` | Certainty drift rate: {0}/day | İman kayma hızı: {0}/gün |
| `EnhancedIdeology.CertaintyDriftRate.Tip` | How fast a pawn's certainty moves toward its target each day. Higher = faith reacts faster to circumstances. Makes for more dynamic beliefs. | Bir karakterin imanının her gün hedefe ne kadar hızlı yaklaştığı. Yüksek değer = iman koşullara daha hızlı tepki verir. İnançları daha dinamik kılar. |
| `EnhancedIdeology.RelationalMaxRange` | Relational influence: ±{0} | İlişkisel etki: ±{0} |
| `EnhancedIdeology.RelationalMaxRange.Tip` | The most that a pawn's opinion of their co-religionists can raise or lower their target certainty. | Bir karakterin din kardeşlerine dair görüşünün hedef imanı ne kadar artırabileceği ya da düşürebileceğinin üst sınırı. |
| `EnhancedIdeology.PracticeMaxRange` | Practice influence: ±{0} | İbadet etkisi: ±{0} |
| `EnhancedIdeology.PracticeMaxRange.Tip` | The most that precept moods (from rituals, veneration, taboos, etc) can raise or lower target certainty. | Öğreti ruh hallerinin (ritüeller, saygı, yasaklar vb.) hedef imanı ne kadar artırabileceği ya da düşürebileceğinin üst sınırı. |
| `EnhancedIdeology.CrisisThreshold` | Crisis of faith threshold: {0} | İman krizi eşiği: {0} |
| `EnhancedIdeology.CrisisThreshold.Tip` | When a pawn's certainty falls below this, they may have a crisis-of-faith breakdown. Higher = more crises. | Bir karakterin imanı bunun altına düştüğünde iman krizi yaşayabilir. Yüksek değer = daha fazla kriz. |
| `EnhancedIdeology.BookWriteMinCertainty` | Religious book writing threshold: {0} | Dini kitap yazma eşiği: {0} |
| `EnhancedIdeology.BookWriteMinCertainty.Tip` | The minimum certainty a pawn needs to write a religious book. | Bir karakterin dini kitap yazabilmesi için gereken en düşük iman. |
| `EnhancedIdeology.ConversionPace` | Conversion pace: {0} | İhtidâ hızı: {0} |
| `EnhancedIdeology.ConversionPace.Tip` | How quickly pawns abandon a poorly-fitting faith on their own, relative to default. Higher = spontaneous conversions are more likely. | Karakterlerin uymayan bir inancı kendi kendine ne kadar hızlı terk ettiği, varsayılana göre. Yüksek değer = kendiliğinden ihtidâlar daha olası. |
| `EnhancedIdeology.ConversionCertaintyKnock` | Conversion attempt Certainty loss: {0} | İhtidâ girişiminde iman kaybı: {0} |
| `EnhancedIdeology.ConversionCertaintyKnock.Tip` | During a conversion attempt, if it's successful but doesn't immediately flip the pawn, multiply by this. 0.8x = an 80%-certain pawn drops to 64%. Lower = conversion attempts more impactful. Conversion rituals apply this twice per outcome step on success, and its inverse once per step on failure. | Bir ihtidâ girişimi başarılı olup karakteri hemen döndüremediğinde, karakterin imanı bununla çarpılır. 0.8x = %80 imanlı karakter %64'e düşer. Düşük değer = ihtidâ girişimleri daha etkili. İhtidâ ritüelleri başarıda her sonuç kademesi için bunu iki kez, başarısızlıkta ise her kademe için tersini bir kez uygular. |
| `EnhancedIdeology.ConversionReach` | Conversion reach | İhtidâ menzili |
| `EnhancedIdeology.ConversionReach.Tip` | Which ideoligions a pawn can drift into on their own, or turn to in a crisis of faith. | Bir karakterin kendiliğinden geçebileceği ya da iman krizinde yöneleceği ideodinler. |
| `EnhancedIdeology.ConversionReach.Global` | Global | Küresel |
| `EnhancedIdeology.ConversionReach.Global.Tip` | Every ideoligion in the world is a possible target. | Dünyadaki her ideodin olası bir hedeftir. |
| `EnhancedIdeology.ConversionReach.Exposure` | Exposure | Temas |
| `EnhancedIdeology.ConversionReach.Exposure.Tip` | An ideoligion is a possible target if the colony has had enough contact in the past year: visitors, traders and guests, caravan visits, quests, and comms calls all contribute. Allied factions and map non-hostile pawns always count. | Koloni geçen yıl bir ideodinle yeterince temas ettiyse o ideodin olası bir hedeftir: ziyaretçiler, tüccarlar ve misafirler, kervan ziyaretleri, görevler ve telsiz görüşmeleri katkıda bulunur. Müttefik fraksiyonlar ve haritadaki düşman olmayan kişiler her zaman sayılır. |
| `EnhancedIdeology.ConversionReach.Local` | Local only | Yalnızca yerel |
| `EnhancedIdeology.ConversionReach.Local.Tip` | An ideoligion is a possible target only if held by a non-hostile pawn on the same map or caravan. | Bir ideodin, yalnızca aynı haritada veya kervanda düşman olmayan bir kişi ona bağlıysa olası bir hedeftir. |
| `EnhancedIdeology.ConvictionDecayRate` | Conviction decay: {0}/quadrum | İnanç bozunması: {0}/çeyrek |
| `EnhancedIdeology.ConvictionDecayRate.Tip` | How much conviction strength precepts lose per quadrum. Precepts linked to a trait drift toward the trait's stance instead. Note that 100% conviction is at a precept average of 20, max is 50. Higher = stronger need for reinforcing beliefs. | Öğretilerin her çeyrekte ne kadar inanç gücü kaybedeceği. Bir kişisel özelliğe bağlı öğretiler bunun yerine o özelliğin tutumuna doğru kayar. %100 inancın öğreti ortalaması 20 olduğunu, maksimumun 50 olduğunu unutmayın. Yüksek değer = inançları pekiştirme ihtiyacı daha güçlü. |
| `EnhancedIdeology.PreceptOppositionScale` | Opposite-stance opposition: {0} | Karşıt tutum muhalefeti: {0} |
| `EnhancedIdeology.PreceptOppositionScale.Tip` | How strongly a pawn opposes the stance at the opposite extreme of an issue, as a fraction of their conviction. At 100%, a pawn with Cannibalism: Disapproved 12 has opinion -12 of Cannibalism: Required (ravenous). 0% = indifferent to opposing stances; 100% = equal and opposite to their support for their own at the furthest extreme precept. | Bir karakterin bir konudaki tam karşıt tutuma ne kadar güçlü muhalefet ettiği, inancının bir kesri olarak. %100'de, Yamyamlık: Onaylanmamış 12 olan bir karakter, Yamyamlık: Zorunlu (aç gözlü) hakkında -12 görüşe sahip olur. %0 = karşıt tutumlara kayıtsız; %100 = en uç karşıt öğretteki kendi desteğiyle eşit ve zıt. |
| `EnhancedIdeology.ConversionStancePull` | Conversion strength: {0} | İhtidâ gücü: {0} |
| `EnhancedIdeology.ConversionStancePull.Tip` | How much harder a successful conversion attempt (a moral guide's directed action) pushes a pawn's beliefs than an ordinary conversion attempt. Higher = faster conversions. | Başarılı bir ihtidâ girişiminin (ahlak rehberinin yönlendirilmiş eylemi) bir karakterin inançlarını olağan bir girişimden ne kadar daha güçlü ittiği. Yüksek değer = daha hızlı ihtidâlar. |
| `EnhancedIdeology.DebateConvictionChange` | Debate conviction change: {0} | Tartışma inanç değişimi: {0} |
| `EnhancedIdeology.DebateConvictionChange.Tip` | How far a single won argument moves belief on the issue, relative to default. Shifts both the precept and the conviction in that precept simultaneously. Higher = each won debate persuades more. Leads to faster conversions. | Kazanılan tek bir tartışmanın konudaki inancı varsayılana göre ne kadar hareket ettirdiği. Hem öğretiyi hem de o öğretideki inancı aynı anda değiştirir. Yüksek değer = her kazanılan tartışma daha çok ikna eder. Daha hızlı ihtidâlara yol açar. |
| `EnhancedIdeology.ConversionOpinionMultiplier` | Friendship bonus (conversion): {0} | Dostluk bonusu (ihtidâ): {0} |
| `EnhancedIdeology.ConversionOpinionMultiplier.Tip` | How much a pawn's opinion of someone trying to change their precept amplifies the effect. At 1x and opinion +100, both the certainty knock and the belief pull are doubled. At 0x, opinion has no effect. Not used when Peer Pressure is installed — that mod's own multiplier setting takes over instead. | Bir karakterin öğretisini değiştirmeye çalışan birine olan görüşünün etkiyi ne kadar artırdığı. 1x ve +100 görüşte, hem iman kaybı hem de inanç çekimi ikiye katlanır. 0x'te görüşün hiçbir etkisi yoktur. Peer Pressure yüklü olduğunda kullanılmaz — bunun yerine o modun kendi çarpan ayarı devreye girer. |
| `EnhancedIdeology.SaveCompatMinCertainty` | Save-load minimum certainty: {0} | Kayıt-yükleme minimum imanı: {0} |
| `EnhancedIdeology.SaveCompatMinCertainty.Tip` | When loading a vanilla or pre-mod save, pawns whose certainty is below this have their beliefs seeded to at least this target instead of zero. Prevents a pawn with 0% certainty from being left with no convictions whatsoever. | Vanilla veya mod öncesi bir kayıt yüklendiğinde, imanı bunun altındaki karakterlerin inançları sıfır yerine en az bu hedefe tohumlanır. %0 imanlı bir karakterin hiç inanç olmadan kalmasını önler. |
| `EnhancedIdeology.ShowOpinionTab` | Show Ideology tab | İdeoloji sekmesini göster |
| `EnhancedIdeology.ShowOpinionTab.Tip` | Show the Ideology tab on pawns and caravans. When off, the Social tab gets an Ideology button instead, which opens the same view in a window that follows the selected pawn. | Karakterlerde ve kervanlarda İdeoloji sekmesini gösterir. Kapalıyken Sosyal sekmesine, aynı görünümü seçili karakteri takip eden bir pencerede açan bir İdeoloji düğmesi eklenir. |
| `EnhancedIdeology.IdeoChangeNotification` | Ideoligion change notifications: | İdeodin değişikliği bildirimleri: |
| `EnhancedIdeology.IdeoChangeNotification.Tip` | How you are told when a colonist, prisoner or slave changes ideoligion. Rituals, speeches, the convert ability and mental breaks still mention conversions in their own letters and messages. | Bir kolonici, mahkûm veya köle ideodin değiştirdiğinde bildirim şekli. Ritüeller, konuşmalar, ihtidâ yeteneği ve zihinsel çöküşler ihtidâlardan kendi mektup ve mesajlarında bahsetmeye devam eder. |
| `EnhancedIdeology.IdeoChangeNotification.Letter` | Letter | Mektup |
| `EnhancedIdeology.IdeoChangeNotification.Message` | Message | Mesaj |
| `EnhancedIdeology.IdeoChangeNotification.Off` | Off | Kapalı |
| `EnhancedIdeology.DebugInteractionWorkers` | DEV: Debug Interaction Workers | GEL: Etkileşim İşçilerini Hata Ayıkla |
| `EnhancedIdeology.DebugInteractionWorkers.Tip` | Enables debug logging for interaction workers when dev mode is active. I suggest you leave this off unless debugging Enhanced Ideology specifically. | Geliştirici modu etkinken etkileşim işçileri için hata ayıklama günlüğünü etkinleştirir. Özellikle Enhanced Ideology hata ayıklamıyorsanız kapalı bırakmanızı öneririm. |

## Keyed/TabOpinion.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.TabOpinion` | Ideology | İdeoloji |
| `EnhancedIdeology.OpenOpinionCard` | Ideology... | İdeoloji... |
| `EnhancedIdeology.IdeologyOpinions` | Ideology Opinions | İdeoloji Görüşleri |
| `EnhancedIdeology.ColIssue` | Issue | Konu |
| `EnhancedIdeology.ColStance` | Stance | Tutum |
| `EnhancedIdeology.ColStrength` | Strength | Güç |
| `EnhancedIdeology.StanceDontCare` | Don't care | Umursamıyor |
| `EnhancedIdeology.StanceTooltip` | On the issue of {1}, {PAWN_nameDef} has the stance {2} with conviction {3}. {IDEO_name} preaches {5}; {PAWN_nameDef}'s opinion of that stance: {6}. | {1} konusunda {PAWN_nameDef}, {3} inançla {2} tutumunu benimsiyor. {IDEO_name}, {5}'i öğütlüyor; {PAWN_nameDef}'in bu tutuma dair görüşü: {6}. |
| `EnhancedIdeology.StanceChangedRung` | Since yesterday, {PAWN_nameDef}'s stance has moved from {1} to {2}. | Dünden beri {PAWN_nameDef}'in tutumu {1} konumundan {2} konumuna geçti. |
| `EnhancedIdeology.StanceChangedStrength` | Since yesterday, {PAWN_nameDef}'s conviction has gone from {1} to {2}. | Dünden beri {PAWN_nameDef}'in inancı {1} değerinden {2} değerine değişti. |
| `EnhancedIdeology.TraitFavors` | {PAWN_nameDef}'s trait {1} favors {2}, drawing {PAWN_objective} toward it. | {PAWN_nameDef} kişisinin {1} özelliği şunu destekler ve onu bu yöne çeker: {2}. |
| `EnhancedIdeology.TraitOpposes` | {PAWN_nameDef}'s trait {1} opposes {2}, pushing {PAWN_objective} away from it. | {PAWN_nameDef} kişisinin {1} özelliği şuna karşıdır ve onu bundan uzaklaştırır: {2}. |
| `EnhancedIdeology.TraitMemeApproves` | {PAWN_nameDef}'s trait {1} approves of the {2} meme, drawing {PAWN_objective} toward {3}. | {PAWN_nameDef} kişisinin {1} özelliği {2} ilkesini onaylar ve onu şu tutuma çeker: {3}. |
| `EnhancedIdeology.TraitMemeDisapproves` | {PAWN_nameDef}'s trait {1} disapproves of the {2} meme, pushing {PAWN_objective} away from {3}. | {PAWN_nameDef} kişisinin {1} özelliği {2} ilkesini onaylamaz ve onu şu tutumdan uzaklaştırır: {3}. |
| `EnhancedIdeology.PawnOpinionTooltip` | {PAWN_nameDef}'s opinion of {IDEO_name}: {2} | {PAWN_nameDef}'in {IDEO_name} hakkındaki görüşü: {2} |
| `EnhancedIdeology.PawnOptionToolTip.FromMemesAndPrecepts` | From memes and precepts: {0} | İlkeler ve öğretilerden: {0} |
| `EnhancedIdeology.PawnOptionToolTip.FromPersonalBeliefs` | From personal beliefs: {0} | Kişisel inançlardan: {0} |
| `EnhancedIdeology.PawnOptionToolTip.FromInterpersonalRelationships` | From interpersonal relationships: {0} | Kişilerarası ilişkilerden: {0} |
| `EnhancedIdeology.Unreachable.NoContact` | Too little contact with this ideoligion in the past year to convert to it (contact {0}, needs more than {1}). | Geçen yıl bu ideodinle ihtidâ için çok az temas oldu (temas {0}, {1} değerinden fazlası gerekir). |
| `EnhancedIdeology.Unreachable.NotLocal` | Nobody nearby holds this ideoligion, so it is not a conversion target. | Yakınlarda bu ideodine bağlı kimse yok, bu yüzden ihtidâ hedefi değil. |

## Keyed/TabSocial.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.PawnCertaintyTooltip` | {PAWN_nameDef}'s certainty in {IDEO_name}: {2} | {PAWN_nameDef}'in {IDEO_name}'deki imanı: {2} |
| `EnhancedIdeology.CertaintyTarget` | Target certainty: {0} | Hedef iman: {0} |
| `EnhancedIdeology.CertainChangePerDay` | Drifting toward it at {0}/day | Güne {0} hızıyla yaklaşıyor |
| `EnhancedIdeology.CertaintyBandStructural` | Structural (beliefs & nature): {0} | Yapısal (inançlar ve doğa): {0} |
| `EnhancedIdeology.CertaintyBandRelational` | Congregation: {0} | Cemaat: {0} |
| `EnhancedIdeology.CertaintyBandPractice` | Practice (recent rites): {0} | İbadet (son ritüeller): {0} |
| `EnhancedIdeology.CouplingPenalty` | Opposed practices | Çelişkili ibadetler |
| `EnhancedIdeology.DietGeneAntiMeat` | Obligate herbivore | Zorunlu otçul |
| `EnhancedIdeology.DietGeneProMeat` | Obligate carnivore | Zorunlu etçil |
| `EnhancedIdeology.XenotypePreferred` | Preferred xenotype | Tercih edilen xenotip |
| `EnhancedIdeology.XenotypeDisapproved` | Disapproved xenotype | Onaylanmayan xenotip |

## Keyed/Work_CompleteReligiousBook.xml

| key | source | translation |
|-----|--------|-------------|
| `EnhancedIdeology.InsufficientCertaintyToWrite` | Certainty must be above {0} to write religious texts. | Dini metin yazmak için iman {0} değerinin üzerinde olmalıdır. |

## DefInjected/RecipeDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) | sayfalar (Tekstil, Deri veya Ahşap, yün yok) |
| `EB_WriteIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) | kapak (Deri veya Metal) |
| `EB_WriteIllustratedIdeobook.ingredients.0.filter.customSummary` | pages (Textile, Leather, or wood, no wool) | sayfalar (Tekstil, Deri veya Ahşap, yün yok) |
| `EB_WriteIllustratedIdeobook.ingredients.1.filter.customSummary` | cover (Leather or Metal) | kapak (Deri veya Metal) |
| `EB_WriteIllustratedIdeobook.ingredients.2.filter.customSummary` | precious materials | değerli malzemeler |
| `EB_WriteIdeobook.label` | write religious book | dini kitap yaz |
| `EB_WriteIdeobook.description` | Write a religious book detailing your ideology's beliefs. Requires high certainty in one's ideoligion. | İdeolojinizin inançlarını anlatan bir dini kitap yazın. İdeodine yüksek iman gerektirir. |
| `EB_WriteIdeobook.jobString` | writing a religious book. | dini kitap yazıyor. |
| `EB_WriteIllustratedIdeobook.label` | write illustrated religious book | resimli dini kitap yaz |
| `EB_WriteIllustratedIdeobook.description` | Write an illuminated religious book adorned with jems and inks. The quality of materials increases the devotional aspects of reading it. Requires high certainty in one's ideoligion. | Mücevherler ve mürekkeple süslenmiş aydınlatılmış bir dini kitap yazın. Malzeme kalitesi okuma deneyiminin ibadet boyutunu artırır. İdeodine yüksek iman gerektirir. |
| `EB_WriteIllustratedIdeobook.jobString` | illustrating religious book. | dini kitabı resimlendiriyor. |

## DefInjected/ThingDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Ideobook.label` | religious book | dini kitap |
| `EB_Ideobook.description` | A book containing fictional or true stories for the pleasure and edification of the reader. | Okuyucunun zevki ve eğitimi için kurgusal veya gerçek hikayeler içeren bir kitap. |
| `EB_UnfinishedDeskIdeobook.label` | unfinished religious book | tamamlanmamış dini kitap |
| `EB_UnfinishedDeskIdeobook.description` | An unfinished religious book being written at the writing desk. | Yazı masasında yazılmakta olan tamamlanmamış bir dini kitap. |
| `EB_WritingDesk.label` | writing desk | yazı masası |
| `EB_WritingDesk.description` | A desk for composing ideological texts. Only colonists with deep conviction in their beliefs can write at it. | İdeolojik metinler yazmak için bir masa. Yalnızca inançlarına derin imanla bağlı koloniciler burada yazabilir. |

## DefInjected/HistoryEventDef

| key | source | translation |
|-----|--------|-------------|
| `EB_DestroyedReligiousBook.label` | destroyed religious book | dini kitap yok edildi |
| `EB_BookDestroyed.label` | religious book was destroyed | dini kitap yok edildi |
| `EB_Contemplated.label` | contemplated | tefekkür etti |

## DefInjected/HediffDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BrainwipeRecovery.label` | belief reformation | inanç yeniden yapılanması |
| `EB_BrainwipeRecovery.description` | This person's beliefs were shattered by a psychic brainwipe. Their convictions are weak and unfocused, leaving them unusually open to ideological influence. | Bu kişinin inançları psişik bir beyin silme işlemiyle parçalandı. İnançları zayıf ve odaksız olup onu ideolojik etkiye olağandışı ölçüde açık bırakıyor. |

## DefInjected/InspirationDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ReligiousEnlightenment.label` | religious enlightenment | dini aydınlanma |
| `EB_ReligiousEnlightenment.beginLetter` | [PAWN_pronoun] feels a moment of divine clarity and is compelled to write a religious text. | [PAWN_pronoun] ilahi bir açıklık anı hissediyor ve dini bir metin yazmaya yöneldiğini hissediyor. |
| `EB_ReligiousEnlightenment.baseInspectLine` | Inspired: Religious enlightenment | İlhamlı: Dini aydınlanma |
| `EB_ReligiousEnlightenment.endMessage` | [PAWN_nameDef]'s moment of religious enlightenment has passed. | [PAWN_nameDef]'in dini aydınlanma anı geçti. |

## DefInjected/InteractionDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ConversionLog.label` | conversion | ihtidâ |
| `EB_ConversionLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] converted to a new faith. | r_logentry->[INITIATOR_nameDef] yeni bir dine geçti. |
| `EB_CrisisOfFaithLog.label` | crisis of faith | iman krizi |
| `EB_CrisisOfFaithLog.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] experienced a crisis of faith. | r_logentry->[INITIATOR_nameDef] bir iman krizi yaşadı. |
| `EB_IdeologicalDebateMeme.label` | ideological debate over memes | ilkeler üzerine ideolojik tartışma |
| `EB_IdeologicalDebateMeme.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated memes. | r_logentry->[INITIATOR_nameDef] ve [RECIPIENT_nameDef] ilkeler üzerine tartıştı. |
| `EB_IdeologicalDebatePrecept.label` | ideological debate over precepts | öğretiler üzerine ideolojik tartışma |
| `EB_IdeologicalDebatePrecept.logRulesInitiator.rulesStrings.0` | r_logentry->[INITIATOR_nameDef] and [RECIPIENT_nameDef] debated beliefs. | r_logentry->[INITIATOR_nameDef] ve [RECIPIENT_nameDef] inançlar üzerine tartıştı. |

## DefInjected/RulePackDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Sentence_DebateWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] won the debate. | sent->[INITIATOR_nameDef] tartışmayı kazandı. |
| `EB_Sentence_InitiatorWon.rulePack.rulesStrings.0` | sent->[INITIATOR_nameDef] proved more persuasive. | sent->[INITIATOR_nameDef] daha ikna edici olduğunu kanıtladı. |
| `EB_Sentence_RecipientWon.rulePack.rulesStrings.0` | sent->[RECIPIENT_nameDef] proved more persuasive. | sent->[RECIPIENT_nameDef] daha ikna edici olduğunu kanıtladı. |
| `EB_Sentence_DebateDraw.rulePack.rulesStrings.0` | sent->Neither changed their view. | sent->Hiçbiri görüşünü değiştirmedi. |

## DefInjected/JobDef

| key | source | translation |
|-----|--------|-------------|
| `EB_IconoclastDebate.reportString` | haranguing TargetA about ideology. | TargetA'ya ideoloji hakkında nutuk çekiyor. |
| `EB_IconoclastAgitate.reportString` | haranguing TargetA about ideology. | TargetA'ya ideoloji hakkında nutuk çekiyor. |
| `EB_PlaceAndBurnUntilDestroyed.reportString` | placing TargetA on the ground to burn. | TargetA'yı yakmak için yere bırakıyor. |
| `EB_DebateRelax.reportString` | debating ideology. | ideoloji tartışıyor. |
| `EB_Pray.reportString` | contemplating. | tefekkür ediyor. |

## DefInjected/WorkGiverDef

| key | source | translation |
|-----|--------|-------------|
| `EB_WriteIdeobookAtDesk.label` | write religious books | dini kitap yaz |
| `EB_WriteIdeobookAtDesk.verb` | write | yaz |
| `EB_WriteIdeobookAtDesk.gerund` | writing religious books | dini kitap yazıyor |

## DefInjected/MentalStateDef

| key | source | translation |
|-----|--------|-------------|
| `EB_CrisisOfFaith.label` | crisis of faith | iman krizi |
| `EB_CrisisOfFaith.beginLetterLabel` | crisis of faith | iman krizi |
| `EB_CrisisOfFaith.beginLetter` | {0} is having a crisis of faith.\n\n[PAWN_pronoun] will spend the next day or two in contemplation, questioning [PAWN_possessive] beliefs. | {0} bir iman krizi yaşıyor.\n\n[PAWN_pronoun] önümüzdeki bir iki günü [PAWN_possessive] inançlarını sorgulayarak tefekkürde geçirecek. |
| `EB_CrisisOfFaith.recoveryMessage` | {0}'s crisis of faith has passed. | {0}'in iman krizi geçti. |
| `EB_CrisisOfFaith.baseInspectLine` | Mental state: Crisis of faith | Zihinsel durum: İman krizi |
| `EB_Iconoclast.label` | iconoclast | ikonoklast |
| `EB_Iconoclast.beginLetter` | {0} had a mental break and is being an iconoclast.\n\n[PAWN_pronoun] is going try and burn religious books. | {0} bir ruhsal çöküş yaşadı ve ikonoklast oluyor.\n\n[PAWN_pronoun] dini kitapları yakmaya çalışacak. |
| `EB_Iconoclast.recoveryMessage` | {0} is no longer being an iconoclast. | {0} artık ikonoklast değil. |
| `EB_Iconoclast.baseInspectLine` | Mental state: Iconoclast | Zihinsel durum: İkonoklast |
| `EB_ArrestedDebater.label` | defiant rant | meydan okuyan nutuk |
| `EB_ArrestedDebater.recoveryMessage` | {0} has exhausted their ideological fury. | {0} ideolojik öfkesini tüketti. |
| `EB_ArrestedDebater.baseInspectLine` | Mental state: Defiant rant | Zihinsel durum: Meydan okuyan nutuk |

## DefInjected/IssueDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation | tefekkür |

## DefInjected/NeedDef

| key | source | translation |
|-----|--------|-------------|
| `EB_Contemplation.label` | contemplation | tefekkür |
| `EB_Contemplation.description` | This pawn's ideology requires regular contemplation. Neglecting it erodes their sense of devotion. | Bu karakterin ideolojisi düzenli tefekkür gerektiriyor. İhmal etmek, ibadet duygusunu aşındırır. |

## DefInjected/PreceptDef

| key | source | translation |
|-----|--------|-------------|
| `Contemplation_Required.label` | required | zorunlu |
| `Contemplation_Required.description` | Contemplation is a sacred obligation. Members must contemplate regularly, and the moral guide is expected to lead by example. | Tefekkür kutsal bir yükümlülüktür. Üyeler düzenli olarak tefekkür etmeli, ahlak rehberi ise örnek göstererek önderlik etmelidir. |
| `Contemplation_Respected.label` | respected | saygın |
| `Contemplation_Respected.description` | Contemplation is a meaningful practice, and those who contemplate regularly are held in higher regard. | Tefekkür anlamlı bir uygulamadır ve düzenli tefekkür edenler daha yüksek saygınlık görür. |
| `Contemplation_Normal.label` | acceptable | kabul edilebilir |
| `Contemplation_Normal.description` | Contemplation is a personal matter — neither encouraged nor discouraged. | Tefekkür kişisel bir meseledir — ne teşvik edilir ne de caydırılır. |
| `Contemplation_Disapproved.label` | disapproved | onaylanmayan |
| `Contemplation_Disapproved.description` | Contemplation is seen as weakness or superstition. Members who contemplate are viewed unfavorably. | Tefekkür zayıflık ya da batıl inanç olarak görülür. Tefekkür eden üyeler olumsuz değerlendirilir. |
| `Contemplation_Forbidden.label` | forbidden | yasak |
| `Contemplation_Forbidden.description` | Contemplation is strictly forbidden. Any member caught contemplating will be shunned. | Tefekkür kesinlikle yasaktır. Tefekkür ederken yakalanan her üye dışlanır. |

## DefInjected/ThoughtDef

| key | source | translation |
|-----|--------|-------------|
| `EB_ContemplationNeed.stages.0.label` | contemplated regularly | düzenli tefekkür etti |
| `EB_ContemplationNeed.stages.0.description` | I've been faithful in my contemplations. It brings me peace. | Tefekkürlerimde sadık oldum. Bu bana huzur veriyor. |
| `EB_ContemplationNeed.stages.1.label` | contemplation neglected | tefekkür ihmal edildi |
| `EB_ContemplationNeed.stages.1.description` | I haven't found time to contemplate. My devotion is slipping. | Tefekkür için zaman bulamadım. İbadetime olan bağlılığım zayıflıyor. |
| `EB_ContemplationNeed.stages.2.label` | contemplation severely neglected | tefekkür ağır biçimde ihmal edildi |
| `EB_ContemplationNeed.stages.2.description` | I've gone far too long without contemplation. I feel spiritually adrift. | Çok uzun süredir tefekkür etmedim. Ruhsal açıdan sürükleniyorum. |
| `EB_WitnessedContemplation_Approved.stages.0.label` | contemplated devoutly | dindar bir şekilde tefekkür etti |
| `EB_WitnessedContemplation_Disapproved.stages.0.label` | engaged in contemplation | tefekküre katıldı |
| `EB_WitnessedContemplation_Forbidden.stages.0.label` | defied the ban on contemplation | tefekkür yasağını çiğnedi |
| `EB_ReligiousBookDestroyed.stages.0.label` | religious book destroyed | dini kitap yok edildi |
| `EB_ReligiousBookDestroyed.stages.0.description` | Our religious book was destroyed. That is absolutely inexcusable. | Dini kitabımız yok edildi. Bu kesinlikle affedilemez. |
| `EB_WroteSacrilegousBinding.stages.0.label` | defiled a sacred text | kutsal metni kirletti |
| `EB_WroteSacrilegousBinding.stages.0.description` | I bound a holy book in animal hide. That was wrong. | Kutsal kitabı hayvan derisine ciltledim. Bu yanlıştı. |
| `EB_ReadingLeatherboundBook.stages.0.label` | reading leather-bound scripture | deri ciltli kutsal metin okuyor |
| `EB_ReadingLeatherboundBook.stages.0.description` | This holy text is bound in animal hide. Holding it feels wrong. | Bu kutsal metin hayvan derisine ciltlenmiş. Tutmak yanlış hissettiriyor. |
| `EB_GoodDebate.stages.0.label` | good debate | iyi tartışma |
| `EB_GoodDebate.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. | İnançlarımız hakkında canlandırıcı bir tartışma yaptık. Açık zihinlerin buluşması. |
| `EB_BadDebate.stages.0.label` | heretical debate | sapkın tartışma |
| `EB_BadDebate.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. | Sapkın inançlarını çürütmek zorunda kaldım. Düşünce çeşitliliği bir zehirdir. |
| `EB_GoodDebateOpinion.stages.0.label` | good debate | iyi tartışma |
| `EB_GoodDebateOpinion.stages.0.description` | We had a stimulating debate about our beliefs. A meeting of open minds. | İnançlarımız hakkında canlandırıcı bir tartışma yaptık. Açık zihinlerin buluşması. |
| `EB_BadDebateOpinion.stages.0.label` | heretical debate | sapkın tartışma |
| `EB_BadDebateOpinion.stages.0.description` | I had to refute their deviant beliefs. Diversity of thought is a poison. | Sapkın inançlarını çürütmek zorunda kaldım. Düşünce çeşitliliği bir zehirdir. |
| `EB_ProselytizerDebated.stages.0.label` | spread the word | mesajı yaydı |
| `EB_ProselytizerDebated.stages.0.description` | I argued for the truth of my faith. Whatever the outcome, the attempt itself was a righteous act. | İnancımın gerçeği için tartıştım. Sonuç ne olursa olsun, bu girişimin kendisi doğru bir eylemdi. |
| `EB_ProselytizerConverted.stages.0.label` | brought a soul to the faith | bir ruhu inanca kazandırdı |
| `EB_ProselytizerConverted.stages.0.description` | I brought someone into the light of our faith. There is no greater calling. | Birini inancımızın ışığına kavuştutdum. Bundan büyük bir çağrı yoktur. |
| `EB_ProselytizerFailedConversion.stages.0.label` | failed to convert | dönüştüremedi |
| `EB_ProselytizerFailedConversion.stages.0.description` | I tried to bring someone to the faith and failed. They remain in their ignorance. | Birini inanca kazandırmaya çalıştım ve başarısız oldum. Cahilliklerinde kalmaya devam ediyorlar. |
| `EB_ApostacyDebated.stages.0.label` | faith challenged | iman sorgulandı |
| `EB_ApostacyDebated.stages.0.description` | I had to defend the truth of my faith against a challenger. The very fact they dared question it is an insult. | İnancımın gerçeğini bir meydan okuyucuya karşı savunmak zorunda kaldım. Sorgulamaya cüret etmeleri başlı başına bir hakarettir. |
| `EB_HereticCoBeliever.stages.0.label` | heretic | sapkın |
| `EB_HereticCoBeliever.stages.0.description` | They claim to share my faith, yet they stray from its teachings. | İnancımı paylaştıklarını söylüyorlar, ama öğretilerinden sapıyorlar. |
| `EB_CognitiveDissonance.stages.0.label` | cognitive dissonance | bilişsel çelişki |
| `EB_CognitiveDissonance.stages.0.description` | I shouldn't be participating in other ideoligion's practices. | Başka bir ideodinin uygulamalarına katılmamalıyım. |
| `EB_FaithReaffirmed.stages.0.label` | faith reaffirmed | iman pekiştirildi |
| `EB_FaithReaffirmed.stages.0.description` | Seeing another tradition's way of doing things reminds me why I value my own path. | Başka bir geleneğin yapış biçimini görmek, kendi yoluma neden değer verdiğimi hatırlatıyor. |
| `EB_LowCertaintyCoBeliever.stages.0.label` | wavering co-believer | kararsız din kardeşi |
| `EB_LowCertaintyCoBeliever.stages.1.label` | faithless co-believer | imansız din kardeşi |
| `EB_LowCertaintyCoBeliever.stages.2.label` | apostate-hearted co-believer | mürted kalpli din kardeşi |

## DefInjected/RitualAttachableOutcomeEffectDef

| key | source | translation |
|-----|--------|-------------|
| `EB_BeliefReinforcement.label` | belief reinforcement | inanç pekiştirme |
| `EB_BeliefReinforcement.effectDesc` | participants' convictions will be reinforced toward orthodoxy. | katılımcıların inançları ortodoksluğa doğru pekiştirilecek. |
| `EB_BeliefReinforcement.letterInfoText` | The ritual deepened the participants' convictions. | Ritüel, katılımcıların inançlarını derinleştirdi. |
