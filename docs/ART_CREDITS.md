# 素材与依赖

## 角色与插画

爱德华·艾尔利克与《钢之炼金术师》的角色设定属于原作权利人。本项目为非官方同人 Mod，未获得官方背书。

- 战斗立绘、选角头像和 84 张卡牌插画为本项目通过图像生成工具新制作的素材。
- 立绘参考了动画官方角色页的发型、金色眼睛、红色外套、机械铠与比例，再作适合游戏的清晰轮廓处理。参考页：https://www.hagaren.jp/fa/characters/index01.html 。官方图片仅用于本地参考，不随安装包分发。
- 卡牌图像以 7 张图集保存，由独立 AtlasTexture 资源划分。图集不来自其他角色 Mod。
- 遗物、药水、能力、材料图标、能量球与选角背景的炼金阵为本项目绘制的 SVG。
- 角色使用二维立绘与位移、闪光、受击、淡出动画；不是完整 Spine 骨骼动画。部分通用音效、过渡效果与原版游戏资源由游戏本体提供。

## 技术来源

- Alchyr 的角色项目模板：https://github.com/Alchyr/ModTemplate-StS2 。项目结构与导出方式参考了该模板。
- Alchyr BaseLib 3.4.8：https://github.com/Alchyr/BaseLib-StS2/releases/tag/v3.4.8 。许可证原文随附于 `licenses/BaseLib-LICENSE.txt`。
- BaseLibCompatibilityHelper 来自同一官方 GitHub release。已核对发布资产的 SHA-256：`aeaed51bfdf69b26a8e803218a16425bc65cfcfe5bb4c5d5c02b4e38157b389e`。
- MegaDot：https://github.com/MegaCrit/MegaDot 。使用 4.5.1-m.14 导入和导出资源。

本机游戏程序集仅用于编译引用及核对当前接口，未打包分发。
