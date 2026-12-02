using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Cards;

namespace SteelAlchemy.Game.Powers;

// One mutable instance belongs to one player for one combat. Saved fields survive combat reloads.
public sealed class AlchemyEnginePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override bool IsVisibleInternal => false;
    [SavedProperty] public int Turns { get; set; }
    [SavedProperty] public int TransmutesThisTurn { get; set; }
    [SavedProperty] public int LastTurnTransmutes { get; set; }
    [SavedProperty] public int TransmutesTotal { get; set; }
    [SavedProperty] public int MaterialSpentRemainder { get; set; }
    [SavedProperty] public int AttacksTotal { get; set; }
    [SavedProperty] public int TemporaryStrength { get; set; }
    [SavedProperty] public bool DecomposedThisTurn { get; set; }
    [SavedProperty] public bool DecomposedThisCombat { get; set; }
    [SavedProperty] public bool PlayedAttack { get; set; }
    [SavedProperty] public bool PlayedSkill { get; set; }
    [SavedProperty] public bool HandsTriggered { get; set; }
    [SavedProperty] public bool GeneratedTriggered { get; set; }
    [SavedProperty] public bool GeneratedAttackTriggered { get; set; }
    [SavedProperty] public bool PortraitTriggered { get; set; }

    private Player Player => Owner.Player!;
    private int Level(string id) => Owner.Powers.OfType<AlchemyPower>().Where(p=>p.ContentId==id).Sum(p=>p.Amount);
    private bool HasRelic(string id) => Player.Relics.OfType<SteelAlchemy.Game.Relics.AlchemyRelic>().Any(r=>r.ContentId==id);
    public static int Material(Player player) => Math.Clamp(player.Creature.GetPower<MaterialPower>()?.Amount ?? 0,0,MaterialRules.Maximum);
    public static async Task<AlchemyEnginePower?> Ensure(PlayerChoiceContext ctx,Player player)
    {
        return player.Creature.GetPower<AlchemyEnginePower>() ?? await PowerCmd.Apply<AlchemyEnginePower>(ctx,player.Creature,1,player.Creature,null,true);
    }
    public static async Task Gain(PlayerChoiceContext ctx,Player player,int amount,CardModel? source=null)
    {
        if(amount<=0 || CombatManager.Instance.IsEnding) return;
        var change=MaterialRules.Gain(Material(player),amount);
        if(change.Applied==0) return;
        var power=await PowerCmd.Apply<MaterialPower>(ctx,player.Creature,change.Applied,player.Creature,source);
        if(power is { Amount: > MaterialRules.Maximum }) power.SetAmount(MaterialRules.Maximum);
    }
    public static async Task<bool> Spend(PlayerChoiceContext ctx,Player player,int cost,CardModel? source=null)
    {
        if(CombatManager.Instance.IsOverOrEnding) return false;
        var payment=MaterialRules.Pay(Material(player),cost);
        if(!payment.Paid) return false;
        var power=player.Creature.GetPower<MaterialPower>();
        if(power==null) return false;
        // Resource deductions are exact and cannot be multiplied by buff application modifiers.
        power.SetAmount(payment.Remaining);
        if(payment.Remaining==0) await PowerCmd.Remove(power);
        return true;
    }
    public static async Task<bool> TryTransmute(PlayerChoiceContext ctx,Player player,int cost,CardModel source)
    {
        var engine=await Ensure(ctx,player);
        if(engine==null || !await Spend(ctx,player,cost,source)) return false;
        engine.TransmutesThisTurn++;
        engine.TransmutesTotal++;
        return true;
    }
    public static async Task CompleteTransmutation(PlayerChoiceContext ctx,Player player,int spent,CardModel source)
    {
        var engine=player.Creature.GetPower<AlchemyEnginePower>();
        if(engine!=null && !CombatManager.Instance.IsOverOrEnding) await engine.AfterTransmuted(ctx,spent,source);
    }
    public async Task AfterDecomposed(PlayerChoiceContext ctx,int count,CardModel source)
    {
        if(count<=0) return;
        var firstTurn=!DecomposedThisTurn;
        var firstCombat=!DecomposedThisCombat;
        DecomposedThisTurn=true;
        DecomposedThisCombat=true;
        await Gain(ctx,Player,count,source);
        if(firstTurn)
        {
            await Gain(ctx,Player,Level("EfficientHands")+(HasRelic("SilverPocketWatch")?1:0),source);
            if(Level("ClosedLoop")>0) await CardPileCmd.Draw(ctx,Level("ClosedLoop"),Player);
        }
        if(firstCombat && HasRelic("AlchemistsChalk")) await CardPileCmd.Draw(ctx,2,Player);
    }
    private async Task AfterTransmuted(PlayerChoiceContext ctx,int spent,CardModel source)
    {
        if(TransmutesThisTurn==1)
        {
            var temporary=Level("Counterweight");
            if(temporary>0)
            {
                TemporaryStrength+=temporary;
                await PowerCmd.Apply<StrengthPower>(ctx,Owner,temporary,Owner,source);
            }
            if(Level("FieldWorkshop")>0) await EffectRunner.CreateCards(Player,"Spanner",Level("FieldWorkshop"));
            if(Level("AncientEquation")>0) await PlayerCmd.GainEnergy(Level("AncientEquation"),Player);
            if(HasRelic("RedCoat")) await CreatureCmd.GainBlock(Owner,5,ValueProp.Unpowered,null);
        }
        if(TransmutesThisTurn<=2) await Gain(ctx,Player,MaterialRules.Refund(spent,Level("NoCircleNeeded")),source);
        if(Level("ReinforcedFrame")>0) await CreatureCmd.GainBlock(Owner,Level("ReinforcedFrame"),ValueProp.Unpowered,null);
        if(Level("MasterworkArm")>0) await PowerCmd.Apply<VigorPower>(ctx,Owner,Level("MasterworkArm"),Owner,source);
        if(Level("PhilosophersRefusal")>0)
        {
            MaterialSpentRemainder+=spent;
            while(MaterialSpentRemainder>=8 && !CombatManager.Instance.IsOverOrEnding)
            {
                MaterialSpentRemainder-=8;
                await CardPileCmd.Draw(ctx,1,Player);
                await CreatureCmd.GainBlock(Owner,Level("PhilosophersRefusal"),ValueProp.Unpowered,null);
            }
        }
        if(spent>=3 && HasRelic("ArmorerGloves")) await PowerCmd.Apply<VigorPower>(ctx,Owner,4,Owner,source);
        if(TransmutesTotal%3==0 && HasRelic("WorkshopLedger")) await CardPileCmd.Draw(ctx,1,Player);
        if(TransmutesTotal==1 && HasRelic("WinryToolkit")) await PlayerCmd.GainEnergy(2,Player);
    }

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext ctx,Player player) => player==Player ? BeginTurn(ctx) : Task.CompletedTask;
    public async Task BeginTurn(PlayerChoiceContext ctx)
    {
        var priorBoth=PlayedAttack && PlayedSkill;
        LastTurnTransmutes=TransmutesThisTurn;
        TransmutesThisTurn=0;
        DecomposedThisTurn=false;
        PlayedAttack=false;
        PlayedSkill=false;
        HandsTriggered=false;
        GeneratedTriggered=false;
        GeneratedAttackTriggered=false;
        Turns++;
        var counter=Owner.Powers.OfType<AlchemyPower>().FirstOrDefault(p=>p.ContentId=="CounterGuard");
        if(counter!=null) await PowerCmd.Remove(counter);
        if(Turns==1 && HasRelic("SilverPocketWatch")) await Gain(ctx,Player,2);
        if(LastTurnTransmutes>0 && Level("NorthernFortress")>0) await CreatureCmd.GainBlock(Owner,Level("NorthernFortress"),ValueProp.Unpowered,null);
        await Gain(ctx,Player,Level("AlchemyWithoutSacrifice"));
        if(priorBoth && HasRelic("BrothersSketch")) await EffectRunner.CreateCards(Player,"ReconstructionDust",1);
        if(!PortraitTriggered && HasRelic("UnfinishedPortrait") && Owner.CurrentHp*2<=Owner.MaxHp)
        {
            PortraitTriggered=true;
            await CreatureCmd.Heal(Owner,5);
            await Gain(ctx,Player,3);
        }
        if(HasRelic("EquivalentScale"))
        {
            if(Material(Player)>=6 && await Spend(ctx,Player,2)) await CardPileCmd.Draw(ctx,1,Player);
            else await Gain(ctx,Player,1);
        }
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext ctx,CardPlay play)
    {
        if(play.Card.Owner!=Player) return;
        var generated=play.Card.Rarity==CardRarity.Token;
        if(generated && !GeneratedTriggered)
        {
            GeneratedTriggered=true;
            if(HasRelic("MaintenanceOil")) await CreatureCmd.GainBlock(Owner,3,ValueProp.Unpowered,null);
        }
        if(play.Card.Type==CardType.Attack)
        {
            PlayedAttack=true;
            AttacksTotal++;
            if(AttacksTotal%5==0 && HasRelic("SpareBolt")) await Gain(ctx,Player,2);
            if(generated && !GeneratedAttackTriggered)
            {
                GeneratedAttackTriggered=true;
                await Gain(ctx,Player,Level("TemperedAutomail"));
            }
        }
        if(play.Card.Type==CardType.Skill) PlayedSkill=true;
        if(PlayedAttack && PlayedSkill && !HandsTriggered)
        {
            HandsTriggered=true;
            await Gain(ctx,Player,Level("HumanHands"));
        }
    }
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext ctx,CombatSide side,IEnumerable<Creature> participants)
    {
        if(side!=Owner.Side || !participants.Contains(Owner)) return;
        if(Material(Player)>=4 && Level("FortressBlueprint")>0) await CreatureCmd.GainBlock(Owner,Level("FortressBlueprint"),ValueProp.Unpowered,null);
        if(Material(Player)==0) await Gain(ctx,Player,Level("LawOfConservation"));
        if(TemporaryStrength>0)
        {
            var remove=TemporaryStrength;
            TemporaryStrength=0;
            await PowerCmd.Apply<StrengthPower>(ctx,Owner,-remove,Owner,null);
        }
    }
    public override async Task AfterDamageReceived(PlayerChoiceContext ctx,Creature target,DamageResult result,ValueProp props,Creature? dealer,CardModel? cardSource)
    {
        if(target!=Owner || dealer==null || !props.IsPoweredAttack() || result.UnblockedDamage<=0 || Level("CounterGuard")<=0) return;
        await CreatureCmd.Damage(ctx,dealer,Level("CounterGuard"),ValueProp.Unpowered|ValueProp.SkipHurtAnim,Owner,null,null);
    }
}
