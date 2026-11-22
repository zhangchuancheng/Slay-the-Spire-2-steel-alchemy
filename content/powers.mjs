export const powers = [
  { id: 'Material', zh: '材料', en: 'Material', kind: 'resource', zhText: '炼成所需的资源。上限12，跨回合保留，战斗结束时清空。', enText: 'Resource for Transmutation. Maximum 12. Persists between turns and resets after combat.' },
  { id: 'CounterGuard', zh: '反击架势', en: 'Counter Guard', kind: 'temporary', zhText: '本回合每次受到攻击伤害，对攻击者造成{Amount}点伤害。下个回合开始时失去此效果。', enText: 'When you take attack damage, deal {Amount} damage to the attacker. Removed at the start of your next turn.' },
  { id: 'Counterweight', zh: '配重调校', en: 'Counterweight', kind: 'permanent', zhText: '每回合第一次炼成后，获得{Amount}点力量，回合结束时失去。', enText: 'After your first Transmutation each turn, gain {Amount} Strength this turn.' },
  { id: 'TemperedAutomail', zh: '淬炼机械铠', en: 'Tempered Automail', kind: 'permanent', zhText: '每回合第一次打出衍生攻击牌时，获得{Amount}材料。', enText: 'The first time you play a generated Attack each turn, gain {Amount} Material.' },
  { id: 'ReinforcedFrame', zh: '加固骨架', en: 'Reinforced Frame', kind: 'permanent', zhText: '每次成功炼成后，获得{Amount}点格挡。', enText: 'After each successful Transmutation, gain {Amount} Block.' },
  { id: 'FortressBlueprint', zh: '堡垒蓝图', en: 'Fortress Blueprint', kind: 'permanent', zhText: '回合结束时，若至少拥有4材料，获得{Amount}点格挡。', enText: 'At the end of your turn, if you have at least 4 Material, gain {Amount} Block.' },
  { id: 'EfficientHands', zh: '熟练双手', en: 'Efficient Hands', kind: 'permanent', zhText: '每回合第一次成功分解时，额外获得{Amount}材料。', enText: 'After your first successful Decomposition each turn, gain {Amount} extra Material.' },
  { id: 'ClosedLoop', zh: '闭合循环', en: 'Closed Loop', kind: 'permanent', zhText: '每回合第一次成功分解后，抽{Amount}张牌。', enText: 'After your first successful Decomposition each turn, draw {Amount} cards.' },
  { id: 'FieldWorkshop', zh: '战地工坊', en: 'Field Workshop', kind: 'permanent', zhText: '每回合第一次成功炼成后，将{Amount}张维修扳手加入手牌。', enText: 'After your first successful Transmutation each turn, add {Amount} Spanners to your hand.' },
  { id: 'NoCircleNeeded', zh: '无阵炼成', en: 'No Circle Needed', kind: 'permanent', zhText: '每回合前2次成功炼成后，返还{Amount}材料，最多返还该次炼成的实际消耗。', enText: 'After your first 2 Transmutations each turn, refund {Amount} Material, up to the amount spent.' },
  { id: 'PhilosophersRefusal', zh: '拒绝贤者之石', en: 'Refuse the Stone', kind: 'permanent', zhText: '每通过炼成累计消耗8材料，抽1张牌并获得{Amount}点格挡。', enText: 'For every 8 Material spent on Transmutation, draw 1 card and gain {Amount} Block.' },
  { id: 'MasterworkArm', zh: '机械铠杰作', en: 'Masterwork Arm', kind: 'permanent', zhText: '每次成功炼成后，获得{Amount}点活力。', enText: 'After each successful Transmutation, gain {Amount} Vigor.' },
  { id: 'LawOfConservation', zh: '守恒定律', en: 'Law of Conservation', kind: 'permanent', zhText: '回合结束时，若没有材料，获得{Amount}材料。', enText: 'At the end of your turn, if you have no Material, gain {Amount} Material.' },
  { id: 'AlchemyWithoutSacrifice', zh: '无需牺牲的炼金术', en: 'Alchemy Without Sacrifice', kind: 'permanent', zhText: '每回合开始时，获得{Amount}材料。', enText: 'At the start of each turn, gain {Amount} Material.' },
  { id: 'HumanHands', zh: '人的双手', en: 'Human Hands', kind: 'permanent', zhText: '每回合首次同时满足已打出攻击牌和技能牌时，获得{Amount}材料。', enText: 'Once each turn, after you have played both an Attack and a Skill, gain {Amount} Material.' },
  { id: 'NorthernFortress', zh: '北方要塞', en: 'Northern Fortress', kind: 'permanent', zhText: '若你上回合完成过炼成，回合开始时获得{Amount}点格挡。', enText: 'At the start of your turn, if you Transmuted last turn, gain {Amount} Block.' },
  { id: 'AncientEquation', zh: '先古方程', en: 'Ancient Equation', kind: 'permanent', zhText: '每回合第一次炼成后，获得{Amount}点能量。', enText: 'After your first Transmutation each turn, gain {Amount} Energy.' }
];
