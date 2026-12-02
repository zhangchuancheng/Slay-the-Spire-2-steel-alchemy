using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Character;
using SteelAlchemy.Game.Powers;

namespace SteelAlchemy.Game.Potions;

[Pool(typeof(EdwardPotionPool))]
public abstract class AlchemyPotion(string id) : CustomPotionModel
{
    public string ContentId => id;
    public PotionSpec Spec => Catalogue.Potions[GetType().Name];
    public override PotionRarity Rarity => Enum.Parse<PotionRarity>(Spec.Rarity);
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;
    public override string CustomPackedImagePath => $"res://SteelAlchemy/images/icons/potions/{Spec.Id}.svg";
    public override string CustomPackedOutlinePath => CustomPackedImagePath;
    public override string CustomLargeImagePath => CustomPackedImagePath;
    protected override IEnumerable<DynamicVar> CanonicalVars => Spec.Effects.Select((e,i)=>new DynamicVar("V"+i,e.Amount[0]));
    public override List<(string,string)>? Localization => null;
    protected override async Task OnUse(PlayerChoiceContext ctx,Creature? target)
    {
        await AlchemyEnginePower.Ensure(ctx,Owner);
        for(var i=0;i<Spec.Effects.Length;i++) await EffectRunner.Execute(ctx,Owner,null,null,Owner.Creature,Spec.Effects[i],DynamicVars["V"+i].IntValue);
    }
}
