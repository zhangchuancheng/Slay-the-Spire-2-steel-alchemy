# 01 机械铠打击：单张改稿 v2

- 目标：先用一张样稿验证漫画式线条、表情与动作是否更适合整套卡牌。
- 交付：01-automail-strike-v2.png；独立 4:3 插图。
- 工具：内置 image_gen，参考图重绘。仍为 AI 生成样稿，不是画师手绘作品。
- 状态：仅预览，没有覆盖原图集、改动游戏包或安装到游戏。
- 直接视觉参考：实际查看了 SQUARE ENIX 官方第 1 话试读的 001、010、020、024、025 跨页；生成时传入原卡牌图集（仅左上角为目标）以及 024、020 跨页，作为人物、表情、动作参考。
- 新画面：新的独立动作构图，没有直接截取漫画画格。

## 参考来源
- SQUARE ENIX 官方试读：https://magazine.jp.square-enix.com/gangan/tcym/hagaren_01/index.html
- 官方书目与试读入口：https://magazine.jp.square-enix.com/top/comics/detail/9784757506206/

## 同人研究记录（未作为直接视觉参考）
以下作者原帖可核对署名和互动数字，但本次图片访问受限，没有实际看到作品，因此没有对其画面作分析，也没有把其图片输入生成工具。数字为 2026-11-15 查询的页面/缓存值；不同缓存存在少量差异。
- al3s，Edward Elric：约 138–139 收藏，274 次评分，4.62/5；平台记录显示于 2020-06-28 登上首页。https://www.newgrounds.com/art/view/al3s/edward-elric
- PkBlitz，Edward Elric：64 收藏，约 121–122 次评分，4.76/5。https://www.newgrounds.com/art/view/pkblitz/edward-elric
- Drake (Winson) Tsui，Brotherhood：检索结果可见 109 Like + 5 Amazing，共 114 Reactions；正文图片未能查看。https://www.artstation.com/artwork/XJyV8w

## 改动重点
1. 用眉眼、咧嘴表情和身体转动呈现角色性格。
2. 用墨线、明确的阴影色块与有限排线描述机械铠，压低镜面高光。
3. 简化背景与衣褶，让脸和出拳在卡牌缩略尺寸更容易辨认。
4. 保持右臂机械铠、左手为人手；保留金发、辫子、红外套等识别要素。

## 最终提示词
```text
Use case: illustration-story. One revised illustration for the game card "Automail Strike / 机械铠打击", starring Edward Elric from Fullmetal Alchemist. Output exactly ONE standalone horizontal 4:3 illustration, no grid, no lettering, no card frame.

INPUT ROLES:
Image 1 is the existing twelve-card atlas. ONLY its TOP LEFT tile is the old card being redesigned. The other eleven tiles must NOT be reproduced. The old card communicates the right subject but is overly glossy, noisy and generic. Completely redraw that single card; preserve Edward and a physical automail punch, not its rendering.
Images 2 and 3 are original comic character/action reference pages: study Edward's compact youthful proportions, expressive asymmetric mouth and brows, simple hair locks, and physically committed torso motion. Create a NEW composition, do not copy any panel, speech balloon, other character or page layout.

ART DIRECTION:
A sharply drawn ink-and-flat-color action illustration with a deliberate, economical drawing hand. Tapered, varied black contours, bold connected shadow shapes, clean unpainted highlights, only a few purposeful short hatching marks at joints. Edges can be angular and lively. Large flat colors and at most one hard shadow tone on a surface. Matte scarlet coat, ochre blond hair, warm skin, cool light gray steel and deep near-black clothing. No airbrushed gradients, 3D rendering, oily metallic shine, ambient glow, blue lightning, glitter, photoreal textures or blanket noise overlay. This should feel like a thoughtful colored comic drawing, not polished generic fantasy splash art. Do not simulate aging with stains or paper damage.

ACTION AND CHARACTER:
The short, wiry teenage Edward throws one decisive RIGHT automail punch. His ribcage turns with the punch; the opposite shoulder and human left hand draw back in a natural close guard. Show enough upper torso and waist to read the twist. Use a slightly low three-quarter viewpoint. His mechanical right forearm runs along a clear diagonal into the foreground fist; moderate foreshortening, fist at most about 1.3 times the head size, not a giant armored gauntlet filling half the picture. His face remains a main focal point, fully readable: sharp golden eyes, one brow pushed down, a small defiant asymmetric teeth-baring grin with cheek tension, a person enjoying outsmarting an opponent rather than a mannequin snarl. Blonde center-parted long bangs, single antenna and a braid thrown by the turn. Red hooded long coat with its movement following the shoulder rotation; simple black inner clothing with pale piping. His RIGHT arm is mechanical, LEFT arm is human. Show exposed automail from the elbow with practical steel plates and coherent wrist/knuckle joints, no power armor or swollen shoulder. Fist anatomy is coherent with four curled fingers and a distinct thumb. No extra limbs or detached fingers.

COMPOSITION:
Strong readable diagonal action and a slightly off-center face, cropping at the hips/coat. Face, braid root, and striking fist remain comfortably within the canvas. Keep a controlled area of warm ivory negative space around the fist so the silhouette reads at 412 x 308 px. Suggest motion with a few unequal, directional black speed strokes behind the moving arm and coat, never all over the face. One quiet charcoal-olive background shape may anchor the figure; no elaborate ruin panorama, no invented enemy, no magic symbols. The red coat forms one broad graphic shape with a few purposeful folds rather than dozens of equally detailed wrinkles. Give visual priority to expression, gesture, and arm construction. Distinct action, restraint, and personality.
No text, no logo, no signature, no collage, no panels.
```

