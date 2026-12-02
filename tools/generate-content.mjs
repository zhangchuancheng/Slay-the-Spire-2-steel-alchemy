import { mkdir, writeFile } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import path from 'node:path';
import { cards, startingDeck, materialCap } from '../content/cards.mjs';
import { powers } from '../content/powers.mjs';
import { relics, potions } from '../content/items.mjs';

const root = fileURLToPath(new URL('../', import.meta.url));
const target = path.join(root, 'src/SteelAlchemy');
const byCard = new Map(cards.map(c => [c.id,c]));
const byPower = new Map(powers.map(p => [p.id,p]));
function describeEffect(effect, key, lang) {
  const n = `{${key}:diff()}`;
  const zh = lang === 'zhs';
  const texts = {
    damage: [ `造成${n}点伤害${effect.hits > 1 ? `，共${effect.hits}次` : ''}。`, `Deal ${n} damage${effect.hits > 1 ? ` ${effect.hits} times` : ''}.` ],
    damageAll: [ `对所有敌人造成${n}点伤害${effect.hits > 1 ? `，共${effect.hits}次` : ''}。`, `Deal ${n} damage to ALL enemies${effect.hits > 1 ? ` ${effect.hits} times` : ''}.` ],
    block: [`获得${n}点格挡。`,`Gain ${n} Block.`],
    material: [`获得${n}材料。`,`Gain ${n} Material.`],
    decompose: [`[gold]分解[/gold]最多${n}张其他手牌。`,`[gold]Decompose[/gold] up to ${n} other cards in your hand.`],
    draw: [`抽${n}张牌。`,`Draw ${n} cards.`],
    weak: [`给予${n}层虚弱。`,`Apply ${n} Weak.`],
    vulnerable: [`给予${n}层易伤。`,`Apply ${n} Vulnerable.`],
    vigor: [`获得${n}点活力。`,`Gain ${n} Vigor.`],
    energy: [`获得${n}点能量。`,`Gain ${n} Energy.`],
    loseHp: [`失去${n}点生命。`,`Lose ${n} HP.`],
    heal: [`回复${n}点生命。`,`Heal ${n} HP.`],
    blockNextTurn: [`下回合开始时获得${n}点格挡。`,`Gain ${n} Block at the start of your next turn.`],
    retainBlock: [`下回合开始时保留格挡。`,`Keep your Block at the start of your next turn.`],
    blockPerMaterial: [`每拥有1材料，获得${n}点格挡，最多计算${effect.cap}材料。`,`Gain ${n} Block per Material, counting up to ${effect.cap} Material.`],
    reclaim: [`将消耗牌堆中最多${n}张非衍生攻击牌或技能牌移回手牌。`,`Return up to ${n} non-Token Attacks or Skills from your Exhaust pile to your hand.`],
    chooseArmament: [`从石枪、锁链和扳手中选择${n}次，将所选牌加入手牌。`,`Choose ${n} times from Stone Lance, Binding Chain and Spanner. Add your choices to your hand.`],
    spendAllDamage: [`消耗所有材料，每消耗1材料造成${n}点伤害。`,`Spend ALL Material. Deal ${n} damage per Material spent.`],
    blockAllies: [`所有玩家获得${n}点格挡。`,`ALL players gain ${n} Block.`],
    blockAlly: [`给予一名队友${n}点格挡。`,`Give an ally ${n} Block.`],
    drawAlly: [`一名队友抽${n}张牌。`,`An ally draws ${n} cards.`],
    vigorAlly: [`给予一名队友${n}点活力。`,`Give an ally ${n} Vigor.`]
  };
  let text;
  if (effect.op === 'create') {
    const name = byCard.get(effect.id).name[lang];
    text = zh ? `将${n}张[gold]${name}[/gold]加入手牌。` : `Add ${n} [gold]${name}[/gold] to your hand.`;
  } else if (effect.op === 'power') {
    const p = byPower.get(effect.id);
    text = (zh ? p.zhText : p.enText).replaceAll('{Amount}',n);
  } else {
    if (!texts[effect.op]) throw new Error(`No text for ${effect.op}`);
    text = texts[effect.op][zh ? 0 : 1];
  }
  if (effect.condition === 'transmutedThisTurn') text = (zh ? '若本回合已完成炼成，' : 'If you Transmuted this turn, ') + text;
  return text;
}
function describe(c, lang) {
  const sections = c.effects.map((e,i) => describeEffect(e,`V${i}`,lang));
  if (c.transmute) sections.push((lang === 'zhs' ? '[gold]炼成 {Forge:diff()}[/gold]：' : '[gold]Transmute {Forge:diff()}[/gold]: ') + c.transmute.effects.map((e,i) => describeEffect(e,`T${i}`,lang)).join(' '));
  if (c.ethereal) sections.push(lang === 'zhs' ? '[gold]虚无。[/gold]' : '[gold]Ethereal.[/gold]');
  if (c.exhaust) sections.push(lang === 'zhs' ? '[gold]消耗。[/gold]' : '[gold]Exhaust.[/gold]');
  return sections.join('\n');
}
const enriched = cards.map(c => ({...c, description: {zhs:describe(c,'zhs'),eng:describe(c,'eng')}}));
const slug=id=>'STEELALCHEMY-'+id.replace(/([a-z0-9])([A-Z])/g,'$1_$2').toUpperCase();
for(const lang of ['eng','zhs']) {
  const zh=lang==='zhs', folder=path.join(target,'SteelAlchemy/localization',lang);
  await mkdir(folder,{recursive:true});
  const tables={cards:{},relics:{},powers:{},potions:{},characters:{},card_selection:{},static_hover_tips:{},ancients:{}};
  function entries(table,id,values){for(const [key,value] of Object.entries(values)) tables[table][`${slug(id)}.${key}`]=value;}
  for(const c of enriched) entries('cards',c.id,{title:c.name[lang],description:c.description[lang]});
  for(const r of relics) entries('relics',r.id,{title:zh?r.zh:r.en,description:zh?r.zhText:r.enText,flavor:zh?r.flavor:''});
  for(const p of powers) entries('powers',p.id+'Power',{title:zh?p.zh:p.en,description:zh?p.zhText:p.enText,smartDescription:zh?p.zhText:p.enText});
  for(const p of potions) entries('potions',p.id,{title:zh?p.zh:p.en,description:p.effects.map((e,i)=>describeEffect(e,'V'+i,lang)).join('\n')});
  const character=zh ? {
    title:'爱德华',titleObject:'爱德华',description:'钢之炼金术师。\n分解手牌积攒材料，炼成武器与防壁，寻找自己的等价交换。',pronounObject:'他',pronounSubject:'他',pronounPossessive:'他的',possessiveAdjective:'他的',aromaPrinciple:'钢铁与粉笔','banter.alive.endTurnPing':'我的准备完成了。','banter.dead.endTurnPing':'还没结束……',eventDeathPrevention:'用最后的材料撑住了！',goldMonologue:'旅费可不能乱花。',cardsModifierTitle:'爱德华的卡牌',cardsModifierDescription:'使用爱德华的卡牌。'
  } : {
    title:'Edward',titleObject:'Edward',description:'The Fullmetal Alchemist.\nDecompose cards for Material, then Transmute it into weapons and walls.',pronounObject:'him',pronounSubject:'he',pronounPossessive:'his',possessiveAdjective:'his',aromaPrinciple:'Steel and chalk','banter.alive.endTurnPing':'Ready when you are.','banter.dead.endTurnPing':'Not over yet...',eventDeathPrevention:'One last transmutation!',goldMonologue:'We still need travel money.',cardsModifierTitle:'Edwards Cards',cardsModifierDescription:'Use Edwards card pool.'
  };
  entries('characters','Edward',character);
  const architect='THE_ARCHITECT.talk.STEELALCHEMY-EDWARD.0';
  tables.ancients[architect+'-0r.ancient']=zh?'你拆解了我的试炼，又把它们拼成了自己的道路。':'You took my trials apart, and built your own road from the pieces.';
  tables.ancients[architect+'-1r.char']=zh?'材料不是凭空来的。一路上帮过我的人，我一个都不会忘。':'Nothing comes from nothing. I remember everyone who helped me get here.';
  tables.ancients[architect+'-2r.ancient']=zh?'那么，让我看看这双手最后能创造什么。':'Then show me what those hands can create.';
  tables.ancients[architect+'-endattack']='Both';
  const neow='NEOW.talk.STEELALCHEMY-EDWARD.0';
  tables.ancients[neow+'-0r.ancient']=zh?'你的身体……付出过代价。':'Your body... has paid a price.';
  tables.ancients[neow+'-1r.char']=zh?'所以这次，我会找到不牺牲任何人的办法。':'Then this time, I will find a way that sacrifices no one.';
  tables.card_selection.STEELALCHEMY_DECOMPOSE=zh?'选择要分解的攻击牌或技能牌（可取消；衍生牌除外）':'Choose Attacks or Skills to Decompose (optional; no Tokens)';
  tables.card_selection.STEELALCHEMY_RECLAIM=zh?'选择要从消耗牌堆回收的牌（可取消）':'Choose cards to return from Exhaust (optional)';
  tables.static_hover_tips['STEELALCHEMY_DECOMPOSE.title']=zh?'分解':'Decompose';
  tables.static_hover_tips['STEELALCHEMY_DECOMPOSE.description']=zh?'选择其他攻击牌或技能牌并消耗，每张获得1材料。可以取消。衍生牌不可分解；其他消耗效果不算分解。材料上限12，满额时仍可分解。':'Choose other non-Token Attacks or Skills in hand and Exhaust them. Gain 1 Material each. Optional. Other Exhaust effects do not count. Material caps at 12; you may still Decompose at the cap.';
  tables.static_hover_tips['STEELALCHEMY_TRANSMUTE.title']=zh?'炼成':'Transmute';
  tables.static_hover_tips['STEELALCHEMY_TRANSMUTE.description']=zh?'先结算基础效果。材料足够时自动支付所需材料，结算额外效果；不足时只结算基础效果。':'Resolve the base effects first. If you have enough Material, automatically spend the stated amount for the bonus effects. Otherwise, resolve only the base effects.';
  for(const [name,values] of Object.entries(tables)) await writeFile(path.join(folder,name+'.json'),JSON.stringify(values,null,2)+'\n');
}
await mkdir(path.join(target,'Generated'),{recursive:true});
await writeFile(path.join(target,'Generated/catalogue.json'),JSON.stringify({cards:enriched,powers,relics,potions,startingDeck,materialCap},null,2)+'\n');
const generated = '// Generated from content/*.mjs by tools/generate-content.mjs.\n';
await writeFile(path.join(target,'Generated/Cards.g.cs'), generated + 'namespace SteelAlchemy.Game.Cards;\n\n' + cards.map(c=>`public sealed class ${c.id}() : AlchemyCard("${c.id}")${c.rarity==='Ancient'?', BaseLib.Abstracts.ITomeCard':''};`).join('\n')+'\n');
await writeFile(path.join(target,'Generated/Powers.g.cs'), generated + 'namespace SteelAlchemy.Game.Powers;\n\n' + powers.filter(p=>p.id!=='Material').map(p=>`public sealed class ${p.id}Power() : AlchemyPower("${p.id}");`).join('\n')+'\n');
await writeFile(path.join(target,'Generated/Relics.g.cs'), generated + 'namespace SteelAlchemy.Game.Relics;\n\n' + relics.map(r=>`public sealed class ${r.id}() : AlchemyRelic("${r.id}");`).join('\n')+'\n');
await writeFile(path.join(target,'Generated/Potions.g.cs'), generated + 'namespace SteelAlchemy.Game.Potions;\n\n' + potions.map(p=>`public sealed class ${p.id}() : AlchemyPotion("${p.id}");`).join('\n')+'\n');
const plainDescription = (c, level) => c.description.zhs.replace(/\{([VT])(\d+):diff\(\)\}/g,(_,prefix,n)=>(prefix==='V'?c.effects:c.transmute.effects)[Number(n)].amount[level]).replace(/\{Forge:diff\(\)\}/g,()=>c.transmute.cost[level]).replace(/\[\/?gold\]/g,'').replaceAll('\n',' ');
const doc = '# 爱德华卡牌图鉴\n\n由内容源自动生成。数值为开发基线，实际验收记录另见开发记录。\n\n| 卡牌 | 稀有度 | 费用（升级） | 基础效果 | 升级效果 |\n|---|---|---|---|---|\n'+enriched.map(c=>`| ${c.name.zhs} | ${c.rarity} | ${c.cost[0]}（${c.cost[1]}） | ${plainDescription(c,0)} | ${plainDescription(c,1)} |`).join('\n')+'\n\n## 遗物\n\n'+relics.map(r=>`- **${r.zh}**（${r.rarity}）：${r.zhText}`).join('\n')+'\n\n## 药水\n\n'+potions.map(p=>`- **${p.zh}**：${p.zhText}`).join('\n')+'\n';
await writeFile(path.join(root,'docs/CARD_CATALOGUE.md'),doc);
console.log(`Generated ${cards.length} cards, ${powers.length} powers, ${relics.length} relics and ${potions.length} potions.`);
