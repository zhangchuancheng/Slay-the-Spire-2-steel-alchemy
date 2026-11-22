using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace SteelAlchemy.Game.Character;

// The beta merchant assumes every visual is a Spine sprite. Scope the adapter
// to our own scene marker; vanilla characters and other mods keep their handlers.
[HarmonyPatch]
public static class EdwardMerchantAnimations
{
    [HarmonyPatch(typeof(NMerchantCharacter),nameof(NMerchantCharacter._Ready))]
    [HarmonyPrefix]
    public static bool Ready(NMerchantCharacter __instance)
        => __instance.FindChild("SteelAlchemyVisual",true,false) is not Sprite2D;

    [HarmonyPatch(typeof(NMerchantCharacter),nameof(NMerchantCharacter.PlayAnimation))]
    [HarmonyPrefix]
    public static bool Play(NMerchantCharacter __instance,string anim,bool loop)
    {
        var sprite=__instance.FindChild("SteelAlchemyVisual",true,false) as Sprite2D;
        if(sprite==null) return true;
        if(anim=="die") __instance.CreateTween().TweenProperty(sprite,"modulate:a",0f,1.0);
        return false;
    }
}
