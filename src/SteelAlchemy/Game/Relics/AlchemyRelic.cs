using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Rooms;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Character;

namespace SteelAlchemy.Game.Relics;

[Pool(typeof(EdwardRelicPool))]
public abstract class AlchemyRelic(string id) : CustomRelicModel
{
    public string ContentId => id;
    public RelicSpec Spec => Catalogue.Relics[GetType().Name];
    public override RelicRarity Rarity => Enum.Parse<RelicRarity>(Spec.Rarity);
    public override string PackedIconPath => $"res://SteelAlchemy/images/icons/relics/{Spec.Id}.svg";
    protected override string PackedIconOutlinePath => $"res://SteelAlchemy/images/icons/relics/{Spec.Id}-outline.svg";
    protected override string BigIconPath => PackedIconPath;
    public override List<(string,string)>? Localization => LocManager.Instance.Language=="zhs"
        ? new RelicLoc(Spec.Zh,Spec.ZhText,Spec.Flavor)
        : new RelicLoc(Spec.En,Spec.EnText,"");
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if(Spec.Id=="TravelWrench") { Flash(); await CreatureCmd.Heal(Owner.Creature,2); }
    }
}
