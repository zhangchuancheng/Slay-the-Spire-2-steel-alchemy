using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Powers;
using SteelAlchemy.Game.Relics;

namespace SteelAlchemy.Game.Character;

public sealed class Edward : PlaceholderCharacterModel
{
    public static readonly Color Crimson = new("bb3f38");
    public override Color NameColor => Crimson;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 72;
    public override string CustomVisualPath => "res://SteelAlchemy/scenes/edward_combat.tscn";
    public override string CustomRestSiteAnimPath => "res://SteelAlchemy/scenes/edward_rest.tscn";
    public override string CustomMerchantAnimPath => "res://SteelAlchemy/scenes/edward_merchant.tscn";
    public override string CustomCharacterSelectBg => "res://SteelAlchemy/scenes/edward_select.tscn";
    public override string CustomEnergyCounterPath => "res://SteelAlchemy/scenes/edward_energy.tscn";
    public override IEnumerable<CardModel> StartingDeck => Catalogue.StartingDeck.SelectMany(kv=>Enumerable.Repeat(ContentModels.Card(kv.Key),kv.Value));
    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<SilverPocketWatch>()];
    public override CardPoolModel CardPool => ModelDb.CardPool<EdwardCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<EdwardRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<EdwardPotionPool>();
    public override string CustomIconTexturePath => "res://SteelAlchemy/images/icons/character/portrait.png";
    public override string CustomIconOutlineTexturePath => CustomIconTexturePath;
    public override string CustomCharacterSelectIconPath => CustomIconTexturePath;
    public override string CustomCharacterSelectLockedIconPath => CustomIconTexturePath;
    public override string CustomMapMarkerPath => "res://SteelAlchemy/images/icons/character/map.svg";
    public override Control CustomIcon => new TextureRect
    {
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        MouseFilter = Control.MouseFilterEnum.Ignore,
        Texture = GD.Load<Texture2D>(CustomIconTexturePath),
        Size = new Vector2(64,64)
    };

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext context, Player player)
    {
        if (player.Character is Edward && player.Creature.GetPower<AlchemyEnginePower>() is null)
        {
            var engine = await AlchemyEnginePower.Ensure(context,player);
            if (engine != null) await engine.BeginTurn(context);
        }
    }

    public override List<(string,string)>? Localization => LocManager.Instance.Language == "zhs"
        ? new CharacterLoc("爱德华", "爱德华", "钢之炼金术师。\n分解手牌积攒材料，炼成武器与防壁，寻找自己的等价交换。",
            "他","他","他的","他的","钢铁与粉笔","我的准备完成了。","还没结束……","用最后的材料撑住了！","旅费可不能乱花。","爱德华的卡牌","使用爱德华的卡牌。")
        : new CharacterLoc("Edward", "Edward", "The Fullmetal Alchemist.\nDecompose cards for Material, then Transmute it into weapons and walls.",
            "him","he","his","his","Steel and chalk","Ready when you are.","Not over yet...","One last transmutation!","We still need travel money.","Edwards Cards","Use Edwards card pool.");
}

public sealed class EdwardCardPool : CustomCardPoolModel
{
    public override string Title => "Edward";
    public override string BigEnergyIconPath => "res://SteelAlchemy/images/icons/character/energy.svg";
    public override string TextEnergyIconPath => BigEnergyIconPath;
    public override Color DeckEntryCardColor => Edward.Crimson;
    public override bool IsColorless => false;
    public override float H => 0.98f;
    public override float S => 0.75f;
    public override float V => 0.85f;
}
public sealed class EdwardRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => Edward.Crimson;
    public override string BigEnergyIconPath => "res://SteelAlchemy/images/icons/character/energy.svg";
    public override string TextEnergyIconPath => BigEnergyIconPath;
}
public sealed class EdwardPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Edward.Crimson;
}
