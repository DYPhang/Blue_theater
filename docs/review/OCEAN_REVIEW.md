# 海面与地图审查

**保留当前海面作为第一轮原型的底色，优先修取景与规则边界。** 现有底色足够支撑舰船控制和短场景试玩，之后可以按确定的画风换成独立海域背景。

## 现有实现

| 项目 | 依据与结论 |
|---|---|
| 海面 | [GameManager.cs](../../Assets/Scripts/GameManager.cs#L19) 运行时把相机背景设置为 `GameConfig.SeaColor = (0.10, 0.32, 0.55)`。Main 的清除模式是 Skybox，场景没有天空盒材质，诊断 Player 实拍为纯蓝。海色随相机清屏铺满视口，没有对应的海面 GameObject。 |
| 材质 / Shader / 网格 | 海面没有自定义材质、Shader、网格、纹理、波浪、反射或物理水体。岛、边线和船使用临时 4×4 RGBA32 纯色纹理与 SpriteRenderer，诊断 Player 读取到内置 `Sprites/Default`。[GameManager.cs](../../Assets/Scripts/GameManager.cs#L62) |
| 地图坐标 | XY 平面，Z=0 为占位显示，中心原点。逻辑范围 20×12 世界单位，即 X ∈ [−10,10]，Y ∈ [−6,6]。相机在 `(0,0,-10)`，朝 +Z，正交半高 6。舰船的 0° 朝 +X，注释约定逆时针为正。[GameConfig.cs](../../Assets/Scripts/GameConfig.cs#L9) · [Ship.cs](../../Assets/Scripts/Ship.cs#L11) |
| 岛屿 | 中心和尺寸依次为 `(-6,3) / 3×2`、`(5,-2) / 4×1.5`、`(1,4.5) / 2×2`。来自常量矩阵，生成的是可见矩形。无 Collider2D、占用格子、可航行标记或路径网络。[GameManager.cs](../../Assets/Scripts/GameManager.cs#L31) |
| 边界 | 红框厚 0.2，放在逻辑边界外。`ClampToMap` 只裁剪给定坐标，现有生成和 `Ship.Position` 未接入移动约束，诊断赋值可把船放到 `(11,7)`。[GameConfig.cs](../../Assets/Scripts/GameConfig.cs#L36) · [GameManager.cs](../../Assets/Scripts/GameManager.cs#L42) · [Ship.cs](../../Assets/Scripts/Ship.cs#L27) |

## 已证实的显示问题 · P1

正交视野的高度是 12、宽度是 `12 × 宽高比`。上、下红线从 `y=±6` 向外延伸，因而在当前视野之外。16:9 可见宽度约 21.33，能看到左右红线，蓝底越过红线继续铺到屏幕边缘；4:3 可见宽度只有 16，左右红线也消失。构建后的诊断 Player 实际渲染了 1280×720 和 960×720，采样证实上述结果。`diagnostic-player.log` 和两张 `scene-*.png` 的位置见[环境检查](ENVIRONMENT_REVIEW.md#运行验证)。 [Unity 正交相机](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/camera/orthographicsize)

若首张图需要一次看全，可将半高按 `max(6.2, 10.2 / 宽高比)` 再加少量留边，或约定边线向内画。地图以后可滚动时，应分别定义可航行范围、地图外的显示、相机可移动范围。点选前确认显式相机和屏幕到 XY 的映射；当前相机为 Untagged，运行探针确认 `Camera.main` 为空。 [Unity 主相机属性](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/camera/main)

## 航行、碰撞与扩展

- **T4 前，P2。** 规则地图拥有世界范围和岛屿几何，渲染读同一份尺寸。保证目标与实际位置合法。若规则要求整个舰体在界内，单靠裁舰心不足，需要按舰体包络留边。点选优先明确舰体命中区，海色无需 Collider。岛屿是否阻挡直航由原型规则决定。
- **首张有绕行需求的地图，P2。** 从 XY 坐标定义规则网格及可通行判定，把岛和边界按船体所需空间标记。优先试网格 A*；固定少数航道可评估路点图，多船同目的地且已测得开销再评估流场。保留断路、窄航道、较大船体和禁止斜向切角的测试。现有场景没有 AI Navigation 依赖或烘焙数据。[项目寻路参考](../../.agents/skills/game-ai/references/pathfinding.md)
- **展示与性能，P3。** 蓝底来自相机清屏，结构简单。当前每个占位生成独立纹理和精灵，共 8 组，无显式资源回收；反复加载或者数量增长才需优先测。可复用白色精灵并用 SpriteRenderer 着色，之后用排序层区分海域、岛、单位、反馈。水效优先试低对比度 2D 纹理或简洁 Shader，保证舰船和指令标记可读。没有性能实测可证明大型海图的成本。
- **扩图，P3。** 小图可保留规则数据与视图各自读取的结构；需要多图编辑时再考虑地图配置资产、规则网格和图层。海岸线视觉可以比边界精细，通行和路径仍应有一致的几何来源。当前没有必须引入的海面插件。
