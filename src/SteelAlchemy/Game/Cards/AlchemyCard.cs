using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Character;
using SteelAlchemy.Game.Powers;

namespace SteelAlchemy.Game.Cards;

[Pool(typeof(EdwardCardPool))]
public abstract class AlchemyCard(string id) : CustomCardModel(Catalogue.Cards[id].Cost[0],
    Enum.Parse<CardType>(Catalogue.Cards[id].Type),
    Catalogue.Cards[id].Rarity == "Multiplayer" ? CardRarity.Uncommon : Enum.Parse<CardRarity>(Catalogue.Cards[id].Rarity),
    Catalogue.Cards[id].Target switch { "Enemy"=>TargetType.AnyEnemy,"AllEnemies"=>TargetType.AllEnemies,"Ally"=>TargetType.AnyAlly,_=>TargetType.Self })
{
    public CardSpec Spec => Catalogue.Cards[GetType().Name];
    public override string PortraitPath => $"res://SteelAlchemy/images/card_art/{Spec.Id}.tres";
    public override string CustomPortraitPath => PortraitPath;
    public override CardMultiplayerConstraint MultiplayerConstraint => Spec.Rarity == "Multiplayer" ? CardMultiplayerConstraint.MultiplayerOnly : CardMultiplayerConstraint.None;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get { if(Spec.Exhaust) yield return CardKeyword.Exhaust; if(Spec.Ethereal) yield return CardKeyword.Ethereal; }
    }
    protected override HashSet<CardTag> CanonicalTags => Spec.Strike ? [CardTag.Strike] : Spec.Defend ? [CardTag.Defend] : [];
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            for(var i=0;i<Spec.Effects.Length;i++) yield return Variable(Spec.Effects[i],"V"+i);
            if(Spec.Transmute is { } forge)
            {
                yield return new DynamicVar("Forge",forge.Cost[0]);
                for(var i=0;i<forge.Effects.Length;i++) yield return Variable(forge.Effects[i],"T"+i);
            }
        }
    }
    private static DynamicVar Variable(EffectSpec effect,string name) => effect.Op switch
    {
        "damage" or "damageAll" => new DamageVar(name,effect.Amount[0],ValueProp.Move),
        "block" or "blockAllies" or "blockAlly" => new BlockVar(name,effect.Amount[0],ValueProp.Move),
        _ => new DynamicVar(name,effect.Amount[0])
    };
    public override List<(string,string)>? Localization
    {
        get { var lang=LocManager.Instance.Language=="zhs"?"zhs":"eng"; return new CardLoc(Spec.Name[lang],Spec.Description[lang]); }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<MaterialPower>();
            if(Spec.Effects.Any(e=>e.Op=="decompose") || Spec.Transmute?.Effects.Any(e=>e.Op=="decompose")==true)
                yield return new HoverTip(new LocString("static_hover_tips","STEELALCHEMY_DECOMPOSE.title"),new LocString("static_hover_tips","STEELALCHEMY_DECOMPOSE.description"));
            if(Spec.Transmute!=null)
                yield return new HoverTip(new LocString("static_hover_tips","STEELALCHEMY_TRANSMUTE.title"),new LocString("static_hover_tips","STEELALCHEMY_TRANSMUTE.description"));
        }
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(Spec.Cost[1]-Spec.Cost[0]);
        for(var i=0;i<Spec.Effects.Length;i++) DynamicVars["V"+i].UpgradeValueBy(Spec.Effects[i].Amount[1]-Spec.Effects[i].Amount[0]);
        if(Spec.Transmute is { } forge)
        {
            DynamicVars["Forge"].UpgradeValueBy(forge.Cost[1]-forge.Cost[0]);
            for(var i=0;i<forge.Effects.Length;i++) DynamicVars["T"+i].UpgradeValueBy(forge.Effects[i].Amount[1]-forge.Effects[i].Amount[0]);
        }
    }
    protected override async Task OnPlay(PlayerChoiceContext context,CardPlay play)
    {
        await AlchemyEnginePower.Ensure(context,Owner);
        await EffectRunner.ExecuteCard(context,this,play,Spec.Effects,"V");
        if(Spec.Transmute is {} forge && await AlchemyEnginePower.TryTransmute(context,Owner,DynamicVars["Forge"].IntValue,this))
        {
            await EffectRunner.ExecuteCard(context,this,play,forge.Effects,"T");
            await AlchemyEnginePower.CompleteTransmutation(context,Owner,DynamicVars["Forge"].IntValue,this);
        }
    }
}
