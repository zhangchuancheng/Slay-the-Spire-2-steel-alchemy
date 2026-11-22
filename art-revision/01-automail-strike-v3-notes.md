# 机械铠打击 v3：恢复第一稿并上色

## 当前交付
- `01-automail-strike-v3-restored-lineart.png`：恢复的第一版黑白线稿，文件哈希与 `01-automail-strike-v3-structure.png` 相同。
- `01-automail-strike-v3-colored.png`：在恢复线稿基础上生成的上色样张，1448 × 1086，4:3。
- `01-automail-strike-v3-hand-fix.png`：已被用户否定的中间版本，不再作为后续输入或验收依据。
- 当前仅为单张预览，没有写入游戏图集、打包或安装。

## 用户明确纠正
第一版机械手是用户要求保留的基线。此前局部编辑改变了机械手的可见面与握拳结构；这一编辑已放弃。此次上色以第一稿手背面、关节排列、手指轮廓和腕部朝向为约束，不再重新设计机械手。

## 实际查看的画师作品
1. **しゃもじ（@shamoshamo1211）**，2021-03-10 的爱德华同人。
   - 作品与来源署名页：https://twiman.net/user/3640251073/illust/1369562977909624833
   - 实际查看的作品图：https://pbs.twimg.com/media/EwGqRFmVIAguvUY.jpg
   - 用于本次上色研究：偏暗红的外套、暖金头发、暖肤色、冷灰机械铠、明确的深色阴影块。
   - 生成工具中作为第二张输入，仅参考配色和明暗，不采用其开放手掌、姿势、脸部表情或背景。
2. **hakuartwork，Edward Elric**。
   - 作者原帖：https://www.deviantart.com/hakuartwork/art/Edward-Elric-1052214422
   - 实际下载并查看了原帖对应的 1080 × 1350 图片。
   - 用于比较：红色与近黑阴影分区、灰紫金属与少量浅色硬边高光；其密集衣褶和机械细节没有照搬。
   - 本图没有传入生成工具；用于观察和形成上色说明。

参考图用于研究，未作为 Mod 的直接资产。样张不是上述画师绘制或背书的作品。

## 实际使用的工具和验证
- 模式：内置 `image_gen` 参考图上色。
- 输入：恢复的第一稿线稿，以及しゃもじ作品的配色参考。
- 没有运行 Krita AI Diffusion、ControlNet、MistoLine、MagicQuill 或 SketchAgent。当前工具没有这些项目的像素蒙版/骨架控制接口。
- 已核对恢复线稿与第一稿哈希相同。
- 已放大对照上色前后机械拳：手背面、腕部方向、四个可见关节、卷曲手指与下方轮廓均保留了第一稿的布局。
- 已核对生成原文件与交付 PNG 的哈希相同。
- 该彩稿是生成式上色，不是把原始线稿作为独立图层逐像素锁定的分层绘画文件。当前交付为 PNG 预览。

