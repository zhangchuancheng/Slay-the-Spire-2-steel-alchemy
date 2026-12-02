using System.IO;
using Godot;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.Overlays;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;
using MegaCrit.Sts2.Core.Combat;
using System.Threading;
using SteelAlchemy.Game.Character;

namespace SteelAlchemy.Quality;

public static class VisualAcceptance
{
    public static async Task Run(Player player)
    {
        var tree=(SceneTree)Engine.GetMainLoop();
        try
        {
            foreach(var power in player.Creature.Powers.Where(p=>p is PlatingPower or RegenPower).ToArray()) await PowerCmd.Remove(power);
            await Task.Delay(4500);
            var portrait=UiHelper.FindAll<MegaCrit.sts2.Core.Nodes.TopBar.NTopBarPortrait>(tree.Root).Single();
            var icon=portrait.GetChildren().OfType<TextureRect>().Single();
            if(icon.Size.X>80 || icon.Size.Y>80) throw new InvalidOperationException("Actual top-bar portrait exceeds 80 px: "+icon.Size);
            await QaDriver.Capture("03-normal-combat");
            var merchant=GD.Load<PackedScene>("res://SteelAlchemy/scenes/edward_merchant.tscn").Instantiate<NMerchantCharacter>();
            merchant.Visible=false;tree.Root.AddChild(merchant);merchant.PlayAnimation("relaxed_loop",true);merchant.QueueFree();
            var save=SaveManager.Instance.LoadRunSave();
            if(!save.Success || save.SaveData==null) throw new InvalidOperationException("Could not read isolated run save");
            var restored=RunState.FromSerializable(save.SaveData);
            if(restored.Players[0].Character is not Edward || restored.Players[0].Deck.Cards.Count!=10) throw new InvalidOperationException("Character/deck save reconstruction mismatch");
            var iconSize=icon.Size;
            await NGame.Instance!.ReturnToMainMenu();
            await UiHelper.Click(NGame.Instance.MainMenu!.GetNode<NButton>("MainMenuTextButtons/ContinueButton"));
            await WaitHelper.Until(()=>CombatManager.Instance.IsInProgress,CancellationToken.None,TimeSpan.FromSeconds(30),"Saved combat did not resume");
            var resumed=RunManager.Instance.DebugOnlyGetState()!.Players[0];
            if(resumed.Character is not Edward || resumed.Deck.Cards.Count!=10) throw new InvalidOperationException("Resumed run mismatch");
            await Task.Delay(3000);
            await QaDriver.Capture("04-resumed-combat");
            await CreatureCmd.Kill(resumed.Creature);
            await WaitHelper.Until(()=>NOverlayStack.Instance?.Peek() is NGameOverScreen,CancellationToken.None,TimeSpan.FromSeconds(20),"Death screen did not appear");
            await Task.Delay(1500);await QaDriver.Capture("05-death-result");
            File.WriteAllText(Path.Combine(QaDriver.EvidenceRoot,"visual-api-PASS.txt"),$"Actual top-bar icon={iconSize}; merchant ready/animation invoked; real saved Edward run reconstructed; returned to main menu and continued the saved combat; death result screen appeared. Inspect captured PNG separately.");
        }
        catch(Exception ex){File.WriteAllText(Path.Combine(QaDriver.EvidenceRoot,"visual-api-FAIL.txt"),ex.ToString());}
        tree.Quit();
    }
}
