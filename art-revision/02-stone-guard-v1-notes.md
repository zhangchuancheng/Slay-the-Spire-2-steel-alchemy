# 石壁防御 v1：单卡风格预览

- 交付：`02-stone-guard-v1.png`，1448 × 1086，4:3。
- 卡牌：02 / StoneGuard / 石壁防御；1 费基础技能，获得 5 点格挡，升级后 8 点。
- 工具模式：内置 image_gen，使用用户批准图作为风格和角色参考，生成新的防御动作。
- 仅生成预览；没有替换游戏 atlas、修改玩法代码或安装资源。

## 风格基准

本次唯一图像输入是 `style-reference-user-approved.png`，它是用户本轮附件的原样副本。
以用户实际贴出的图为准，不根据旧稿文件名推断其选择。

- 参考图 SHA256：341DA0C12071EBC5D19330B93FE834CDFD3DF3107FB9BEA4E68C87BC9D4F004A
- 交付图 SHA256：C1342969BD674B508DFE965029347CA4726E03F3EA2D8F155093E540B5906093

## 构图与表现

人物在左侧压低重心，右侧升起厚重石壁。机械右手与人类左手分开接地，脸部保持可见。
沿用灰紫红外套、浅金发、冷灰机械铠、黑色轮廓与少量排线。
石壁使用灰褐大色面、有限裂缝和碎石，保留浅色背景，方便缩小阅读。

## 已做检查

- 实际查看完整图与 412 × 309 缩略图；人物、接地动作与石壁在缩小后仍可辨识。
- 目视核对右机械臂、左人类手臂及各自的五指轮廓，未发现明确的多指、多臂或断开连接。
- 交付文件与生成原文件 SHA256 一致，原文件保留。
- 这是生成式 PNG 插画，没有分层源文件；尚未在游戏卡框中验收，也不把预览等同于用户对第二张的最终认可。

## 实际生成提示词

```text
Create ONE new illustration for card 02, "Stone Guard / 石壁防御", in an Edward Elric Slay the Spire character deck. Horizontal 4:3 canvas, 1448 x 1086 if possible. No card frame or text.

The supplied image is the USER-APPROVED STYLE AND CHARACTER MASTER for the deck. Match its drawing approach, palette, line weight, matte colors, restrained ink hatching and limited background. It is not a pose to copy and not an edit target: this is a different defensive card, not another punching illustration.

SCENE AND READABILITY
Edward has just touched the ground to transmute a sturdy stone wall between himself and an offscreen threat. A single clear moment: he crouches on the LEFT with a low stable center of gravity, while a broad heavy stone barrier rises on the RIGHT. His chest leans forward, knees bent, long coat trailing behind him. His RIGHT AUTOMAIL palm is planted on the ground just to the left of the wall's base, with the elbow and forearm visibly connected to his shoulder. His HUMAN left hand is also braced lower and nearer his body, separated from the mechanical hand so their silhouettes do not overlap. His face remains clearly visible in three-quarter view, looking past the wall toward the threat on the right, with a focused, quietly determined expression. Show the head and braid completely, most of the body and the grounded hands. Do not make the head a tiny distant dot.

The wall fills roughly the right two-fifths of the image and rises to about head height above the crouching character. It should read as a defensive slab, not jagged crystal spikes, a mountain or a fortress. Draw one broad wall mass built from a few large interlocking stone planes, with an uneven but mostly blunt top edge, visible thickness and a firmly grounded base. The side toward Edward and its contact with the ground should be readable. Use a few chips and lifted small stones at the base to communicate the stone being raised. Keep most of the wall surface calm, with only a few purposeful cracks. The wall must not cover Edward's face or the hand-ground contact. No enemy or incoming projectile is needed.

CHARACTER INVARIANTS
Edward has the same youthful compact face, pointed gold brows/eyes, center-parted straw-gold bangs, single ahoge, one blonde braid and dusty wine-red hooded long coat as the master. Black inner clothes with off-white piping, brown belt, dark trousers. His RIGHT forearm and hand are silver-gray automail; his LEFT hand is human skin. Never make both hands mechanical. The mechanical hand is a new planted-palm gesture appropriate to this defensive action: exactly five digits, coherent wrist/palm, four fingers resting on the ground and the thumb off to the side, with a small number of practical plates following the fingers. The human hand must also be plausible, with fingers that meet the ground rather than floating. Keep all limbs connected, no extra arm, no doubled hand. Do not enlarge the automail into oversized power armor.

MATCH THE APPROVED FINISH
Use clear black ink contours, selective near-black occlusion shapes and a few thin parallel hatch groups in stone/metal undersides or deep cloth overlaps. Keep the coat's muted gray-purple crimson, the pale straw-gold hair, warm light skin and cool blue-gray metal from the master. Clothes get broad uninterrupted color areas with modest plum shadow planes and a few deep shadow roots. Avoid a repeated row of long black lightning-shaped fold shadows. Hair has a few cream accents and gray-ochre shadows, with no shiny orange plastic look.
For the NEW stone material, use matte warm-gray/taupe mids, pale gray exposed planes and dark slate/charcoal contact shadows. Use economical flat value groups and sparse ink texture. No photoreal rock microtexture, shiny facets, chrome, airbrushed 3D shading or noisy rubble field. It should convincingly belong in the same illustrated deck as the supplied image.
The background is predominantly white/very pale neutral like the master, with only a small grounding patch and a few contact strokes under the character and wall. No detailed dungeon scenery. A few small black rising-motion marks and stone chips are enough to show alchemy. No electric-blue lightning, neon magic rings, big glow, lens flare or particle storm.

COMPOSITION QUALITY
Make the face, mechanical hand touching the earth, and protective wall form a clear visual path. Maintain clean negative space between important silhouettes so the scene reads at about 412 x 308 pixels. Give the image one primary action, not several competing effects. Keep the head/ahoge, hands and broad wall top inside the frame with reasonable margins. Output exactly one finished standalone card illustration, not a grid, not a comparison sheet. No title, letters, watermark or signature.
```

