using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SteelAlchemy.Core;
using SteelAlchemy.Game.Cards;
using SteelAlchemy.Game.Powers;

namespace SteelAlchemy.Game;

public static class EffectRunner
{
    public static async Task ExecuteCard(PlayerChoiceContext ctx,AlchemyCard card,CardPlay play,EffectSpec[] effects,string prefix)
    {
        for(var i=0;i<effects.Length;i++)
        {
            if(CombatManager.Instance.IsOverOrEnding) return;
            var effect=effects[i];
            if(effect.Condition=="transmutedThisTurn" && (card.Owner.Creature.GetPower<AlchemyEnginePower>()?.TransmutesThisTurn ?? 0)==0) continue;
            await Execute(ctx,card.Owner,card,play,play.Target,effect,card.DynamicVars[prefix+i].IntValue);
        }
    }
    public static async Task Execute(PlayerChoiceContext ctx,Player owner,CardModel? card,CardPlay? play,Creature? target,EffectSpec effect,int amount)
    {
        if(CombatManager.Instance.IsOverOrEnding || owner.Creature.CombatState is not { } combat) return;
        var self=owner.Creature;
        var blockProps=card==null?ValueProp.Unpowered:ValueProp.Move;
        switch(effect.Op)
        {
            case "damage":
            case "damageAll":
                if(card==null || (effect.Op=="damage" && (target==null || target.IsDead))) return;
                var attack=DamageCmd.Attack(amount).FromCard(card,play).WithHitCount(effect.Hits);
                if(effect.Op=="damageAll") attack.TargetingAllOpponents(combat);
                else attack.Targeting(target!);
                await attack.Execute(ctx);
                break;
            case "block": await CreatureCmd.GainBlock(self,amount,blockProps,play); break;
            case "blockPerMaterial": await CreatureCmd.GainBlock(self,amount*Math.Min(effect.Cap,AlchemyEnginePower.Material(owner)),blockProps,play); break;
            case "material": await AlchemyEnginePower.Gain(ctx,owner,amount,card); break;
            case "draw": await CardPileCmd.Draw(ctx,amount,owner); break;
            case "energy": await PlayerCmd.GainEnergy(amount,owner); break;
            case "weak": if(target!=null && !target.IsDead) await PowerCmd.Apply<WeakPower>(ctx,target,amount,self,card); break;
            case "vulnerable": if(target!=null && !target.IsDead) await PowerCmd.Apply<VulnerablePower>(ctx,target,amount,self,card); break;
            case "vigor": await PowerCmd.Apply<VigorPower>(ctx,self,amount,self,card); break;
            case "blockNextTurn": await PowerCmd.Apply<BlockNextTurnPower>(ctx,self,amount,self,card); break;
            case "retainBlock": await PowerCmd.Apply<BlurPower>(ctx,self,amount,self,card); break;
            case "loseHp": await CreatureCmd.Damage(ctx,self,amount,ValueProp.Unblockable|ValueProp.Unpowered,self,card,play); break;
            case "heal": await CreatureCmd.Heal(self,amount); break;
            case "create": await CreateCards(owner,effect.Id!,amount); break;
            case "power": await PowerCmd.Apply(ctx,ContentModels.Power(effect.Id!).ToMutable(),self,amount,self,card); break;
            case "decompose": if(card!=null) await Decompose(ctx,owner,card,amount); break;
            case "reclaim": await Reclaim(ctx,owner,amount); break;
            case "chooseArmament":
                for(var i=0;i<amount && !CombatManager.Instance.IsOverOrEnding;i++)
                {
                    var options=new[]{"StoneLance","BindingChain","Spanner"}.Select(id=>combat.CreateCard(ContentModels.Card(id),owner)).ToArray();
                    var chosen=await CardSelectCmd.FromChooseACardScreen(ctx,options,owner);
                    if(chosen!=null) await CardPileCmd.AddGeneratedCardsToCombat([chosen],PileType.Hand,owner);
                }
                break;
            case "spendAllDamage":
                var spent=AlchemyEnginePower.Material(owner);
                if(spent>0 && card!=null && target!=null && !target.IsDead && await AlchemyEnginePower.Spend(ctx,owner,spent,card))
                    await DamageCmd.Attack(amount*spent).FromCard(card,play).Targeting(target).Execute(ctx);
                break;
            case "blockAllies":
                foreach(var p in combat.Players.Where(p=>!p.Creature.IsDead)) await CreatureCmd.GainBlock(p.Creature,amount,blockProps,play);
                break;
            case "blockAlly": if(target?.Player!=null && target!=self) await CreatureCmd.GainBlock(target,amount,blockProps,play); break;
            case "drawAlly": if(target?.Player is {} drawPlayer && drawPlayer!=owner) await CardPileCmd.Draw(ctx,amount,drawPlayer); break;
            case "vigorAlly": if(target?.Player!=null && target!=self) await PowerCmd.Apply<VigorPower>(ctx,target,amount,self,card); break;
            default: throw new InvalidOperationException($"Unknown alchemy operation: {effect.Op}");
        }
    }
    public static async Task CreateCards(Player owner,string id,int count)
    {
        if(count<=0 || CombatManager.Instance.IsOverOrEnding || owner.Creature.CombatState is not {} combat) return;
        var cards=Enumerable.Range(0,count).Select(_=>combat.CreateCard(ContentModels.Card(id),owner)).ToArray();
        await CardPileCmd.AddGeneratedCardsToCombat(cards,PileType.Hand,owner);
    }
    public static bool CanRecycle(CardModel card) => MaterialRules.CanRecycle(card.Type.ToString(),card.Rarity==CardRarity.Token);
    private static async Task Decompose(PlayerChoiceContext ctx,Player owner,CardModel source,int count)
    {
        var hand=owner.PlayerCombatState?.Hand;
        if(hand==null || count<=0) return;
        bool Filter(CardModel c) => c!=source && c.Owner==owner && CanRecycle(c);
        var available=hand.Cards.Count(Filter);
        if(available==0) return;
        var prefs=new CardSelectorPrefs(new MegaCrit.Sts2.Core.Localization.LocString("card_selection","STEELALCHEMY_DECOMPOSE"),0,Math.Min(available,count)) { Cancelable=true, RequireManualConfirmation=true };
        var selected=(await CardSelectCmd.FromHand(ctx,owner,prefs,Filter,source)).ToArray();
        var exhausted=0;
        foreach(var card in selected)
        {
            if(CombatManager.Instance.IsOverOrEnding) break;
            if(card.Pile?.Type!=PileType.Hand || !Filter(card)) continue;
            await CardCmd.Exhaust(ctx,card);
            if(card.Pile?.Type==PileType.Exhaust) exhausted++;
        }
        var engine=await AlchemyEnginePower.Ensure(ctx,owner);
        if(engine!=null) await engine.AfterDecomposed(ctx,exhausted,source);
    }
    private static async Task Reclaim(PlayerChoiceContext ctx,Player owner,int count)
    {
        var pile=owner.PlayerCombatState?.ExhaustPile;
        if(pile==null || count<=0) return;
        var available=pile.Cards.Where(CanRecycle).ToArray();
        if(available.Length==0) return;
        var prefs=new CardSelectorPrefs(new MegaCrit.Sts2.Core.Localization.LocString("card_selection","STEELALCHEMY_RECLAIM"),0,Math.Min(count,available.Length)) { Cancelable=true, RequireManualConfirmation=true };
        var selected=(await CardSelectCmd.FromSimpleGrid(ctx,available,owner,prefs)).ToArray();
        foreach(var card in selected)
            if(card.Owner==owner && card.Pile?.Type==PileType.Exhaust && CanRecycle(card) && !CombatManager.Instance.IsOverOrEnding)
                await CardPileCmd.Add(card,PileType.Hand,CardPilePosition.Top);
    }
}
