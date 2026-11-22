# 机械铠打击 v4：靠近选定参考的上色处理

## 文件
- 样张：`01-automail-strike-v4-colored.png`，1448 × 1086，4:3。
- 编辑来源：`01-automail-strike-v3-colored.png`。
- 机械手基线：用户明确要求保留的第一版线稿 `01-automail-strike-v3-restored-lineart.png`。
- 模式：内置 image_gen，参考图编辑。没有部署或运行其他模型项目。
- 状态：单张预览；未覆盖原游戏资源或前版文件。

## 参考
用户此次明确选定了しゃもじ（@shamoshamo1211）的爱德华同人：
- [作品与作者署名页](https://twiman.net/user/3640251073/illust/1369562977909624833)
- [原图](https://pbs.twimg.com/media/EwGqRFmVIAguvUY.jpg)

实际查看了用户截图、对应原图、v3 彩稿。生成时使用 v3 彩稿作为编辑目标，参考原图仅提供配色、黑白分区和材质表达，不采用其手势、表情、构图或签名。

## 本轮改动
- 衣服由偏棕的砖红改为更冷的灰紫酒红，扩大部分近黑遮挡阴影。
- 金发减少橙色，暗部偏灰褐；肤色提亮并降低橘色感。
- 机械铠减少连续白色亮边，采用更浅冷灰的平面、较深的结构暗部和局部排线。
- 加入局部墨线与印刷质感，保留白底和原有动作。

## 实际检查
- 已查看完整输出，并放大对比第一版线稿与 v4 的机械拳。
- 视觉上保留手背朝向、四个可见关节、握拳布局和腕部连接；没有将其再改成掌面。生成式编辑不是逐像素锁定，不能宣称线稿完全无变化。
- 交付 PNG 与生成原件哈希一致。
- 仍存在的表现差距：部分衣褶黑影是较规整的长三角，头发高光仍偏整齐。此次改善主要在配色、黑白层次和金属表达，没有将样张认定为用户已验收。

## 最终提示词
```text
Revise ONLY the coloring, ink shading and surface finish of Image 1, an Edward Elric card illustration. Image 2 is the user's chosen rendering reference. The existing version still looks too clean, orange, glossy and uniformly cel-shaded. Make a visible, substantial change toward the color and ink treatment of Image 2, while preserving Image 1's drawing.

INPUT ROLES
Image 1 = edit target, authoritative composition and anatomy.
Image 2 = rendering reference: color relationships, grouping of black shadows, ink texture and economical material shading ONLY. Do not borrow its pose, open hand, grin, composition, background effects or signature.

PRESERVE DRAWING
Keep every major contour and all landmarks in the same places: face and expression, hair/braid, coat silhouette, body, human left fist, and especially the mechanical RIGHT fist at the far right. It must KEEP THE BACK OF THE HAND facing the viewer, the broad dorsal hand plate, the same diagonal row of FOUR small circular knuckle joints, the original curled finger plates and the small thumb contours underneath. Do not rotate or re-articulate the wrist or fingers. Do not "correct" this approved fist. Keep the elbow and forearm design unchanged. Output the same 4:3 composition.

REPAINT TARGETS
1. COAT: shift the warm brick red toward the reference's muted, slightly purple dusty wine-red. Use broad flat midtone areas, very restrained local color variation, and decisive connected near-black shadows under the hood, where the sleeve overlaps the body, and in a few deep coat folds. Use a cooler muted plum shadow between red and black where needed. Remove the soft red airbrushed volume and the many evenly spaced shiny-looking triangular shade bands. Shadow shapes must be selective and irregularly tapered, tied to existing folds; do not draw additional folds.
2. HAIR: replace the orange/honey gold with a quieter straw yellow, with gray-ochre/olive-brown shadow shapes and a few pale cream highlights. Match the reference's restrained saturation and clean separation. No orange gradients or numerous glossy highlight wedges.
3. SKIN: lighten the peach/orange face and human left hand toward pale warm ivory-pink. Use a small number of restrained flat beige-rose shadows. Keep most of the face clear and light, with fine facial lines and lively golden-yellow irises. Remove the smooth orange airbrush shading. Preserve the mouth and brows exactly.
4. AUTOMAIL: match the reference's pale cool blue-gray base, selective slate shadows and strong near-black contact shadows. The metal should read through broad light/dark planes and a few directional ink hatching groups near undersides and joints. REMOVE the continuous white beveled rim highlight running along almost every plate. Use only a handful of deliberate broken highlights. No 3D chrome shading, chrome reflections, gloss gradients, new bolts, scratches, new finger segments or added mechanical structures. All existing hand and arm shapes remain intact.
5. INK AND FINISH: keep black outer contours clear but remove the overly uniform vector-clean finish. Introduce subtle pressure variation and tiny natural edge irregularities without moving the outlines. Use short disciplined parallel hatching only where it explains a shadow on metal or a deep fabric crease. A little fine print/paper-tooth texture can sit inside selected color/shadow areas, as in the reference. No global dirt/noise filter, no fake aging, no dense hatching across the face, no equally textured every surface.
6. DARK CLOTHING: make the inner shirt and trousers mostly solid ink-black with restrained charcoal openings and the existing off-white piping. Consolidate the shadows so the bright face and cool mechanical arm are the focal points.

Background stays white and empty. Do not add the reference's smoke, particles, alchemy, colored backdrop, lettering or signature. No new objects or story elements. This is a close color-and-ink-treatment revision of Image 1, not a new pose and not a redesigned hand. Make the new value grouping and muted palette clearly visible even at small card size.
```

