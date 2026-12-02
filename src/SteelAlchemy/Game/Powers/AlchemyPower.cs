using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using SteelAlchemy.Core;

namespace SteelAlchemy.Game.Powers;

public abstract class AlchemyPower(string contentId) : CustomPowerModel
{
    public string ContentId { get; } = contentId;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => $"res://SteelAlchemy/images/icons/powers/{ContentId}.svg";
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override List<(string,string)>? Localization
    {
        get
        {
            var spec=Catalogue.Powers[GetType().Name[..^5]];
            var zh=LocManager.Instance.Language=="zhs";
            return new PowerLoc(zh?spec.Zh:spec.En,zh?spec.ZhText:spec.EnText,zh?spec.ZhText:spec.EnText);
        }
    }
}
public sealed class MaterialPower() : AlchemyPower("Material");
