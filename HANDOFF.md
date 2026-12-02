# Blue Theater 项目交接

更新于 2026 年 12 月 2 日，北京时间。

## 当前任务

用户试玩并确认归并练习 8「移动目标的观测报告」。观察规则已移植到正式 `SubmarineTraining` 场景的运行脚本，Windows 正式试玩版和验证版已重建。目标沿预设路线移动，玩家主动请求才会获得新的大致位置。正式版等待用户试玩复核，Git 提交由用户处理。

- [GDD v0.1 玩法草稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD.docx>)。保留单艇潜航、舱内仪表、海图和有限情报这条主线，提出「静默过海峡」「盲航寻黑匣」等任务。
- [GDD v0.2 工程校准稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD (1).docx>)。可作设计参考。它写的逐日任务、键位裁定、配置类和技术选型都是提案。后续按用户明确提出的任务实施。
- [原开发路线](<C:/Users/pengdingyi/Desktop/潜艇模拟游戏_Codex开发路线.docx>)。近期以单艇、水下、有限信息与短任务为主。海图指挥和可操控水面舰船属于后期。使用原创虚构场景和抽象游戏规则。

## 已完成与可复用内容

- 正式工程在 `D:\Blue Theater`，Unity `6000.3.29f1`。单艇训练入口是 [SubmarineTraining.unity](Assets/Scenes/SubmarineTraining.unity)。旧原型入口是 [Main.unity](Assets/Scenes/Main.unity)。
- 已实现前进、倒车、停车、渐进转向、按住升降、松手保持深度、舱内外切换、航标通关和重置。水平方向用 XZ，Y 为高度，水面为 0，+Z 对应 000°。默认航速 **3 米/秒**，升降 **1 米/秒**，深度 **0～10 米**。通关条件是进入半径 **3 米**的圈且深度在 **4～6 米**。
- `W/S` 前进和倒车，空格停车，`A/D` 转向，`Q/E` 按住下潜和上浮。练习 5 的 `M` 键海图已归并、得到用户确认并纳入 `5b622ca`。海图显示本艇、航标和北向，`Tab` 去舱外时隐藏，回舱后恢复，`R` 重来时关闭。
- 正式版现已支持 `Esc` 暂停与继续，菜单内可重开本关。暂停冻结艇位、航向、深度和训练用时。继续恢复原前进或倒车指令，按恢复时的键盘状态处理持续升降和转向。重开回到舱内、水面、`000°` 和停车状态，海图关闭，计时从零开始。
- [NavigationHelm](Assets/SubmarineTraining/Runtime/NavigationHelm.cs) 读取输入并绘制 IMGUI，[NavigationCourse](Assets/SubmarineTraining/Runtime/NavigationCourse.cs) 推进控制并判定到达，[SubmarineMotor](Assets/SubmarineTraining/Runtime/SubmarineMotor.cs) 执行平面运动，[SubmarineDepth](Assets/SubmarineTraining/Runtime/SubmarineDepth.cs) 管理深度，[NavigationChart](Assets/SubmarineTraining/Runtime/NavigationChart.cs) 投影海图。
- [正式 Windows 试玩版](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 与验证版在暂停归并时构建，零错误、零警告。资源检查覆盖 74 个文件，正式验证播放器退出码为 0，**80 项全部通过**。日志为 `Builds/SubmarineTrainingVerification/pause-merge-player.log`，命令见 [潜艇航行训练](docs/submarine-training.md#可重复执行的命令)。练习 6 的窗口版另实测了 Esc 和两个菜单按钮，长按及松开跨暂停的组合由验证播放器模拟。
- 本轮基线是 `main` 和 `origin/main` 上的 `c9c0385`「为潜艇训练加入暂停、继续和重开」。练习 7 从该提交复制 Unity 工程。练习 8 从练习 7 复制 Assets、Packages、ProjectSettings 和忽略规则，具有独立的构建入口和程序名。正式归并的待提交文件是 `NavigationHelm.cs`、`NavigationChart.cs`、`TrainingVerification.cs`、新增的 `ObservationExercise.cs` 与其 `.meta`，以及试玩文档和本文件。
- `D:\Blue Theater Exercises` 现有八个独立练习工程。练习 5 在 `Blue Theater Chart Practice`，练习 6 在 `Blue Theater Pause Practice`，练习 7 在 [Blue Theater Contact Practice](<D:/Blue Theater Exercises/Blue Theater Contact Practice>)，练习 8 在 [Blue Theater Tracking Practice](<D:/Blue Theater Exercises/Blue Theater Tracking Practice>)。四周计划和游戏全栈教材在 [12 月学习资料](<D:/Blue Theater Exercises/学习资料/2026年12月>)。
- 练习 7 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Contact Practice/Builds/Windows/BlueTheaterContactPractice.exe>) 和 [操作说明](<D:/Blue Theater Exercises/Blue Theater Contact Practice/练习7操作说明.txt>) 已就绪。首次按 `M` 收到初始报告，第 5 秒报告过期、圈变淡并扩大，第 9 秒更新、圈移位并缩小。在 4～6 米深度穿过更新后的圈可完成观测。`Esc` 暂停时报告计时冻结，`R` 清空报告和完成状态。
- 练习 7 把报告规则放在 `ObservationExercise.cs`，由 `NavigationHelm` 推进和重置，由 `NavigationChart` 投影。资源检查覆盖 76 个文件，两份 Windows 构建均为零错误、零警告。验证播放器退出码 0，**92 项全部通过**，其中 12 项为本练习新增。日志在练习工程的 `Builds/Verification/contact-player.log`。实际窗口核对了初始报告、过期效果、暂停冻结、继续后刷新和重开。驶入观测区的深度与位置判定由验证程序覆盖，完整航线待用户试玩。
- 练习 8 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Tracking Practice/Builds/Windows/BlueTheaterTrackingPractice.exe>) 与 [操作说明](<D:/Blue Theater Exercises/Blue Theater Tracking Practice/练习8操作说明.txt>) 已就绪。开图后按 `F` 或点击按钮请求报告，间隔 3 秒。报告 5 秒后过期。旧报告中心固定在采样时取得的网格中心，半径随年龄扩大。每次新报告按当时的位置重新计算，短时间内可能落在同一格。
- 练习 8 的 `ObservationExercise.TargetPositionAt` 按训练时间计算虚构目标位置，使用四个固定路点循环。目标只有逻辑位置，用来验证报告机制。海图只收到观测报告。原金色航标的深度训练仍可完成，完成后整局冻结，需重开才能继续观测。
- 练习 8 用 Unity 6000.3.29f1 构建 Windows 试玩版和验证版，均零错误、零警告。验证版以 `-batchmode -nographics -submarine-training-smoke-test` 运行，日志在练习 8 的 `Builds/Verification/tracking-player.log`。退出码 0，**96 项全部通过**，含 80 项既有驾驶回归、16 项移动目标与报告验证。实际窗口确认了开图无报告、键盘首次请求、进入冷却、暂停冻结、旧圈变淡扩大、点击取新报告、行驶途中刷新，以及重开清空。
- 正式归并在 Unity 6000.3.29f1 中完成。资源检查读了 76 个文件，零错误、零警告。正式 Windows 试玩版和验证版均零错误、零警告，验证播放器退出码 0，**96 项全部通过**。正式窗口也实测了 `M` 开图、`F` 取首份报告、报告过期、鼠标取第二份报告以及暂停菜单重开后清空报告。正式构建与验证日志在 `Builds/SubmarineTrainingVerification/tracking-merge-*.log`，试玩步骤见 [潜艇航行训练](docs/submarine-training.md#观测移动目标)。

## 待确认与方案风险

- 当前没有构建或验证阻塞。正式版待用户试玩复核。下一练习的关卡条件、无新报告的提示，以及是否把这段观察做成独立任务，留给下一次玩法确认。
- 训练用时由 `NavigationCourse.Advance` 按帧累加，练习 7 和 8 都复用这个时钟。离散仿真时钟、车钟档位、观测条件与失败反馈、第二关和结算仍属于计划。GDD 写的 Git 故障及练习副本删除与实查结果不符。
- 方案把车钟重构、深度扩到 40 米、抬高地形要求、情报系统、巡逻 AI 和第二关集中到一周，对单人练习节奏偏重。暂停闭环已实现，先从一个观察判断验证玩法。
- 现成深度控制接受小数。方案的 0～8、9～30、31～40 米之间存在 8.5、30.5 米之类的区间空档。未来先定义连续区间、上下界归属和浅区通行规则，再同步调整海底、仪表刻度和训练验证。文档里的固定深度与探测数值仅用于虚构原型的平衡讨论。
- 舱外观察和海图需要一致的情报边界。未来做有限信息时，先决定玩家何时可以仅看到地形、何时可以看到观察目标。否则切舱外就可能直接得到海图原本留给玩家判断的答案。
- 推荐待确认的玩法取向是舱内驾驶优先、先做观察与避让、海图提供直观的模糊提示，声音随后增强反馈。水面舰船按观察对象、任务互动、可指挥单位的顺序扩展。用户仍可根据试玩选择。

## 下一步

1. 先在正式版按 `M`、`F` 取一份报告，等 6～8 秒再刷新。随后按 `R` 重开，复核金色航标的 4～6 米通过流程。验收后由用户提交。
2. 下一独立练习建议做「丢失接触，再找回来」。用一个简单的虚构关卡观测范围，让玩家在条件不足时看见「未取得新报告」，旧圈继续变淡和扩大。玩家需要调整自己的位置，重新取得报告。按用户确认的玩法执行。
3. 下一练习验收时，明确区分请求已就绪、请求成功、本次没有新报告。请求失败时保留最后一条有效报告的时间戳，重获观测时才替换。玩法先验证一次失去与重获的过程，之后再确定是否扩展成完整任务。

## 踩过的坑

- 空格已有停车功能。把它分给另一项操作会破坏原训练和玩家习惯。将来需要主动探测时，GDD 提议的 F 可作为候选键。
- 短按 A/D 每次设定相差 15° 的目标航向，长按约 0.25 秒进入连续转向。暂停和恢复时要检查按住计时与已排队的转向目标，防止重复触发一步或带着旧输入继续转。鼠标按钮也有自己的输入路径，需要与键盘一起验证。
- 当前 `NavigationHelm.Update` 使用 `Time.deltaTime`。暂停同时挡住驾驶输入和 IMGUI 驾驶按钮，菜单保留继续及重开。点击继续不应透传给同一位置上的驾驶按钮。鼠标长按状态进入或离开暂停时清除，键盘长按在恢复时重新读取。将来给观察标记加时效时，计时应接训练的推进路径。
- 海图按水平位置计算。只升降时箭头应原地不动，北保持朝上。高航速越过航标圈由移动线段检查覆盖，未来调车钟和时间步长时要保留这项回归。
- 使用仓库固定 Unity 版本和正式的 `SubmarineTrainingBuild` 入口。独立练习有自己的程序名和打包路径，归并时按差异移植代码及所需的 `.meta`。修改前先看 `git status`，避免把独立练习的产品设置和打包路径带进正式项目。
- 本轮确认练习 8 的三个修改脚本仅包含主动观测与显示的差异。新增 `ObservationExercise.cs` 与其 `.meta` 配对迁移。两版共用场景和既有驾驶逻辑，正式构建要走仓库原有脚本并确认输出是 `BlueTheaterSubmarineTraining.exe`。
- 报告计时跟随训练时间。`OnGUI` 重绘与收起海图无权重置时间。练习 7 首次开图触发初始报告，练习 8 首次开图只显示请求按钮。重开清除报告、冷却和路线进度。海图缩放纳入圈的半径，扩大时画面可能缩放，应以海图上的其他符号作位置参照。练习 8 的海图只接收报告中的近似位置，切到舱外也不会暴露逻辑目标坐标。
- 区分构建、自动回归和亲手试玩。播放器运行检查验证位置、深度、任务状态，窗口操作核对真实键盘与显示。练习 6 的初版菜单挡住航向仪，最终移到屏幕上方，方便暂停时对照各项数值。

## 会话内其他事项

- Gemini 官方 Windows 客户端已确认登录后出现 `p=no_access`，桌面上传还未成功。用户以前能在手机 App 登录，并已提交反馈。另有 Gemini Code Assist 个人版地区提示，出现在哪个入口尚未作为聊天客户端故障的证据。
- Minecraft 现有《山腰小屋与末影龙》存档已保存山腰温泉、暗门和书房，疏伐 7 棵树，保留周围林带。两处机关已验证，角色存为生存模式站在温泉边，改建前备份在 `D:\Minecraft\Backups`。
