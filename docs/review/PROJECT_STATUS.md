# Blue Theater 项目现状

审查日期：2026-11-26。基线为本地 `main` 的 `23446ce`，同时审查了当时工作区里的舰船改动。项目方向是 Unity 2D 俯视海战 RTS。玩法尚未定案，早期需求里的战斗规则和 README 的完整 RTS 示例均作为候选。

## 工程与调用关系

| 位置 | 当前内容 |
|---|---|
| [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt) | Unity 6.3 LTS，`6000.3.29f1`，修订 `96d2fe17529c`。Windows x64 为本次验证目标。 |
| [Packages](../../Packages) | 8 个直接依赖，锁文件共 9 项，全部为 Unity 内置模块。使用 Built-in Render Pipeline。 |
| [Main.unity](../../Assets/Scenes/Main.unity#L122) | 唯一项目场景，保存两个根对象：相机（含 AudioListener）和带 `GameManager` 的对象。其脚本 GUID 与 `GameManager.cs.meta` 匹配，全长路径冷导入已验证可绑定。 |
| [GameManager.cs](../../Assets/Scripts/GameManager.cs#L11) | `Awake` 配置相机、按 `GameConfig` 生成 3 个岛和 4 条边界，再生成己方船。矩形统一走 `CreateBox → CreateSquareSprite`。 |
| [GameConfig.cs](../../Assets/Scripts/GameConfig.cs#L9) | 集中保存地图尺寸、岛矩形、颜色、舰船占位参数，提供坐标裁剪。 |
| [Ship.cs](../../Assets/Scripts/Ship.cs#L15) | 船由 `GameManager` 在运行时添加组件并调用 `Init`。属性提供给后续任务读取，`Position` 映射到 Transform，`OwnShip` 提供开局引用。 |
| [PrototypeSceneSetup.cs](../../Assets/Scripts/Editor/PrototypeSceneSetup.cs#L12) | Editor 菜单创建空场景、加相机和总控、保存到固定路径并设置构建列表。普通打开场景和运行游戏走 `Main → Awake`。 |
| `Assets/Art`、`Audio`、`Data`、`Prefabs`、`Resources` | 目录和元数据已就位，当前各只有占位文件。没有独立材质、Shader、地形、船预制体或配置资产。 |
| `ProjectSettings`、`.vscode`、`docs`、`requestment` | 引擎配置、共享字体大小、环境记录和阶段需求。`.agents/skills` 是技能源，`.claude/skills` 是 Claude 的加载副本。各 51 个文件的路径和哈希相同，均在运行时依赖之外。 |

## 与既有任务卡对照

| 阶段 | 状态 | 依据 |
|---|---|---|
| G0 / T0 环境和工程骨架 | 编辑器、授权、导入编译、运行及 SSH 已验证。默认 Windows 打包缺少构建场景。临时副本用短路径冷导入另有可复现的脚本绑定问题，全长路径构建及启动已交叉验证。 | `aadf4b9`、[环境检查](ENVIRONMENT_REVIEW.md)。 |
| G1 基础学习 | 无法从仓库判断个人进度。 | [地基对照清单](../../requestment/海战游戏_打地基需求对照清单.md) 列有练习。 |
| G2 结构设计 | 已有职责、状态、开火和存档示例。没有找到独立的 G2 验收产出，用户也未确认这些玩法。 | [G2/G3 需求](../../requestment/海战游戏_G2结构认知与G3原型需求文档.md#L41)、本地七个提交。 |
| T1 静态海域与边界 | 海色、三岛、边界线有实现，边界裁剪函数有实现。单位约束的行为验收留到移动接入；当前宽高比存在边界裁切。 | `23446ce`、`GameManager.SpawnBoundary`、`GameConfig.ClampToMap`、[海面分析](OCEAN_REVIEW.md)。 |
| T2 己方舰船 | **工作区已实现占位生成与初始属性，尚未提交。** 舰船为一块浅蓝精灵，初始点 `(-7,-3)`，100 HP，速度 3、射程 4、伤害 25，朝向 0°，初始存活且己方。 | `GameManager.cs:54–60`、`Ship.cs:15–43`、[运行记录](ENVIRONMENT_REVIEW.md#运行验证)。 |
| T3–T8 | 点选、移动、敌舰、交战、胜负、界面与重开均为计划。 | 任务卡 `T3–T8`，`Assets/Scripts` 只有上述 4 个脚本。 |
| 完整 RTS | 资源、船厂、基地、编队、战争迷雾、AI、联机等是构想或以后可讨论的模块。 | `README.md:28–48`、阶段 0 需求和 G3 的范围约定。 |

## Git 和交接记录

- `709cee0` 初始化工具和工程目录，`2f2d1da`、`2895d61` 记录版本和自检，`334b6d5` 只新增 VS Code 字体大小，`bd80701` 更新 Unity 安装说明。
- `aadf4b9` 增加 Unity 2D 项目配置与阶段需求，`23446ce` 加入 Main、编辑器工具与海域。审查时远程 `main` 为 `bd80701`，本地领先两次提交。当前 T2 改动由 `GameConfig.cs`、`GameManager.cs` 的修改及新建 `Ship.cs`、`Ship.cs.meta` 构成。
- `CLAUDE.md:15` 对工具安装的描述和 `docs/环境版本.md:81,107–112,122–130` 的许可证、远程、源码状态已部分过时，其中远程状态在同一文档内也有前后差异。项目版本、Git 和本次运行记录优先。
- 现存记录是仓库历史、项目文档和 Unity 日志。旧 Claude 聊天及用户级设置未读，无法逐条确认个人贡献或历史操作。
