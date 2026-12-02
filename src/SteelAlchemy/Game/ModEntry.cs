using Godot;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using SteelAlchemy.Game.Character;

namespace SteelAlchemy.Game;

[ModInitializer(nameof(Initialize))]
public partial class ModEntry : Node
{
    public const string ModId = "SteelAlchemy";
    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        new HarmonyLib.Harmony(ModId).CreateClassProcessor(typeof(EdwardMerchantAnimations)).Patch();
        ModHelper.SubscribeForCombatStateHooks(ModId+".Character", combat =>
            combat.Players.Select(p=>p.Character).OfType<Edward>().Distinct().Cast<AbstractModel>());
        Logger.Info("SteelAlchemy loaded. Target game: v0.113.1; BaseLib: 3.4.8.");
#if STEEL_QA
        Quality.QaDriver.Install();
#endif
    }
}
