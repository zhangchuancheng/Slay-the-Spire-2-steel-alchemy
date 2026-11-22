# 机械铠打击 v5：衣褶阴影与头发高光局部修订

## 交付
- 文件：`01-automail-strike-v5-colored.png`
- 尺寸：1448 × 1086，4:3。
- 编辑来源：v4 彩稿。
- 工具：内置 image_gen，参考图编辑，之后进行一次局部收尾。
- 当前仅交付单张预览，未替换游戏资源；旧稿保留。

## 用户本轮要求
衣褶阴影、头发高光更自然，更贴近已选参考；手型和动作保持不变。

## 实际改动
- 减少肩胸与下摆重复的细长黑色三角，部分改为较浅的紫红暗面，留出更完整的外套主色。
- 保留布料重叠和压紧处的深黑阴影，减少所有褶子同等强调的效果。
- 将左侧两组连片锯齿高光拆为疏密、长度不同的细亮笔，更多位置保留金色。
- 收尾时去除中间稿额外产生的旋纹状布面纹理，保留轻微表面颗粒感。
- 没有借本次改动重新设计脸、手型或动作。

## 检查
- 实际查看完整输出，对照 v4，并放大比对机械拳。
- 视觉上未见机械拳的手背朝向、关节排列、腕部连接发生明显漂移；左手握拳和出拳姿态保持原布局。
- 已确认连续锯齿高光被拆分，衣服迷宫状纹理已明显去除。
- 交付文件与生成原文件哈希一致。
- 图像仍是生成式编辑的 PNG，不是逐像素锁定的分层绘画文件。

## 参考来源
- [しゃもじ的爱德华同人及作者署名](https://twiman.net/user/3640251073/illust/1369562977909624833)
- [参考原图](https://pbs.twimg.com/media/EwGqRFmVIAguvUY.jpg)

## 第一阶段提示词
```text
Make a strictly localized finishing edit to Image 1, the current colored Edward Elric card illustration. Modify ONLY (A) shadow shapes inside the red coat and (B) pale highlight marks inside the golden hair. Image 2 is the rendering reference for those two details only. Keep Image 1's current palette, level of detail, white background and all other painting.

LOCKED AREAS AND GEOMETRY:
Preserve the face, expression, eyes, skin, human left hand, entire mechanical right arm and fist, belt, dark inner clothes, body pose, hair silhouette/braid geometry, coat silhouette and existing fold outlines. The right fist must retain the exact back-facing orientation, diagonal circular knuckle row, bent finger outlines and wrist position shown in Image 1. Do not redraw, mirror, rotate, re-articulate or refine any hand. Do not import Image 2's open palm, smiling expression or pose. All limbs, edges and landmarks stay in the same positions. The edit is interior shading only, with the same 4:3 framing.

A — RED COAT SHADOWS:
The current coat has too many long, clean triangular black wedges that repeat like a decorative zigzag pattern across the raised upper sleeve, chest and trailing lower coat. Rework their interiors into a more selective drawing of folded fabric.
- Paint out about half of the narrow decorative wedges back to the EXISTING dusty wine-red base, so some stretches of cloth remain calmly flat.
- Retain strong near-black occlusion under the hood, inside the rolled sleeve and where overlapping fabric is genuinely compressed. Connect appropriate nearby patches into fewer coherent shadow masses, following the existing fold directions.
- Shape the shadow boundaries with occasional shallow curves, stepped turns at fold intersections, uneven tapered ends and small breaks. They should feel driven by fabric bunching and overlap, not a row of ruler-straight lightning bolts.
- Keep a few modest muted-plum secondary shade planes, without soft gradients. Do not shade every existing crease. Keep existing line drawing and cloth contours in place.
- Keep hatching sparse and only at a few shadow transitions. Remove repetitive hatching that merely decorates every crease. Do not increase texture, add damage, tear the coat, or add new wrinkles.
The reference demonstrates selective dense black at overlaps surrounded by large quieter red planes; bring that economy to the existing coat.

B — HAIR HIGHLIGHTS:
The current pale marks repeat as crisp sawtooth lightning shapes on several separate locks. Remove those repetitive highlight polygons and repaint only a few restrained, irregular light strokes that follow the existing hair flow.
- One sparse broken cluster on the lit upper-left crown/front lock; marks vary in width and length, taper naturally, and leave generous gold between them.
- At most a very small secondary mark on the right-side fringe. Leave most of that fringe unhighlighted.
- Preserve the straw-gold base and gray-ochre shadows already present. The highlights are pale warm cream, not brilliant white. Avoid soft glowing gradients, a continuous shiny ribbon, symmetrical placement or one highlight on each lock.
- Keep the original hair strands, braid, ahoge, outline and volume exactly where they are. Do not change the hairstyle.

Make these two local changes clearly visible, but do not recolor or redraw the rest of the illustration. The result should feel less patterned and more selectively inked, not messier. No new effects, background, text, signatures or objects. Return one edited image.
```

## 局部收尾提示词
```text
Perform ONLY two small finishing corrections on this supplied illustration. Preserve the current drawing, composition, colors and shadow layout. This is not a redraw.

1) HAIR HIGHLIGHTS: At the upper-left crown and the long front lock left of the face, there are TWO connected cream lightning-bolt/sawtooth highlight polygons (approximately x=32–44%, y=6–22% of the canvas). Paint over these exact two existing highlight polygons using the surrounding straw-gold base. Then put back ONE sparse cluster of three or four SEPARATE, narrow, tapered pale-gold brush marks following the existing hair flow. They must have different lengths and widths and substantial gold gaps between them. Each mark is a simple drawn stroke, not a connected zigzag, sawtooth band, star or lightning bolt. Let one mark stop early and another fade out at its tip. Do not give every lock a shine patch. Keep the current very small right-fringe highlight and the quiet unhighlighted areas. Do not move any hair contour, strand line, shadow boundary, braid, ahoge or face.

2) COAT SURFACE: Remove the newly introduced tiny swirling, labyrinth-like/embossed pattern inside the red and plum cloth areas. Restore quiet matte color surfaces with at most barely visible fine random print grain, not a visible fabric pattern. KEEP ALL CURRENT shadow shapes, their colors, fold lines and sparse ink hatching exactly where they are. Do not redesign the folds or add new black wedges. Do not wash out or soften the black ink.

Everything else is locked: the ENTIRE mechanical arm and fist, wrist, fingers and diagonal knuckle row; the HUMAN left fist; eyes, mouth, skin, face expression; pose, proportions, belt, shirt, trousers, outlines, white background and crop. Preserve the approved back-of-hand-facing orientation. Do not repaint or improve any hand or anatomy. Do not change the metal rendering. No other editing or global style change, no new effects, objects, text, watermark or signature. Same 4:3 canvas.
```

