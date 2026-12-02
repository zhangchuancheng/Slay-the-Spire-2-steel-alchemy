using System.IO;
using System.Threading;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.AutoSlay;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.AutoSlay.Launchers;
using MegaCrit.Sts2.Core.Debug;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using SteelAlchemy.Core;
using SteelAlchemy.Game;
using SteelAlchemy.Game.Character;

namespace SteelAlchemy.Quality;

// Compiled only with -p:SteelQa=true. Never part of the release package.
public partial class QaDriver : Node
{
    public static string EvidenceRoot {get; private set;} = "";
    public static void Install()
    {
        var target=CommandLineHelper.GetValue("steel-qa");
        if(string.IsNullOrWhiteSpace(target)) return;
        EvidenceRoot=Path.GetFullPath(target);
        Directory.CreateDirectory(EvidenceRoot);
        var saves=new SaveManager(new GodotFileIo("user://SteelAlchemyQA/"+Path.GetFileName(EvidenceRoot)),true);
        saves.InitSettingsDataForTest();
        saves.SettingsSave.Language="zhs";
        saves.SettingsSave.Fullscreen=false;
        saves.SettingsSave.WindowSize=new Vector2I(1280,720);
        saves.SettingsSave.SkipIntroLogo=true;
        saves.SettingsSave.SeenEaDisclaimer=true;
        saves.SettingsSave.VolumeMaster=0;
        saves.SettingsSave.ModSettings=new ModSettings {PlayerAgreedToModLoading=true};
        SaveManager.MockInstanceForTesting(saves);
        new Harmony("SteelAlchemy.Qa").CreateClassProcessor(typeof(SelectEdward)).Patch();
        if(CommandLineHelper.HasArg("steel-mechanics") || CommandLineHelper.HasArg("steel-visual")) new Harmony("SteelAlchemy.Qa.Mechanics").CreateClassProcessor(typeof(MechanicsEntry)).Patch();
        Callable.From(()=>((SceneTree)Engine.GetMainLoop()).Root.AddChild(new QaDriver())).CallDeferred();
        ModEntry.Logger.Info("QA enabled: isolated local saves at "+EvidenceRoot);
    }
    public override void _Ready() => TaskHelper.RunSafely(Run());
    private async Task Run()
    {
        try
        {
            while(NGame.Instance is null) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await NGame.Instance.GameStartupComplete;
            await Task.Delay(1500);
            await Capture("01-main-menu");
            var lines=new List<string>();
            foreach(var lang in new[]{"eng","zhs"})
            {
                LocManager.Instance.SetLanguage(lang);
                foreach(var id in Catalogue.Cards.Keys)
                {
                    var card=(MegaCrit.Sts2.Core.Models.CardModel)ContentModels.Card(id).ToMutable();
                    var description=card.GetDescriptionForPile(PileType.None);
                    if(card.Title.StartsWith("cards.") || description.StartsWith("cards.")) throw new InvalidOperationException("Missing localization for "+lang+" "+id);
                    lines.Add($"{lang} {id}: {card.Title} :: {description}");
                    card.UpgradeInternal();
                    card.FinalizeUpgradeInternal();
                    lines.Add($"{lang} {id}+: {card.Title} :: {card.GetDescriptionForPile(PileType.None)}");
                    _=card.Portrait;
                }
            }
            LocManager.Instance.SetLanguage("zhs");
            System.IO.File.WriteAllLines(Path.Combine(EvidenceRoot,"catalogue-runtime.txt"),lines);
            ModEntry.Logger.Info("QA: 84 cards, upgrades and both languages rendered.");
            new AutoSlayer().Start(CommandLineHelper.GetValue("steel-seed")??"EDWARD-FIRST-01","standard",Path.Combine(EvidenceRoot,"autoslay.log"));
            var last="";
            while(AutoSlayer.IsActive)
            {
                await Task.Delay(2500);
                var run=RunManager.Instance.DebugOnlyGetState();
                var room=run?.CurrentRoom;
                var key=$"{run?.CurrentActIndex}-{run?.TotalFloor}-{room?.RoomType}";
                if(room!=null && key!=last)
                {
                    last=key;
                    await Capture("room-"+key);
                }
            }
        }
        catch(Exception ex)
        {
            System.IO.File.WriteAllText(Path.Combine(EvidenceRoot,"qa-error.txt"),ex.ToString());
            ModEntry.Logger.Error(ex.ToString());
            await Capture("failure");
            GetTree().Quit(1);
        }
    }
    public static async Task Capture(string name)
    {
        if(DisplayServer.GetName()=="headless") return;
        var capture=await ViewportCapture.GrabAsync();
        if(capture.Image is {} image) image.SavePng(Path.Combine(EvidenceRoot,name+".png"));
        else ModEntry.Logger.Warn("QA capture: "+capture.Detail);
    }
}

[HarmonyPatch]
public static class SelectEdward
{
    public static System.Reflection.MethodBase TargetMethod() => AccessTools.Method(AccessTools.TypeByName("MegaCrit.Sts2.Core.AutoSlay.Launchers.ModeScreen"),"SelectRandomCharacterAsync");
    public static bool Prefix(Control screen,Rng random,CancellationToken ct,ref Task __result)
    {
        __result=Select(screen,ct);
        return false;
    }
    private static async Task Select(Control screen,CancellationToken ct)
    {
        var button=UiHelper.FindAll<NCharacterSelectButton>(screen).Single(b=>b.Character is Edward);
        button.UnlockIfPossible();
        button.Select();
        await Task.Delay(700,ct);
        var layout=new List<string>();
        foreach(var node in UiHelper.FindAll<Control>(screen).Where(c=>c.Name.ToString().Contains("Edward") || c.Name.ToString().Contains("bg") || c.Name.ToString().Contains("Backdrop")))
            layout.Add($"{node.GetPath()}: pos={node.Position} global={node.GlobalPosition} size={node.Size} scale={node.Scale} parent={node.GetParent().Name}");
        System.IO.File.WriteAllLines(Path.Combine(QaDriver.EvidenceRoot,"selection-layout.txt"),layout);
        await QaDriver.Capture("02-character-select");
    }
}
