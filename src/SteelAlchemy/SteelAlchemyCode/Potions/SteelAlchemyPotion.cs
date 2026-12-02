using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using SteelAlchemy.SteelAlchemyCode.Character;
using SteelAlchemy.SteelAlchemyCode.Extensions;

namespace SteelAlchemy.SteelAlchemyCode.Potions;

[Pool(typeof(SteelAlchemyPotionPool))]
public abstract class SteelAlchemyPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}