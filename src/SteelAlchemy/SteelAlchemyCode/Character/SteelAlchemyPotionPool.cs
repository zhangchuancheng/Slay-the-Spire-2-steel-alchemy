using BaseLib.Abstracts;
using SteelAlchemy.SteelAlchemyCode.Extensions;
using Godot;

namespace SteelAlchemy.SteelAlchemyCode.Character;

public class SteelAlchemyPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => SteelAlchemy.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}