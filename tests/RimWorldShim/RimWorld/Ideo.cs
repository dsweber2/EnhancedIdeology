using Verse;

namespace RimWorld;

public class HediffDef : Def { }

public class PreceptThingPair
{
    public PreceptDef? precept;
    public Verse.ThingDef? thing;
}

public class PreceptsWithNoneChance
{
    public List<PreceptThingPair> preceptThingPairs = [];
    public float noneChance;
}

public class MemeDef : Def
{
    public List<TraitRequirement> agreeableTraits = [];
    public List<TraitRequirement> disagreeableTraits = [];
    public string? category;
    public List<List<PreceptDef>> requireOne = [];
    public PreceptsWithNoneChance? selectOneOrNone;
}

public class PreceptDef : Def
{
    public IssueDef? issue;
    public int displayOrderInIssue;
    public bool classic;
    public bool visible = true;
    public float defaultSelectionWeight;
    public List<PreceptComp> comps = [];
    public List<AbilityStatModifiers>? abilityStatFactors;
    public List<StatModifier>? statOffsets;
    public List<StatModifier>? statFactors;
    public List<ConditionalStatAffecter>? conditionalStatAffecters;
    public List<WorkTypeDef> opposedWorkTypes = [];
    public List<NeedDef>? enablesNeeds;
    public List<NeedDef>? disablesNeeds;
    public List<MemeDef> requiredMemes = [];
    public List<MemeDef> associatedMemes = [];

    public void AddComp(PreceptComp comp) => comps.Add(comp);
}

public abstract class PreceptComp { }

public abstract class PreceptComp_Thought : PreceptComp
{
    public ThoughtDef? thought;
}

public class PreceptComp_SituationalThought : PreceptComp_Thought { }

public class AbilityStatModifiers { }

public class ConditionalStatAffecter { }

public class Precept
{
    public PreceptDef def = new();
    public Ideo? ideo;
    // No TryGetComps instance method — EnhancedIdeologyUtilities provides the extension
}

public class IdeoRoleDef : Def
{
    public float certaintyLossFactor = 1f;
}

public class Precept_Role
{
    public IdeoRoleDef def = new();
}

public class ThoughtWorker_Precept : Verse.ThoughtWorker { }

public class ThoughtWorker_Precept_Social : ThoughtWorker_Precept { }

public class ThoughtWorker_Precept_IsApostate_Social : ThoughtWorker_Precept_Social { }

// Weapons issue payload: each precept reveres one weapon class and despises another. Two ideos clash when one
// reveres what the other despises (see PreceptPolicy weapons handling).
public class WeaponClassDef : Def { }

public class Precept_Weapon : Precept
{
    public WeaponClassDef? noble;
    public WeaponClassDef? despised;
}

// PreferredXenotypes payload: each precept names a preferred xenotype (a def, or a custom one carrying a name).
public class XenotypeDef : Def { }

public class CustomXenotype
{
    public string name = string.Empty;
}

public class Precept_Relic : Precept { }

public class Precept_Xenotype : Precept
{
    public XenotypeDef? xenotype;
    public CustomXenotype? customXenotype;
}

public class Ideo
{
    public string name = string.Empty;
    public List<MemeDef> memes = [];
    public List<Precept> precepts = [];
    public List<Precept> PreceptsListForReading => precepts;

    public bool HasMeme(MemeDef? meme) => meme != null && memes.Contains(meme);

    public Precept_Role? GetRole(Pawn pawn) => null;

    public void Notify_MemberGainedByConversion() { }

    public override string ToString() => name;
}
