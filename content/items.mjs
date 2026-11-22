export const relics = [
  { id: 'SilverPocketWatch', rarity: 'Starter', zh: '银怀表', en: 'Silver Pocket Watch', zhText: '战斗开始时获得2材料。每回合第一次成功分解时，额外获得1材料。', enText: 'At the start of combat, gain 2 Material. After your first successful Decomposition each turn, gain 1 extra Material.', flavor: '记住出发的理由。' },
  { id: 'SpareBolt', rarity: 'Common', zh: '备用螺栓', en: 'Spare Bolt', zhText: '每打出5张攻击牌，获得2材料。计数在战斗结束时重置。', enText: 'Every 5 Attacks you play, gain 2 Material. Resets after combat.', flavor: '再复杂的机械铠，也少不了这一颗。' },
  { id: 'MaintenanceOil', rarity: 'Common', zh: '机械铠保养油', en: 'Maintenance Oil', zhText: '每回合第一次打出衍生牌时，获得3点格挡。', enText: 'The first time you play a Token card each turn, gain 3 Block.', flavor: '把咔哒声留给敌人。' },
  { id: 'TravelWrench', rarity: 'Common', zh: '旅行扳手', en: 'Travel Wrench', zhText: '每场战斗胜利后，回复2点生命。', enText: 'After each combat victory, heal 2 HP.', flavor: '修好机械铠，然后继续走。' },
  { id: 'AlchemistsChalk', rarity: 'Common', zh: '炼金粉笔', en: 'Alchemists Chalk', zhText: '每场战斗第一次成功分解后，抽2张牌。', enText: 'After your first successful Decomposition each combat, draw 2 cards.', flavor: '掌握原理，比记住图形更重要。' },
  { id: 'ArmorerGloves', rarity: 'Uncommon', zh: '铠匠手套', en: 'Armorer Gloves', zhText: '每次炼成实际消耗至少3材料后，获得4点活力。', enText: 'After a Transmutation spends at least 3 Material, gain 4 Vigor.', flavor: '厚皮革上满是新旧交错的灼痕。' },
  { id: 'BrothersSketch', rarity: 'Uncommon', zh: '兄弟的草图', en: 'Brothers Sketch', zhText: '若上回合既打出过攻击牌也打出过技能牌，本回合开始时将1张重构粉尘加入手牌。', enText: 'At turn start, if you played both an Attack and a Skill last turn, add 1 Reconstruction Dust to your hand.', flavor: '两个人画出的答案。' },
  { id: 'RedCoat', rarity: 'Uncommon', zh: '红色长衣', en: 'Red Coat', zhText: '每回合第一次成功炼成后，获得5点格挡。', enText: 'After your first successful Transmutation each turn, gain 5 Block.', flavor: '鲜明的颜色，也是一种承诺。' },
  { id: 'WorkshopLedger', rarity: 'Uncommon', zh: '工坊账本', en: 'Workshop Ledger', zhText: '每成功炼成3次，抽1张牌。计数在战斗结束时重置。', enText: 'After every 3 successful Transmutations, draw 1 card. Resets after combat.', flavor: '材料去向，一笔也不能糊涂。' },
  { id: 'WinryToolkit', rarity: 'Rare', zh: '温莉的工具箱', en: 'Winrys Toolkit', zhText: '每场战斗第一次成功炼成后，获得2点能量。', enText: 'After your first successful Transmutation each combat, gain 2 Energy.', flavor: '有人把你的下一次出发，提前准备好了。' },
  { id: 'UnfinishedPortrait', rarity: 'Rare', zh: '未完成的合照', en: 'Unfinished Portrait', zhText: '每场战斗限一次：回合开始时，若生命不高于最大生命的一半，回复5点生命并获得3材料。', enText: 'Once per combat, at turn start, if your HP is at or below half of maximum, heal 5 HP and gain 3 Material.', flavor: '空着的位置，总有一天会补上。' },
  { id: 'EquivalentScale', rarity: 'Shop', zh: '等价天平', en: 'Equivalent Scale', zhText: '回合开始时，若至少拥有6材料，消耗2材料并抽1张牌；否则获得1材料。此消耗不视为炼成。', enText: 'At turn start, if you have at least 6 Material, spend 2 Material and draw 1 card. Otherwise, gain 1 Material. This is not a Transmutation.', flavor: '天平两端，都有值得保留的东西。' }
];

export const potions = [
  { id: 'MaterialVial', rarity: 'Common', zh: '材料试剂', en: 'Material Vial', zhText: '获得5材料。', enText: 'Gain 5 Material.', effects: [{ op: 'material', amount: [5, 5] }] },
  { id: 'QuicksetMortar', rarity: 'Uncommon', zh: '速凝石浆', en: 'Quickset Mortar', zhText: '获得12点格挡。下回合开始时获得8点格挡。', enText: 'Gain 12 Block. Gain 8 Block at the start of your next turn.', effects: [{ op: 'block', amount: [12, 12] }, { op: 'blockNextTurn', amount: [8, 8] }] },
  { id: 'PocketFoundry', rarity: 'Rare', zh: '便携熔炉', en: 'Pocket Foundry', zhText: '将2张炼成短刃和2张炼成圆盾加入手牌。', enText: 'Add 2 Alchemy Blades and 2 Alchemy Bucklers to your hand.', effects: [{ op: 'create', id: 'AlchemyBlade', amount: [2, 2] }, { op: 'create', id: 'AlchemyBuckler', amount: [2, 2] }] }
];
