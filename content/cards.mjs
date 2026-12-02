// The catalogue is the source for generated models, localization and the compendium.
const value = x => Array.isArray(x) ? x : [x, x];
export const effect = (op, amount = 0, extra = {}) => ({ op, amount: value(amount), ...extra });
const e = effect;
const forge = (cost, ...effects) => ({ cost: value(cost), effects });
const card = (id, zh, en, cost, type, rarity, archetype, effects, options = {}) => ({
  id, name: { zhs: zh, eng: en }, cost: value(cost), type, rarity, archetype,
  target: type === 'Attack' ? 'Enemy' : 'Self', effects, ...options
});
const attack = (...args) => card(...args);
const power = (id, amount) => e('power', amount, { id });
const create = (id, amount = 1) => e('create', amount, { id });

export const cards = [
  card('AutomailStrike', '机械铠打击', 'Automail Strike', 1, 'Attack', 'Basic', 'shared', [e('damage', [6, 9])], { strike: true }),
  card('StoneGuard', '石壁防御', 'Stone Guard', 1, 'Skill', 'Basic', 'shared', [e('block', [5, 8])], { defend: true }),
  card('Deconstruct', '分解', 'Deconstruct', 0, 'Skill', 'Basic', 'cycle', [e('decompose', [1, 2])]),
  card('QuickTransmute', '瞬间炼成', 'Quick Transmute', 1, 'Attack', 'Basic', 'shared', [e('damage', [7, 10])], { transmute: forge(1, e('block', [5, 7])) }),

  card('MetalJab', '钢铁直拳', 'Metal Jab', 1, 'Attack', 'Common', 'automail', [e('damage', [7, 10]), e('material', 1)]),
  card('ElbowDrive', '双重肘击', 'Elbow Drive', 1, 'Attack', 'Common', 'automail', [e('damage', [5, 7], { hits: 2 })]),
  card('RivetShot', '铆钉射击', 'Rivet Shot', 0, 'Attack', 'Common', 'automail', [e('damage', [3, 5])], { transmute: forge(1, e('vulnerable', [1, 2])) }),
  card('RecastBlade', '重铸刃锋', 'Recast Blade', 1, 'Attack', 'Common', 'automail', [e('damage', [9, 12])], { transmute: forge(2, e('damage', [6, 9])) }),
  card('GroundSpike', '地刺', 'Ground Spike', 1, 'Attack', 'Common', 'bulwark', [e('damage', [8, 11])], { transmute: forge(1, e('weak', [1, 2])) }),
  card('SweepingChain', '锁链横扫', 'Sweeping Chain', 1, 'Attack', 'Common', 'automail', [e('damageAll', [5, 8])], { target: 'AllEnemies', transmute: forge(2, e('damageAll', [4, 6])) }),
  card('JointLock', '关节锁', 'Joint Lock', 1, 'Attack', 'Common', 'bulwark', [e('damage', [6, 8]), e('weak', [1, 2])]),
  card('MeasuredPunch', '试探一拳', 'Measured Punch', 1, 'Attack', 'Common', 'shared', [e('damage', [7, 10]), e('draw', 1)]),
  card('SparePlating', '备用装甲', 'Spare Plating', 1, 'Skill', 'Common', 'bulwark', [e('block', [6, 9]), e('material', 1)]),
  card('StoneRampart', '石造壁垒', 'Stone Rampart', 1, 'Skill', 'Common', 'bulwark', [e('block', [8, 11])], { transmute: forge(2, e('block', [6, 9])) }),
  card('Brace', '稳住重心', 'Brace', 0, 'Skill', 'Common', 'bulwark', [e('block', [4, 7])], { exhaust: true }),
  card('Patchwork', '就地修补', 'Patchwork', 1, 'Skill', 'Common', 'cycle', [e('block', [5, 8]), e('decompose', 1)]),
  card('EmergencyWall', '紧急筑墙', 'Emergency Wall', 2, 'Skill', 'Common', 'bulwark', [e('block', [14, 18])], { transmute: forge(2, e('blockNextTurn', [6, 9])) }),
  card('ReadTheGrain', '辨识纹理', 'Read the Grain', 1, 'Skill', 'Common', 'cycle', [e('draw', [2, 3])]),
  card('ScrapGathering', '搜集废料', 'Scrap Gathering', 0, 'Skill', 'Common', 'cycle', [e('material', [2, 3])], { exhaust: true }),
  card('BreakDown', '拆解结构', 'Break Down', 1, 'Skill', 'Common', 'cycle', [e('decompose', 2), e('draw', [1, 2])]),
  card('ExchangeNotes', '交换笔记', 'Exchange Notes', 1, 'Skill', 'Common', 'cycle', [e('draw', 2), e('decompose', [1, 2])]),
  card('PocketTools', '随身工具', 'Pocket Tools', 0, 'Skill', 'Common', 'shared', [create('Spanner', [1, 2])], { exhaust: true }),
  card('TemperedEdge', '淬火刃口', 'Tempered Edge', 1, 'Skill', 'Common', 'automail', [e('vigor', [6, 9])], { transmute: forge(1, e('draw', 1)) }),
  card('RapidCasting', '快速铸造', 'Rapid Casting', 1, 'Skill', 'Common', 'automail', [create('AlchemyBlade', [1, 2])], { transmute: forge(1, e('block', [4, 6])) }),
  card('ShieldMold', '盾牌铸模', 'Shield Mold', 1, 'Skill', 'Common', 'bulwark', [create('AlchemyBuckler', [1, 2])]),
  card('StoneShard', '石片投掷', 'Stone Shard', 0, 'Attack', 'Common', 'cycle', [e('damage', [4, 6]), e('material', 1)], { exhaust: true }),
  card('GoodFooting', '有利地形', 'Good Footing', 1, 'Skill', 'Common', 'bulwark', [e('block', [6, 9]), e('weak', 1)], { target: 'Enemy', transmute: forge(1, e('block', [3, 4])) }),
  card('SecondThought', '换个思路', 'Second Thought', 0, 'Skill', 'Common', 'cycle', [e('draw', [1, 2]), e('decompose', 1)], { exhaust: true }),

  card('AutomailRush', '机械铠连打', 'Automail Rush', 1, 'Attack', 'Uncommon', 'automail', [e('damage', [3, 4], { hits: 3 })], { transmute: forge(2, e('damage', [3, 4], { hits: 2 })) }),
  card('BladeExtension', '延伸刃', 'Blade Extension', 2, 'Attack', 'Uncommon', 'automail', [e('damage', [15, 20])], { transmute: forge(3, e('vulnerable', 2)) }),
  card('CrossCounter', '交叉反击', 'Cross Counter', 1, 'Skill', 'Uncommon', 'bulwark', [e('block', [8, 11]), power('CounterGuard', [4, 6])]),
  card('MagneticVolley', '金属弹幕', 'Magnetic Volley', 1, 'Attack', 'Uncommon', 'automail', [e('damageAll', [3, 4], { hits: 2 })], { target: 'AllEnemies', transmute: forge(2, e('vigor', [4, 6])) }),
  card('RedCoatFeint', '红衣佯攻', 'Red Coat Feint', 0, 'Skill', 'Uncommon', 'automail', [e('weak', [1, 2]), e('vulnerable', [1, 2])], { target: 'Enemy', exhaust: true }),
  card('PressurePoint', '结构弱点', 'Pressure Point', 1, 'Attack', 'Uncommon', 'automail', [e('damage', [9, 12]), e('damage', [6, 9], { condition: 'transmutedThisTurn' })]),
  card('SteelSequence', '钢铁连携', 'Steel Sequence', 1, 'Attack', 'Uncommon', 'automail', [e('damage', [5, 7]), e('draw', 1)], { transmute: forge(1, create('AlchemyBlade')) }),
  card('ArmamentRack', '临时武库', 'Armament Rack', 1, 'Skill', 'Uncommon', 'automail', [create('AlchemyBlade', [2, 3])], { exhaust: true }),
  card('Counterweight', '配重调校', 'Counterweight', 1, 'Power', 'Uncommon', 'automail', [power('Counterweight', [2, 3])]),
  card('TemperedAutomail', '淬炼机械铠', 'Tempered Automail', 1, 'Power', 'Uncommon', 'automail', [power('TemperedAutomail', [2, 3])]),
  card('LivingBulwark', '移动堡垒', 'Living Bulwark', 2, 'Skill', 'Uncommon', 'bulwark', [e('block', [16, 20])], { transmute: forge(3, e('retainBlock', 1)), exhaust: true }),
  card('StonePillars', '支撑石柱', 'Stone Pillars', 1, 'Skill', 'Uncommon', 'bulwark', [e('blockNextTurn', [10, 14])], { transmute: forge(2, e('block', [6, 8])) }),
  card('RubbleShield', '碎石护盾', 'Rubble Shield', 1, 'Skill', 'Uncommon', 'bulwark', [e('block', [3, 6]), e('blockPerMaterial', 1, { cap: 8 })]),
  card('ReinforcedFrame', '加固骨架', 'Reinforced Frame', 1, 'Power', 'Uncommon', 'bulwark', [power('ReinforcedFrame', [3, 4])]),
  card('GuardedExchange', '防守交换', 'Guarded Exchange', 1, 'Skill', 'Uncommon', 'bulwark', [e('block', [8, 11]), e('decompose', 1)], { transmute: forge(1, e('draw', 1)) }),
  card('SeismicReversal', '震地逆转', 'Seismic Reversal', 2, 'Attack', 'Uncommon', 'bulwark', [e('damageAll', [8, 11]), e('block', [8, 11])], { target: 'AllEnemies', transmute: forge(3, power('CounterGuard', [3, 5])) }),
  card('EmergencyRebuild', '紧急重建', 'Emergency Rebuild', 1, 'Skill', 'Uncommon', 'cycle', [e('block', [9, 12]), e('reclaim', 1)], { exhaust: true }),
  card('FortressBlueprint', '堡垒蓝图', 'Fortress Blueprint', 2, 'Power', 'Uncommon', 'bulwark', [power('FortressBlueprint', [9, 12])]),
  card('EfficientHands', '熟练双手', 'Efficient Hands', 1, 'Power', 'Uncommon', 'cycle', [power('EfficientHands', [1, 2])]),
  card('ClosedLoop', '闭合循环', 'Closed Loop', 1, 'Power', 'Uncommon', 'cycle', [power('ClosedLoop', [1, 2])]),
  card('FineSeparation', '精密分离', 'Fine Separation', 1, 'Skill', 'Uncommon', 'cycle', [e('decompose', [2, 3]), e('material', 1)]),
  card('Reclamation', '废料回收', 'Reclamation', 1, 'Skill', 'Uncommon', 'cycle', [e('reclaim', [1, 2])], { exhaust: true }),
  card('EquivalentFuel', '等价燃料', 'Equivalent Fuel', 0, 'Skill', 'Uncommon', 'cycle', [], { transmute: forge(2, e('energy', [1, 2])), exhaust: true }),
  card('QuickStudy', '瞬时解析', 'Quick Study', 0, 'Skill', 'Uncommon', 'cycle', [e('draw', [3, 4]), e('decompose', 2)], { exhaust: true }),
  card('BlueprintCache', '备用方案', 'Blueprint Cache', 1, 'Skill', 'Uncommon', 'shared', [e('chooseArmament', [1, 2])]),
  card('Reforge', '拆解再铸', 'Reforge', 1, 'Skill', 'Uncommon', 'cycle', [e('decompose', 1), create('AlchemyBlade'), create('AlchemyBuckler')], { transmute: forge(2, e('draw', 1)) }),
  card('MolecularInsight', '分子洞察', 'Molecular Insight', 1, 'Skill', 'Uncommon', 'cycle', [e('draw', [2, 3])], { transmute: forge(2, e('energy', 1)), exhaust: true }),
  card('FieldWorkshop', '战地工坊', 'Field Workshop', [2, 1], 'Power', 'Uncommon', 'shared', [power('FieldWorkshop', 1)]),

  card('NoCircleNeeded', '无阵炼成', 'No Circle Needed', 2, 'Power', 'Rare', 'cycle', [power('NoCircleNeeded', [1, 2])]),
  card('ForbiddenExchange', '禁忌交换', 'Forbidden Exchange', 0, 'Skill', 'Rare', 'cycle', [e('loseHp', [6, 4]), e('material', 6), e('energy', 1)], { exhaust: true }),
  card('PhilosophersRefusal', '拒绝贤者之石', 'Refuse the Stone', 2, 'Power', 'Rare', 'cycle', [power('PhilosophersRefusal', [4, 6])]),
  card('FullmetalAlchemist', '钢之炼金术师', 'Fullmetal Alchemist', 3, 'Attack', 'Rare', 'automail', [e('damage', [24, 32])], { transmute: forge(6, e('damage', [24, 32])), exhaust: true }),
  card('ClapOfCreation', '合掌创造', 'Clap of Creation', 2, 'Skill', 'Rare', 'shared', [create('AlchemyBlade', 2), create('AlchemyBuckler', 2), e('material', [2, 3])], { exhaust: true }),
  card('UnbrokenPromise', '不灭的约定', 'Unbroken Promise', 2, 'Skill', 'Rare', 'bulwark', [e('block', [20, 26]), e('heal', [3, 5])], { exhaust: true }),
  card('BrothersResolve', '兄弟的决意', 'Brothers Resolve', 1, 'Skill', 'Rare', 'shared', [e('draw', [3, 4]), e('block', [8, 12])], { exhaust: true }),
  card('MasterworkArm', '机械铠杰作', 'Masterwork Arm', 1, 'Power', 'Rare', 'automail', [power('MasterworkArm', [2, 3])]),
  card('CityOfStone', '石之城', 'City of Stone', 3, 'Skill', 'Rare', 'bulwark', [e('block', [30, 40]), e('retainBlock', 1)], { exhaust: true }),
  card('Earthshaker', '大地重构', 'Earthshaker', 3, 'Attack', 'Rare', 'bulwark', [e('damageAll', [20, 27])], { target: 'AllEnemies', transmute: forge(4, e('damageAll', [12, 16])) }),
  card('PerfectReconstruction', '完美再构筑', 'Perfect Reconstruction', 2, 'Skill', 'Rare', 'cycle', [e('reclaim', [2, 3])], { exhaust: true }),
  card('LawOfConservation', '守恒定律', 'Law of Conservation', 2, 'Power', 'Rare', 'shared', [power('LawOfConservation', [2, 3])]),
  card('AlchemyWithoutSacrifice', '无需牺牲的炼金术', 'Alchemy Without Sacrifice', [3, 2], 'Power', 'Rare', 'cycle', [power('AlchemyWithoutSacrifice', 2)]),
  card('LastTransmutation', '最终炼成', 'Last Transmutation', 0, 'Attack', 'Rare', 'automail', [e('spendAllDamage', [4, 5])], { exhaust: true }),
  card('HumanHands', '人的双手', 'Human Hands', 1, 'Power', 'Rare', 'shared', [power('HumanHands', [2, 3])]),
  card('NorthernFortress', '北方要塞', 'Northern Fortress', 2, 'Power', 'Rare', 'bulwark', [power('NorthernFortress', [6, 9])]),

  card('AlchemyBlade', '炼成短刃', 'Alchemy Blade', 0, 'Attack', 'Token', 'automail', [e('damage', [5, 7])], { exhaust: true, ethereal: true }),
  card('AlchemyBuckler', '炼成圆盾', 'Alchemy Buckler', 0, 'Skill', 'Token', 'bulwark', [e('block', [5, 7])], { exhaust: true, ethereal: true }),
  card('Spanner', '维修扳手', 'Spanner', 0, 'Skill', 'Token', 'shared', [e('vigor', [3, 4]), e('block', [3, 4])], { exhaust: true, ethereal: true }),
  card('StoneLance', '炼成石枪', 'Stone Lance', 1, 'Attack', 'Token', 'automail', [e('damage', [12, 16]), e('vulnerable', 1)], { exhaust: true, ethereal: true }),
  card('BindingChain', '束缚锁链', 'Binding Chain', 0, 'Skill', 'Token', 'bulwark', [e('weak', [1, 2]), e('vulnerable', [1, 2])], { target: 'Enemy', exhaust: true, ethereal: true }),
  card('ReconstructionDust', '重构粉尘', 'Reconstruction Dust', 0, 'Skill', 'Token', 'cycle', [e('material', [1, 2])], { exhaust: true, ethereal: true }),

  card('AncientEquation', '先古方程', 'Ancient Equation', [2, 1], 'Power', 'Ancient', 'shared', [power('AncientEquation', 1)]),
  card('PeoplesAlchemist', '人民的炼金术师', 'The Peoples Alchemist', 1, 'Skill', 'Ancient', 'shared', [e('material', [3, 4]), e('blockAllies', [8, 12])], { exhaust: true }),
  card('SharedBlueprint', '共享蓝图', 'Shared Blueprint', 1, 'Skill', 'Multiplayer', 'shared', [e('blockAlly', [10, 14]), e('material', 1)], { target: 'Ally' }),
  card('FieldRepair', '协同修缮', 'Field Repair', 1, 'Skill', 'Multiplayer', 'bulwark', [e('blockAllies', [6, 9])]),
  card('ExchangeSignal', '交换信号', 'Exchange Signal', 0, 'Skill', 'Multiplayer', 'cycle', [e('drawAlly', [1, 2])], { target: 'Ally', exhaust: true }),
  card('BrothersInArms', '并肩而战', 'Brothers in Arms', 1, 'Skill', 'Multiplayer', 'automail', [e('vigorAlly', [5, 8]), e('block', [5, 8])], { target: 'Ally' })
];

export const startingDeck = { AutomailStrike: 4, StoneGuard: 4, Deconstruct: 1, QuickTransmute: 1 };
export const materialCap = 12;
