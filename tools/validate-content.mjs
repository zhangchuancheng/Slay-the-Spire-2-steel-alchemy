import assert from 'node:assert/strict';
import { cards, startingDeck, materialCap } from '../content/cards.mjs';
import { powers } from '../content/powers.mjs';
import { relics, potions } from '../content/items.mjs';

const supportedOps = new Set(['damage','damageAll','block','decompose','material','vulnerable','weak','draw','blockNextTurn','create','vigor','power','retainBlock','blockPerMaterial','reclaim','energy','chooseArmament','loseHp','heal','spendAllDamage','blockAllies','blockAlly','drawAlly','vigorAlly']);
const cardById = new Map(cards.map(c => [c.id, c]));
const powerById = new Map(powers.map(p => [p.id, p]));
const count = rarity => cards.filter(c => c.rarity === rarity).length;
assert.deepEqual(['Basic','Common','Uncommon','Rare','Token','Ancient','Multiplayer'].map(count), [4,24,28,16,6,2,4]);
assert.equal(cardById.size, cards.length, 'Duplicate card IDs');
assert.equal(relics.length, 12);
assert.equal(potions.length, 3);
assert.equal(new Set(relics.map(r => r.id)).size, relics.length);
assert.equal(relics.filter(r => r.rarity === 'Starter').length, 1);
assert.equal(Object.values(startingDeck).reduce((a,b) => a+b, 0), 10);
assert.equal(materialCap, 12);
for (const [id, copies] of Object.entries(startingDeck)) {
  assert.equal(cardById.get(id)?.rarity, 'Basic', id);
  assert.ok(Number.isInteger(copies) && copies > 0);
}
const checkAmount = (amount, label) => {
  assert.ok(Array.isArray(amount) && amount.length === 2, label);
  for (const n of amount) assert.ok(Number.isInteger(n) && n >= 0 && n <= 100, `${label}: ${n}`);
};
const checkEffect = (effect, owner) => {
  assert.ok(supportedOps.has(effect.op), `${owner}: unsupported ${effect.op}`);
  checkAmount(effect.amount, `${owner}.${effect.op}`);
  if (effect.op === 'create') assert.equal(cardById.get(effect.id)?.rarity, 'Token', `${owner}: bad generated card`);
  if (effect.op === 'power') assert.ok(powerById.has(effect.id), `${owner}: unknown power ${effect.id}`);
  if (effect.hits !== undefined) assert.ok(Number.isInteger(effect.hits) && effect.hits >= 1 && effect.hits <= 5);
  if (effect.condition !== undefined) assert.equal(effect.condition, 'transmutedThisTurn');
};
for (const c of cards) {
  assert.match(c.id, /^[A-Z][A-Za-z0-9]+$/);
  assert.ok(c.name.zhs && c.name.eng, c.id);
  assert.ok(['Attack','Skill','Power'].includes(c.type));
  assert.ok(['Enemy','Self','AllEnemies','Ally'].includes(c.target));
  checkAmount(c.cost, `${c.id}.cost`);
  assert.ok(c.cost.every(n => n <= 3), `${c.id}: cost outside design budget`);
  for (const effect of c.effects) checkEffect(effect, c.id);
  if (c.transmute) {
    checkAmount(c.transmute.cost, `${c.id}.transmute`);
    assert.ok(c.transmute.cost.every(n => n > 0 && n <= materialCap));
    assert.ok(c.transmute.effects.length > 0);
    for (const effect of c.transmute.effects) checkEffect(effect, c.id);
  }
  assert.ok(c.effects.length || c.transmute, `${c.id}: no effects`);
  if (c.rarity === 'Token') assert.ok(c.exhaust && c.ethereal, `${c.id}: generated cards must expire`);
  const ops = [...c.effects, ...(c.transmute?.effects ?? [])];
  if (ops.some(e => ['energy','reclaim','heal','spendAllDamage'].includes(e.op))) assert.ok(c.exhaust, `${c.id}: unbounded resource loop risk`);
}
for (const p of potions) for (const e of p.effects) checkEffect(e, p.id);
for (const arch of ['automail','bulwark','cycle']) {
  const pool = cards.filter(c => c.archetype === arch && ['Common','Uncommon','Rare'].includes(c.rarity));
  assert.ok(pool.length >= 15, `${arch}: insufficient reward pool`);
  assert.ok(pool.some(c => c.rarity === 'Common'));
  assert.ok(pool.some(c => c.rarity === 'Rare'));
  assert.ok(pool.some(c => c.type === 'Power'));
}
console.log(JSON.stringify({status:'content-valid', cards:cards.length, regularCards:72, relics:relics.length, potions:potions.length, powers:powers.length, startingDeckSize:10}, null, 2));
