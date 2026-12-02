# Blue Theater 项目交接

更新于 2026 年 12 月 2 日，北京时间。

## 当前任务

本轮把独立练习 6 的暂停、继续和重开归并到正式单艇训练场景，重建 Windows 试玩版并完成回归。用户明确由自己提交。下一阶段建议做一项水下观察与判断练习，详情见「下一步」。

- [GDD v0.1 玩法草稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD.docx>)。保留单艇潜航、舱内仪表、海图和有限情报这条主线，提出「静默过海峡」「盲航寻黑匣」等任务。
- [GDD v0.2 工程校准稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD (1).docx>)。可作设计参考。它写的逐日任务、键位裁定、配置类和技术选型都是提案。后续按用户明确提出的任务实施。
- [原开发路线](<C:/Users/pengdingyi/Desktop/潜艇模拟游戏_Codex开发路线.docx>)。近期以单艇、水下、有限信息与短任务为主。海图指挥和可操控水面舰船属于后期。使用原创虚构场景和抽象游戏规则。

## 已完成与可复用内容

- 正式工程在 `D:\Blue Theater`，Unity `6000.3.29f1`。单艇训练入口是 [SubmarineTraining.unity](Assets/Scenes/SubmarineTraining.unity)。旧原型入口是 [Main.unity](Assets/Scenes/Main.unity)。
- 已实现前进、倒车、停车、渐进转向、按住升降、松手保持深度、舱内外切换、航标通关和重置。水平方向用 XZ，Y 为高度，水面为 0，+Z 对应 000°。默认航速 **3 米/秒**，升降 **1 米/秒**，深度 **0～10 米**。通关条件是进入半径 **3 米**的圈且深度在 **4～6 米**。
- `W/S` 前进和倒车，空格停车，`A/D` 转向，`Q/E` 按住下潜和上浮。练习 5 的 `M` 键海图已归并、得到用户确认并纳入 `5b622ca`。海图显示本艇、航标和北向，`Tab` 去舱外时隐藏，回舱后恢复，`R` 重来时关闭。
- 正式版现已支持 `Esc` 暂停与继续，菜单内可重开本关。暂停冻结艇位、航向、深度和训练用时。继续恢复原前进或倒车指令，按恢复时的键盘状态处理持续升降和转向。重开回到舱内、水面、`000°` 和停车状态，海图关闭，计时从零开始。
- [NavigationHelm](Assets/SubmarineTraining/Runtime/NavigationHelm.cs) 读取输入并绘制 IMGUI，[NavigationCourse](Assets/SubmarineTraining/Runtime/NavigationCourse.cs) 推进控制并判定到达，[SubmarineMotor](Assets/SubmarineTraining/Runtime/SubmarineMotor.cs) 执行平面运动，[SubmarineDepth](Assets/SubmarineTraining/Runtime/SubmarineDepth.cs) 管理深度，[NavigationChart](Assets/SubmarineTraining/Runtime/NavigationChart.cs) 投影海图。
- [正式 Windows 试玩版](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 与验证版均在本轮重新构建，零错误、零警告。资源检查覆盖 74 个文件，正式验证播放器退出码为 0，**80 项全部通过**。日志为 `Builds/SubmarineTrainingVerification/pause-merge-player.log`，命令见 [潜艇航行训练](docs/submarine-training.md#可重复执行的命令)。练习 6 的窗口版另实测了 Esc 和两个菜单按钮，长按及松开跨暂停的组合由验证播放器模拟。
- 本轮前 `main` 与 `origin/main` 同在 `5b622ca`，工作区干净。归并后的工作区包含 `NavigationCourse.cs`、`NavigationHelm.cs`、`TrainingVerification.cs`、`docs/submarine-training.md` 和 `HANDOFF.md`，交由用户提交。
- `D:\Blue Theater Exercises` 现有六个独立练习工程。练习 5 在 `Blue Theater Chart Practice`，练习 6 在 `Blue Theater Pause Practice`。四周计划和游戏全栈教材在 [12 月学习资料](<D:/Blue Theater Exercises/学习资料/2026年12月>)。

## 待确认与方案风险

- 当前技术流程可以验证和打包。等待用户在正式试玩版复核暂停体验并提交归并，下一练习以其提交为起点。
- 训练用时已有入口，当前是 `NavigationCourse.Advance` 按帧累加。统一离散仿真时钟、车钟档位、接触信息、巡逻单位、第二关和结算仍属于计划。GDD 写的 Git 故障及练习副本删除与实查结果不符。
- 方案把车钟重构、深度扩到 40 米、抬高地形要求、情报系统、巡逻 AI 和第二关集中到一周，对单人练习节奏偏重。暂停闭环已实现，先从一个观察判断验证玩法。
- 现成深度控制接受小数。方案的 0～8、9～30、31～40 米之间存在 8.5、30.5 米之类的区间空档。未来先定义连续区间、上下界归属和浅区通行规则，再同步调整海底、仪表刻度和训练验证。文档里的固定深度与探测数值仅用于虚构原型的平衡讨论。
- 舱外观察和海图需要一致的情报边界。未来做有限信息时，先决定玩家何时可以仅看到地形、何时可以看到观察目标。否则切舱外就可能直接得到海图原本留给玩家判断的答案。
- 推荐待确认的玩法取向是舱内驾驶优先、先做观察与避让、海图提供直观的模糊提示，声音随后增强反馈。水面舰船按观察对象、任务互动、可指挥单位的顺序扩展。用户仍可根据试玩选择。

## 下一步

1. 用户在正式版复核一趟 W 前进、按住 Q 后 Esc 暂停、松 Q、继续和重开，再提交暂停归并。
2. 下一次独立练习建议做「过期的海图标记」。复用现有驾驶台、海图和暂停，放一条脚本生成的虚构观察提示，显示上次出现的大致区域和经过时间，并提供一次预定的位置更新。让玩家选择按旧标记先开过去，或等更新后再出发。
3. 练习的验收是能说清新旧标记的差别，更新会引发一次驾驶决策，暂停不消耗标记时间，重开清掉上次记录。先测这一件事，再根据手感决定是否加入沿固定路线移动的中立船只。

## 踩过的坑

- 空格已有停车功能。把它分给另一项操作会破坏原训练和玩家习惯。将来需要主动探测时，GDD 提议的 F 可作为候选键。
- 短按 A/D 每次设定相差 15° 的目标航向，长按约 0.25 秒进入连续转向。暂停和恢复时要检查按住计时与已排队的转向目标，防止重复触发一步或带着旧输入继续转。鼠标按钮也有自己的输入路径，需要与键盘一起验证。
- 当前 `NavigationHelm.Update` 使用 `Time.deltaTime`。暂停同时挡住驾驶输入和 IMGUI 驾驶按钮，菜单保留继续及重开。点击继续不应透传给同一位置上的驾驶按钮。鼠标长按状态进入或离开暂停时清除，键盘长按在恢复时重新读取。将来给观察标记加时效时，计时应接训练的推进路径。
- 海图按水平位置计算。只升降时箭头应原地不动，北保持朝上。高航速越过航标圈由移动线段检查覆盖，未来调车钟和时间步长时要保留这项回归。
- 使用仓库固定 Unity 版本和正式的 `SubmarineTrainingBuild` 入口。独立练习有自己的程序名和打包路径，归并时按差异移植代码及所需的 `.meta`。修改前先看 `git status`，现有未提交内容是暂停归并及相关说明。
- 区分构建、自动回归和亲手试玩。播放器运行检查验证位置、深度、任务状态，窗口操作核对真实键盘与显示。练习 6 的初版菜单挡住航向仪，最终移到屏幕上方，方便暂停时对照各项数值。

## 会话内其他事项

- Gemini 官方 Windows 客户端已确认登录后出现 `p=no_access`，桌面上传还未成功。用户以前能在手机 App 登录，并已提交反馈。另有 Gemini Code Assist 个人版地区提示，出现在哪个入口尚未作为聊天客户端故障的证据。
- Minecraft 现有《山腰小屋与末影龙》存档已保存山腰温泉、暗门和书房，疏伐 7 棵树，保留周围林带。两处机关已验证，角色存为生存模式站在温泉边，改建前备份在 `D:\Minecraft\Backups`。
