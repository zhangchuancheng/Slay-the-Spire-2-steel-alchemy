using System.IO;
using System.Threading;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.AutoSlay;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.AutoSlay.Handlers.Rooms;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using SteelAlchemy.Core;
using SteelAlchemy.Game;
using SteelAlchemy.Game.Cards;
using SteelAlchemy.Game.Powers;
using SteelAlchemy.Game.Relics;

namespace SteelAlchemy.Quality;

[HarmonyPatch(typeof(CombatRoomHandler),"UseAllPotions")]
public static class MechanicsEntry
{
    private static bool started;
    public static bool Prefix(Player player,Rng random,CancellationToken ct,ref Task __result)
    {
        if(started) return true;
        started=true;
        __result=MegaCrit.Sts2.Core.Helpers.CommandLineHelper.HasArg("steel-visual") ? VisualAcceptance.Run(player) : new MechanicsSuite(player).Run();
        return false;
    }
}

// Runs inside the real first combat of an isolated QA save. Never compiled into release.
public sealed class MechanicsSuite(Player player)
{
    private readonly BlockingPlayerChoiceContext ctx=new();
    private readonly TestCardSelector selector=new();
    private readonly List<string> results=[];
    private Creature Self=>player.Creature;
    private Creature Enemy=>Self.CombatState!.Enemies.First(c=>c.IsAlive);
    private AlchemyEnginePower Engine=>Self.GetPower<AlchemyEnginePower>()!;
    private int Material=>AlchemyEnginePower.Material(player);
    private int Hand=>player.PlayerCombatState!.Hand.Cards.Count;
    private void Check(bool condition,string label)
    {
        if(!condition) throw new InvalidOperationException("FAIL: "+label);
        results.Add("PASS "+label);
        File.WriteAllLines(Path.Combine(QaDriver.EvidenceRoot,"mechanics-results.txt"),results);
        Watchdog.Current?.Reset(label);
    }
    private async Task MaterialTo(int amount)
    {
        if(Self.GetPower<MaterialPower>() is {} current) await PowerCmd.Remove(current);
        if(amount>0) await AlchemyEnginePower.Gain(ctx,player,amount);
    }
    private async Task Reset(bool relics=true)
    {
        selector.Cleanup();
        await CardPileCmd.RemoveFromCombat(CardPile.GetCards(player,PileType.Hand,PileType.Draw,PileType.Discard,PileType.Exhaust).ToArray());
        foreach(var p in Self.Powers.ToArray()) await PowerCmd.Remove(p);
        foreach(var enemy in Self.CombatState!.Enemies)
        {
            enemy.SetMaxHpInternal(1000000);
            enemy.SetCurrentHpInternal(1000000);
            foreach(var p in enemy.Powers.ToArray()) await PowerCmd.Remove(p);
        }
        Self.SetCurrentHpInternal(Self.MaxHp);
        Self.LoseBlockInternal(Self.Block);
        if(relics) foreach(var relic in player.Relics.ToArray()) await RelicCmd.Remove(relic);
        await AlchemyEnginePower.Ensure(ctx,player);
        Engine.Turns=1;
        await PlayerCmd.SetEnergy(3,player);
    }
    private async Task<CardModel> Add(string id,PileType pile=PileType.Hand,bool upgrade=false)
    {
        var card=Self.CombatState!.CreateCard(ContentModels.Card(id),player);
        if(upgrade){card.UpgradeInternal();card.FinalizeUpgradeInternal();}
        await CardPileCmd.Add(card,pile);
        return card;
    }
    private async Task<CardModel> Play(string id,bool upgrade=false)
    {
        var card=await Add(id,upgrade:upgrade);
        foreach(var effect in ((AlchemyCard)card).Spec.Effects.Where(e=>e.Op=="chooseArmament"))
            for(var i=0;i<effect.Amount[upgrade?1:0];i++) selector.PrepareToSelect(new[]{0});
        await CardCmd.AutoPlay(ctx,card,card.TargetType==TargetType.AnyEnemy?Enemy:null);
        return card;
    }
    private async Task Relic(string id)=>await RelicCmd.Obtain(ModelDb.AllRelics.Single(r=>r is AlchemyRelic a && a.ContentId==id).ToMutable(),player);
    public async Task Run()
    {
        using var suspended=CardSelectorStack.SuspendTestSelector();
        using var scope=CardSelectorStack.SetTestSelector(selector);
        try
        {
            await Reset();
            for(var current=0;current<=12;current++)
            for(var amount=0;amount<=20;amount++)
            {
                var gain=MaterialRules.Gain(current,amount);
                if(gain.After<current || gain.After>12 || gain.Applied!=gain.After-current) throw new Exception("Material gain invariant");
                if(amount>0){var pay=MaterialRules.Pay(current,amount);if(pay.Remaining<0 || pay.Paid!=(current>=amount) || pay.Spent!=(pay.Paid?amount:0)) throw new Exception("Material payment invariant");}
            }
            Check(true,"273 material boundary combinations; no negative balances or overflow");
            await AlchemyEnginePower.Gain(ctx,player,100);
            Check(Material==12,"Runtime material cap = 12");
            Check(!await AlchemyEnginePower.Spend(ctx,player,13) && Material==12,"Insufficient payment is atomic");
            Check(await AlchemyEnginePower.Spend(ctx,player,12) && Material==0 && Self.GetPower<MaterialPower>()==null,"Exact payment removes zero material status");

            await Relic("SilverPocketWatch");Engine.Turns=0;await Engine.BeginTurn(ctx);
            Check(Material==2,"Starting relic grants 2 material at combat start");
            var eligible=await Add("AutomailStrike");var token=await Add("AlchemyBlade");
            Check(EffectRunner.CanRecycle(eligible) && !EffectRunner.CanRecycle(token),"Decomposition accepts ordinary attacks and rejects tokens");
            var before=Material;await Play("Deconstruct");
            Check(Material==before && eligible.Pile?.Type==PileType.Hand && !Engine.DecomposedThisTurn,"Cancel decomposition preserves card, material and first-use bonus");
            selector.PrepareToSelect(new[]{eligible});await Play("Deconstruct");
            Check(Material==4 && eligible.Pile?.Type==PileType.Exhaust,"Selected card exhausts; first decomposition gives 1 + 1 material");
            var second=await Add("StoneGuard");selector.PrepareToSelect(new[]{second});await Play("Deconstruct");
            Check(Material==5,"Starting relic bonus only once per turn");
            await Engine.BeginTurn(ctx);var third=await Add("StoneGuard");selector.PrepareToSelect(new[]{third});await Play("Deconstruct");
            Check(Material==7,"First-decomposition bonus resets next turn");
            selector.PrepareToSelect(new[]{eligible});await Play("EmergencyRebuild");
            Check(eligible.Pile?.Type==PileType.Hand,"Reclaim returns selected ordinary exhausted card");
            Check(!MaterialRules.CanRecycle("Status",false) && !MaterialRules.CanRecycle("Curse",false) && !MaterialRules.CanRecycle("Power",false),"Status, curse and power cards cannot be recycled");

            await Reset();var hp=Enemy.CurrentHp;await Play("QuickTransmute");
            Check(Enemy.CurrentHp==hp-7 && Self.Block==0 && Engine.TransmutesTotal==0,"At zero material base damage occurs without bonus or transmutation count");
            await MaterialTo(1);hp=Enemy.CurrentHp;await Play("QuickTransmute");
            Check(Enemy.CurrentHp==hp-7 && Material==0 && Self.Block==5 && Engine.TransmutesTotal==1,"Exact material pays once and grants bonus block");
            await Reset();await MaterialTo(2);await Play("QuickTransmute",true);
            Check(Self.Block==7 && Material==1,"Upgraded transmutation uses upgraded values");
            await Reset();var manual=await Add("QuickTransmute");await MaterialTo(1);
            Check(manual.TryManualPlay(Enemy),"Normal manual action accepted with 3 energy");
            for(var i=0;i<120 && manual.Pile?.Type!=PileType.Discard;i++) await Task.Delay(50);
            Check(player.PlayerCombatState!.Energy==2 && Material==0 && Self.Block==5,"Manual card play spends 1 energy and 1 material");
            await PlayerCmd.SetEnergy(0,player);var unavailable=await Add("StoneGuard");
            Check(!unavailable.CanPlay(),"Normal card cannot be played without energy");

            await Reset();await Relic("SpareBolt");for(var i=0;i<5;i++)await Play("AutomailStrike");Check(Material==2,"Spare Bolt triggers on fifth attack");
            await Reset();await Relic("MaintenanceOil");await Play("AlchemyBlade");await Play("AlchemyBlade");Check(Self.Block==3,"Maintenance Oil triggers once per turn for tokens");
            await Reset();await Relic("TravelWrench");Self.SetCurrentHpInternal(Self.MaxHp-10);await player.Relics.OfType<AlchemyRelic>().Single().AfterCombatVictory((CombatRoom)RunManager.Instance.DebugOnlyGetState()!.CurrentRoom!);Check(Self.CurrentHp==Self.MaxHp-8,"Travel Wrench victory hook heals 2");
            await Reset();await Relic("AlchemistsChalk");await Add("AutomailStrike",PileType.Draw);await Add("StoneGuard",PileType.Draw);eligible=await Add("StoneGuard");selector.PrepareToSelect(new[]{eligible});await Play("Deconstruct");Check(Hand==2,"Alchemists Chalk draws two after first successful decomposition");
            await Reset();await Relic("ArmorerGloves");await MaterialTo(3);await Play("BladeExtension");Check(Self.GetPower<VigorPower>()?.Amount==4,"Armorer Gloves grants vigor after spending 3 material");
            await Reset();await Relic("BrothersSketch");await Play("AutomailStrike");await Play("StoneGuard");await Engine.BeginTurn(ctx);Check(player.PlayerCombatState!.Hand.Cards.Any(c=>c is AlchemyCard a && a.Spec.Id=="ReconstructionDust"),"Brothers Sketch creates dust after a mixed turn");
            await Reset();await Relic("RedCoat");await MaterialTo(2);await Play("QuickTransmute");await Play("QuickTransmute");Check(Self.Block==15,"Red Coat adds 5 block only to first transmutation");
            await Reset();await Relic("WorkshopLedger");await Add("AutomailStrike",PileType.Draw);await MaterialTo(3);for(var i=0;i<3;i++)await Play("QuickTransmute");Check(Hand==1,"Workshop Ledger draws on third transmutation");
            await Reset();await Relic("WinryToolkit");await MaterialTo(2);await Play("QuickTransmute");await Play("QuickTransmute");Check(player.PlayerCombatState!.Energy==5,"Winrys Toolkit adds 2 energy once per combat");
            await Reset();await Relic("UnfinishedPortrait");Self.SetCurrentHpInternal(36);await Engine.BeginTurn(ctx);Check(Self.CurrentHp==41 && Material==3,"Unfinished Portrait restores HP and material at half HP");Self.SetCurrentHpInternal(36);await Engine.BeginTurn(ctx);Check(Self.CurrentHp==36 && Material==3,"Unfinished Portrait does not repeat in same combat");
            await Reset();await Relic("EquivalentScale");await Add("StoneGuard",PileType.Draw);await MaterialTo(6);await Engine.BeginTurn(ctx);Check(Material==4 && Hand==1 && Engine.TransmutesTotal==0,"Equivalent Scale spends 2 without counting transmutation");await MaterialTo(0);await Engine.BeginTurn(ctx);Check(Material==1,"Equivalent Scale low-material branch grants 1");

            await Reset();await Play("NoCircleNeeded");await MaterialTo(3);for(var i=0;i<3;i++)await Play("QuickTransmute");Check(Material==2,"No Circle Needed refunds only first two transmutations");
            await Reset();await Play("Counterweight");await MaterialTo(1);await Play("QuickTransmute");Check(Self.GetPower<StrengthPower>()?.Amount==2,"Counterweight grants temporary strength");await Engine.BeforeSideTurnEnd(ctx,Self.Side,new[]{Self});Check((Self.GetPower<StrengthPower>()?.Amount??0)==0,"Temporary strength is removed at turn end");
            await Reset();await Play("ReinforcedFrame");await MaterialTo(1);await Play("QuickTransmute");Check(Self.Block==8,"Bulwark engine adds block per transmutation");
            Engine.MaterialSpentRemainder=7;Engine.TransmutesTotal=9;Engine.DecomposedThisTurn=true;
            var saved=SavedProperties.From(Engine)!;var restored=(AlchemyEnginePower)ModelDb.Power<AlchemyEnginePower>().ToMutable();saved.FillInternal(restored);
            Check(restored.MaterialSpentRemainder==7 && restored.TransmutesTotal==9 && restored.DecomposedThisTurn,"Custom engine saved properties round-trip");
            var tome=(DustyTome)ModelDb.Relic<DustyTome>().ToMutable();tome.SetupForPlayer(player);
            Check(tome.AncientCard==ContentModels.Card("AncientEquation").Id || tome.AncientCard==ContentModels.Card("PeoplesAlchemist").Id,"Dusty Tome offers an Edward ancient card");

            foreach(var id in Catalogue.Potions.Keys)
            {
                await Reset();foreach(var p in player.Potions.ToArray())await PotionCmd.Discard(p);
                var potion=ModelDb.AllPotions.Single(p=>p is SteelAlchemy.Game.Potions.AlchemyPotion a && a.ContentId==id).ToMutable();var obtained=await PotionCmd.TryToProcure(potion,player);Check(obtained.success,id+" inventory acquisition");
                await potion.OnUseWrapper(ctx,Self);
                Check(id switch{"MaterialVial"=>Material==5,"QuicksetMortar"=>Self.Block==12 && Self.GetPower<BlockNextTurnPower>()?.Amount==8,"PocketFoundry"=>Hand==4,_=>false},id+" actual potion effect and consumption");
                Check(!player.Potions.Contains(potion),id+" removed after use");
            }
            foreach(var spec in Catalogue.Cards.Values.Where(c=>c.Rarity!="Multiplayer"))
            foreach(var upgrade in new[]{false,true})
            foreach(var material in new[]{0,12})
            {
                Watchdog.Current?.Reset("Card matrix "+spec.Id);
                await Reset();await MaterialTo(material);await Play(spec.Id,upgrade);
                Check(Material is >=0 and <=12,$"Card matrix {spec.Id}{(upgrade?"+":"")} material={material}: executed without exception, bounded resource");
            }
            await Reset();await Relic("SilverPocketWatch");await MaterialTo(6);
            foreach(var id in new[]{"Deconstruct","QuickTransmute","RecastBlade","StoneRampart","EfficientHands"})await Add(id);
            Enemy.SetMaxHpInternal(50);Enemy.SetCurrentHpInternal(50);
            await QaDriver.Capture("03-combat-showcase");
            File.WriteAllText(Path.Combine(QaDriver.EvidenceRoot,"mechanics-PASS.txt"),$"{results.Count} assertions passed. Real combat API; QA-only controlled setup. Multiplayer network and long-run balance are not covered.");
        }
        catch(Exception ex){File.WriteAllText(Path.Combine(QaDriver.EvidenceRoot,"mechanics-FAIL.txt"),ex.ToString());await QaDriver.Capture("mechanics-failure");}
        ((SceneTree)Godot.Engine.GetMainLoop()).Quit(File.Exists(Path.Combine(QaDriver.EvidenceRoot,"mechanics-PASS.txt"))?0:1);
    }
}