## 研究过的绘画项目
- [Krita AI Diffusion](https://github.com/Acly/krita-ai-diffusion)：草图/线稿/姿势控制图层、选区局部重绘。实际查看了官方 Scribble 和 Line Art 输入输出图。参考其分阶段检查流程。
  - [Control Layers](https://docs.interstice.cloud/control-layers/)
  - [Selection Fill](https://docs.interstice.cloud/selections/)
- [MistoLine](https://github.com/TheMistoAI/MistoLine)：根据线稿条件生成图的 SDXL ControlNet，实际查看了官方 sketch_rendering 示例。需要先有正确线稿；不是自动修正人体或逐笔作画。
- [MagicQuill V2](https://github.com/zliucz/MagicQuillV2)：内容、空间、结构、颜色的分层控制与局部编辑画笔，实际查看官方 UI 图。未部署。
- [SketchAgent](https://github.com/yael-vinker/SketchAgent)：顺序笔画与画布反馈。其[论文第 7 节](https://arxiv.org/html/2411.17673v1#S7)也明确指出人物表现简单、缺少表现力，因此没有当作专业漫画绘制替代工具。

## 最终上色提示词
```text
COLORIZATION ONLY. Color the supplied Edward Elric line drawing while preserving its existing drawing.

Image 1: the APPROVED line-art master. Its composition, face, pose, hand orientation and all mechanical-arm outlines are authoritative. Add colors and restrained shadow shapes underneath those contours. Do not redraw, repair, reinterpret or mirror any anatomy.
Image 2: a color/value reference ONLY. Observe its muted crimson clothing, warm golden hair, warm skin, cool slate-gray automail, solid dark clothing and selective crisp shadow shapes. Do not use its pose, facial expression, open palm, camera angle, background, particles, signature or composition.

CRITICAL HAND LOCK:
Preserve the mechanical fist at the far right EXACTLY as drawn in Image 1: its back-of-hand plate faces us; four small circular knuckle joints form the existing diagonal row; the bent finger plates and the small thumb contours underneath remain in their existing locations. This is not a request to correct the hand. Do not turn the wrist or show the palm, do not add a thumb across the top, do not change the finger count, and do not replace the hand with Image 2's open hand. Preserve every outline of the wrist cuff, back plate, fingers, elbow and forearm. The human left fist near the chest also stays unchanged.

COLOR TREATMENT:
- Coat: a muted brick/crimson red, with dark burgundy shade shapes attached to the existing folds. Large unbroken base-color areas. The darkest occlusions can be nearly black. Matte fabric, no glossy highlight ribbons.
- Hair and braid: warm straw gold with muted ochre-brown shadows under overlapping locks. A few broad pale warm highlights, no glitter or metallic sheen.
- Skin: warm pale peach, with small flat warm-terracotta shadows under bangs and under the chin. Keep the original stern mouth and eye shapes; iris amber. No airbrushed cheeks, no glamorous lipstick, no new expression.
- Automail: cool medium-light slate gray, a darker blue-gray on the undersides of the existing plates, only a few narrow off-white edge highlights. Preserve the construction in the line art. Flat, deliberate value steps describe the material. No chrome environment reflections, sparkles, scratches or invented components.
- Inner shirt and trousers: near black with a few restrained charcoal shapes. Existing collar piping stays warm off-white. Belt muted brown with a steel buckle.

Treat the result as colored comic line art with economical flat colors and crisp ink contours. Use a consistent quiet light from upper left. Limit each material to its base, one main shadow and occasional small highlight. No new contour details. Keep the lines legible and the large shadows coherent. Slight local color variation is acceptable only inside broad colored regions; do not overlay fake paper grain or noise.
Keep the background WHITE, empty, and unchanged. No speed lines, alchemy effects, glow, vignette, gradients, text, logos, signatures, border or new objects. Do not add dramatic rendering. Preserve the original 4:3 canvas and exact figure placement. Output exactly one colored version of Image 1.
```

## 第一稿结构提示词
```text
Create ONE black-and-white STRUCTURE DRAFT for the card "Automail Strike", featuring Edward Elric. Horizontal 4:3 white canvas. This is the first drawing pass for review, not a finished illustration.

The two supplied manga pages are reference for Edward's actual face shape, compact adolescent proportions, braid, hooded coat and expressive action. They are not templates: draw a new single pose, with no copied panel, other characters, letters or speech balloons.

Draw Edward from the upper thighs up in a physically committed straight right punch toward the right of the canvas, viewed from a three-quarter angle at chest height. Keep his full head, ahoge and striking fist inside the canvas with breathing space. Turn the chest into the strike while the belt and hips lag slightly behind. The head is left of the punching fist, chin tucked and eyes following the target. The shoulder, short upper arm, elbow hinge, tapered forearm, straight wrist and closed fist must form a continuous plausible mechanical chain. The fist is near head height, with restrained perspective; it should be smaller than the head, not a giant foreground object. The HUMAN left arm is bent in close guard near the chest, not an additional mechanical arm.

The mechanical RIGHT arm has an economical, recognizable automail design, fitted to a slim boy: overlapping forearm plates, a coherent elbow joint and wrist, four curled fingers and thumb locked across them. No huge armor or floating pieces. The coat sleeve on this arm is pushed back enough to expose the elbow and forearm. The coat is a long hooded jacket with sleeves and open front, not a cape. Its fabric follows the torso turn and trails toward the left. Give it just a few folds rooted in the shoulder, elbow and waist. Preserve a useful white gap between the punching arm and the torso.

Edward's face is short and youthful with angular brows and a blunt chin, not a long sharp adult model face. Long center-parted bangs and a single swept ahoge; one braid. Determined, slightly impatient expression with a small tight mouth, not the previous large toothy grin. Draw the face with a small number of clear lines.

Use uncolored black pencil/pen contour lines on plain white. Prioritize coherent volumes and overlaps. A few light exploratory construction lines are acceptable but no tonal pencil shading, gray fill, gradient, texture, screentone, black clothing fill, hatching, metal scratches, color, speed lines, background or effects. Leave all surfaces white. We must be able to evaluate anatomy and pose without decoration. Lines need not be perfectly smooth or equally thick, but every visible line should describe a form. No captions, labels, frame, watermark or signature.
```

