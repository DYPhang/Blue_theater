# Blue Theater 项目交接

更新于 2026 年 12 月 3 日，北京时间。

## 当前任务

用户已试玩「找回接触，按深度撤离」并明确要求归并。正式项目现有普通航标训练和独立撤离关，均已重建可双击的 Windows 版本。撤离关先取得报告，再通过一次失败请求确认失联，重新取得报告后，以 4～6 米深度从金色航标撤离。改动待用户提交。

- [GDD v0.1 玩法草稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD.docx>)。保留单艇潜航、舱内仪表、海图和有限情报这条主线，提出「静默过海峡」「盲航寻黑匣」等任务。
- [GDD v0.2 工程校准稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD (1).docx>)。可作设计参考。它写的逐日任务、键位裁定、配置类和技术选型都是提案。后续按用户明确提出的任务实施。
- [Blue Theater 玩法构想](<C:/Users/pengdingyi/Desktop/Blue Theater玩法构想.docx>)。原稿包含《深海迷雾》的有限情报和隐蔽取舍、《潮汐纪元》的洋流与潮汐通行、《铁锈舰队》的配装和资源循环。建议先用驾驶档位支撑定位和观察，再判断哪些原稿系统对单艇玩法有用。两份 GDD 中车钟与噪音的方案是提案，桌面文档未改动。
- [原开发路线](<C:/Users/pengdingyi/Desktop/潜艇模拟游戏_Codex开发路线.docx>)。近期以单艇、水下、有限信息与短任务为主。海图指挥和可操控水面舰船属于后期。使用原创虚构场景和抽象游戏规则。

## 已完成与可复用内容

- 正式工程在 `D:\Blue Theater`，Unity `6000.3.29f1`。单艇训练入口是 [SubmarineTraining.unity](Assets/Scenes/SubmarineTraining.unity)。旧原型入口是 [Main.unity](Assets/Scenes/Main.unity)。
- 已实现五档车钟、渐进加减速、渐进转向、按住升降、松手保持深度、舱内外切换、航标通关和重置。水平方向用 XZ，Y 为高度，水面为 0，+Z 对应 000°。正式车钟目标速度是 **−1.5、0、1、3、5 米/秒**。升降共用 **1 米/秒**，深度 **0～10 米**。转向现在有标准与精细两档，短按分别为 **15°/5°**，持续转向分别为 **30°/秒、12°/秒**。金色航标通过条件为进入半径 **3 米**的圈且深度在 **4～6 米**。
- 正式版 `W/S` 加减一档，空格下达停车指令并逐渐滑停，鼠标可直接选档。 `A/D` 转向，`Q/E` 按住下潜和上浮。练习 5 的 `M` 键海图已归并并纳入 `5b622ca`。海图显示本艇、航标和北向，`Tab` 去舱外时隐藏，回舱后恢复，`R` 重来时关闭并清除报告和重获结果。
- 正式版现已支持 `Esc` 暂停与继续，菜单内可重开本关。暂停冻结艇位、航向、深度和训练用时。继续恢复原前进或倒车指令，按恢复时的键盘状态处理持续升降和转向。重开回到舱内、水面、`000°` 和停车状态，海图关闭，计时从零开始。
- [NavigationHelm](Assets/SubmarineTraining/Runtime/NavigationHelm.cs) 读取输入并绘制 IMGUI，[NavigationCourse](Assets/SubmarineTraining/Runtime/NavigationCourse.cs) 推进控制并判定到达，[SubmarineMotor](Assets/SubmarineTraining/Runtime/SubmarineMotor.cs) 执行平面运动，[SubmarineDepth](Assets/SubmarineTraining/Runtime/SubmarineDepth.cs) 管理深度，[NavigationChart](Assets/SubmarineTraining/Runtime/NavigationChart.cs) 投影海图。
- [正式 Windows 试玩版](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 与验证版在暂停归并时构建，零错误、零警告。资源检查覆盖 74 个文件，正式验证播放器退出码为 0，**80 项全部通过**。日志为 `Builds/SubmarineTrainingVerification/pause-merge-player.log`，命令见 [潜艇航行训练](docs/submarine-training.md#可重复执行的命令)。练习 6 的窗口版另实测了 Esc 和两个菜单按钮，长按及松开跨暂停的组合由验证播放器模拟。
- 本轮正式归并基线是 `main` 与 `origin/main` 的 `9a92fe8`「202612032156」，已提交转向精调。撤离关复制为新场景 `SubmarineEvacuation.unity` 并有独立 GUID，普通 `SubmarineTraining.unity` 继续使用原场景。待提交文件包括新场景及其 `.meta`、`NavigationCourse.cs`、`NavigationHelm.cs`、`TrainingVerification.cs`、`SubmarineTrainingBuild.cs`、正式试玩说明和本文件。
- `D:\Blue Theater Exercises` 现有十一个独立练习工程。练习 5 在 `Blue Theater Chart Practice`，练习 6 在 `Blue Theater Pause Practice`，练习 7 在 [Blue Theater Contact Practice](<D:/Blue Theater Exercises/Blue Theater Contact Practice>)，练习 8 在 [Blue Theater Tracking Practice](<D:/Blue Theater Exercises/Blue Theater Tracking Practice>)，练习 9 在 [Blue Theater Recovery Practice](<D:/Blue Theater Exercises/Blue Theater Recovery Practice>)，练习 10 在 [Blue Theater Telegraph Practice](<D:/Blue Theater Exercises/Blue Theater Telegraph Practice>)，练习 11 在 [Blue Theater Contact Run Practice](<D:/Blue Theater Exercises/Blue Theater Contact Run Practice>)。四周计划和游戏全栈教材在 [12 月学习资料](<D:/Blue Theater Exercises/学习资料/2026年12月>)。
- 练习 7 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Contact Practice/Builds/Windows/BlueTheaterContactPractice.exe>) 和 [操作说明](<D:/Blue Theater Exercises/Blue Theater Contact Practice/练习7操作说明.txt>) 已就绪。首次按 `M` 收到初始报告，第 5 秒报告过期、圈变淡并扩大，第 9 秒更新、圈移位并缩小。在 4～6 米深度穿过更新后的圈可完成观测。`Esc` 暂停时报告计时冻结，`R` 清空报告和完成状态。
- 练习 7 把报告规则放在 `ObservationExercise.cs`，由 `NavigationHelm` 推进和重置，由 `NavigationChart` 投影。资源检查覆盖 76 个文件，两份 Windows 构建均为零错误、零警告。验证播放器退出码 0，**92 项全部通过**，其中 12 项为本练习新增。日志在练习工程的 `Builds/Verification/contact-player.log`。实际窗口核对了初始报告、过期效果、暂停冻结、继续后刷新和重开。驶入观测区的深度与位置判定由验证程序覆盖，完整航线待用户试玩。
- 练习 8 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Tracking Practice/Builds/Windows/BlueTheaterTrackingPractice.exe>) 与 [操作说明](<D:/Blue Theater Exercises/Blue Theater Tracking Practice/练习8操作说明.txt>) 已就绪。开图后按 `F` 或点击按钮请求报告，间隔 3 秒。报告 5 秒后过期。旧报告中心固定在采样时取得的网格中心，半径随年龄扩大。每次新报告按当时的位置重新计算，短时间内可能落在同一格。
- 练习 8 的 `ObservationExercise.TargetPositionAt` 按训练时间计算虚构目标位置，使用四个固定路点循环。目标只有逻辑位置，用来验证报告机制。海图只收到观测报告。原金色航标的深度训练仍可完成，完成后整局冻结，需重开才能继续观测。
- 练习 8 用 Unity 6000.3.29f1 构建 Windows 试玩版和验证版，均零错误、零警告。验证版以 `-batchmode -nographics -submarine-training-smoke-test` 运行，日志在练习 8 的 `Builds/Verification/tracking-player.log`。退出码 0，**96 项全部通过**，含 80 项既有驾驶回归、16 项移动目标与报告验证。实际窗口确认了开图无报告、键盘首次请求、进入冷却、暂停冻结、旧圈变淡扩大、点击取新报告、行驶途中刷新，以及重开清空。
- 正式归并在 Unity 6000.3.29f1 中完成。资源检查读了 76 个文件，零错误、零警告。正式 Windows 试玩版和验证版均零错误、零警告，验证播放器退出码 0，**96 项全部通过**。正式窗口也实测了 `M` 开图、`F` 取首份报告、报告过期、鼠标取第二份报告以及暂停菜单重开后清空报告。正式构建与验证日志在 `Builds/SubmarineTrainingVerification/tracking-merge-*.log`，试玩步骤见 [潜艇航行训练](docs/submarine-training.md#观测移动目标)。
- 练习 9 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Recovery Practice/Builds/Windows/BlueTheaterRecoveryPractice.exe>) 和 [操作说明](<D:/Blue Theater Exercises/Blue Theater Recovery Practice/练习9操作说明.txt>) 已就绪。只用虚构的 20 米水平范围判定本次观测请求。有效请求无论成败都有 3 秒间隔；失败提示「未取得新报告」，保留旧圈、报告时间和编号。已有报告的情况下，失败后的第一次成功提示「接触已恢复」。练习没有独立胜负，原金色航标仍可用于训练。
- 练习 9 资源检查覆盖 76 个文件。两份 Windows 构建均零错误、零警告。验证播放器退出码 0，**109 项全部通过**，含 96 项回归与 13 项新增检查。日志位于练习 9 的 `Builds/Verification/recovery-player.log`。在实际窗口用 `R`、`M`、`F` 获取首份报告，等训练用时约 20 秒取得失败提示，随后向北开约 7 秒并重新请求，确认显示「接触已恢复」和报告 2。
- 练习 10 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Telegraph Practice/Builds/Windows/BlueTheaterTelegraphPractice.exe>) 与 [操作说明](<D:/Blue Theater Exercises/Blue Theater Telegraph Practice/练习10操作说明.txt>) 已就绪。倒车、停车、慢进、巡航、全速分别为 −1.5、0、1、3、5 米/秒。加速每秒变 1.5 米/秒，减速每秒变 2 米/秒，均是训练调参值。 `W/S` 或上下方向键逐档切换，空格直达停车，鼠标可直接选任意档。车钟与实际方向、航速分开显示。巡航滑停约 1.5 秒、2.25 米。前后换向必须先过零。
- 练习 10 主要改动 `NavigationCourse.cs`、`NavigationHelm.cs`、`TrainingVerification.cs`，沿用 `SubmarineMotor` 的弧线位移及 `SubmarineDepth` 的升降。资源检查覆盖 76 个文件，两份 Windows 构建均零错误、零警告，**111 项自动检查通过**，含 15 项新专项检查和 96 项按新航速模型修订的回归。窗口实测了 `W/S`、鼠标直接换档、巡航切倒车、空格滑停、暂停冻结航速和继续归零。慢进在 5 米通过航标由验证播放器覆盖。日志位于练习 10 的 `Builds/Verification/telegraph-*.log`。
- 练习 11 的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Contact Run Practice/Builds/Windows/BlueTheaterContactRunPractice.exe>) 与 [操作说明](<D:/Blue Theater Exercises/Blue Theater Contact Run Practice/练习11操作说明.txt>) 已就绪。先取首份报告，起点约 20 秒时再请求并失联。保持向北慢进，第一次重试后比较两种选择。左侧显示即时预计滑停，从第一次有效失败起计时，重获时保存用时与当时预计滑停。
- 练习 11 资源检查覆盖 76 个文件，两份 Windows 构建均零错误、零警告，**136 项自动检查全部通过**。同一路线、每隔 3 秒准时请求的自动验证中，慢进 15 秒重获并预计滑 0.25 米，第一次重试失败后加到巡航 9 秒重获并预计滑 2.25 米。窗口实测了加档路线、暂停、重获与停车后读数保留、重开清空。该次窗口操作从失败到重获约 9.7 秒。日志在练习 11 的 `Builds/Verification/contact-run-*.log`。
- 正式归并后，原 [Windows 试玩入口](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 已重建。资源检查覆盖 76 个文件，两份 Windows 构建均零错误、零警告，验证播放器退出码 0，**136 项全部通过**。正式窗口也实测了第一次观测、失联、暂停、加档重获、滑停与重开清空，手动加档路线约 9.7 秒重获。更新的 [操作说明](docs/submarine-training.md#对照慢进与巡航) 包含换档与航标走法。日志在 `Builds/SubmarineTrainingVerification/contact-run-merge-*.log`。
- [转向精调 Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Fine Steering Practice/Builds/Windows/BlueTheaterFineSteeringPractice.exe>) 和 [操作说明](<D:/Blue Theater Exercises/Blue Theater Fine Steering Practice/转向精调操作说明.txt>) 已就绪。标准模式短按 15°、持续 30°/秒，精细模式短按 5°、持续 12°/秒。按 `T` 或点航向仪下方模式按钮，`A/D`、左右方向键和鼠标转向按钮复用同一档。暂停冻结转向，切换舱内外保留档位，重开恢复标准档。
- 转向精调改动集中在 `NavigationCourse.cs`、`NavigationHelm.cs`、`TrainingVerification.cs`。两份 Windows 构建零错误、零警告，资源检查覆盖 76 个文件，**150 项自动检查通过**，含 136 项原回归与 14 项专项。正式计划的 5 米深度过标已在验证播放器覆盖。实际窗口实测键盘和鼠标切档与点按，向北故意开偏后把艇头从 045° 修到 040°，航标偏差由 6° 降到 1°。日志在转向精调工程的 `Builds/Verification/fine-steering-*.log`。
- 正式归并后，原 [Windows 试玩入口](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 已重建，资源检查覆盖 76 个文件，试玩版和验证版均零错误、零警告，正式验证播放器退出码 0，**150 项全部通过**。实际窗口用 `T` 切到精细档，完成从 015° 到 020° 的修正，再点按钮切回标准档。正式操作见 [渐进转向与精调](docs/submarine-training.md#渐进转向与精调)。日志位于 `Builds/SubmarineTrainingVerification/fine-steering-merge-*.log`。
- 撤离任务的 [Windows 试玩版](<D:/Blue Theater Exercises/Blue Theater Evacuation Practice/Builds/Windows/BlueTheaterEvacuationPractice.exe>) 和 [操作说明](<D:/Blue Theater Exercises/Blue Theater Evacuation Practice/找回接触与撤离操作说明.txt>) 已就绪。阶段由 `NavigationCourse` 根据真实观测结果推进。原代码的圆圈防穿越和深度判定都加了同一个撤离资格检查。独立场景开启 `requireContactRecovery`，其他场景默认关闭。驾驶台用 `NavigationHelm` 显示当前任务和所缺条件。
- 撤离任务资源检查覆盖 76 个文件，零错误、零警告。两个 Windows 构建均零错误、零警告。验证播放器退出码 0，**166 项全部通过**，包含 150 项原回归和 16 项任务检查。Windows 窗口实测了开局、首份报告、确认失联、暂停、加档重获，并看见「前往撤离航标」。完整撤离、结算冻结和清除任务状态由验证播放器覆盖。日志在撤离练习的 `Builds/Verification/evacuation-*.log`。
- 归并后用户可双击 [正式撤离关](Builds/SubmarineEvacuation/BlueTheaterEvacuation.exe) 或 [普通航标训练](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe)。编辑器里分别使用 **Build Submarine Evacuation for Windows** 和 **Build Submarine Training for Windows**。操作见 [正式试玩说明](docs/submarine-training.md#找回接触按深度撤离)。
- 正式归并的资源检查覆盖 78 个文件。两份正式 Windows 试玩版和一份验证版均零错误、零警告。**168 项运行检查全部通过**。验证版先启动普通训练，再实际加载独立撤离场景，检查真实场景开关、任务阶段、提前过标不成功、深度限制、过关冻结与清空。正式窗口核对了两个入口并验证了撤离关首次请求后的阶段提示。日志位于 `Builds/SubmarineTrainingVerification/evacuation-merge-*.log`。

## 待确认与方案风险

- 当前没有构建或验证阻塞。用户已验收独立撤离关。下一关改动范围、路线深度与距离待用户确定。正式升降依旧按住 `Q/E`、松手保持，默认每秒 1 米。用户认可升降慢档手感，但此前检查的正式源码与 D 盘练习目录没有单独的升降慢档版本。若后续要求加入慢档，先定位原版本或确认数值。
- 训练用时由 `NavigationCourse.Advance` 按帧累加，车钟、观测和找回计时都按现有的仿真推进运行。离散仿真时钟、第二关和结算仍属于计划。GDD 写的 Git 故障及练习副本删除与实查结果不符。
- v0.2 把车钟重构、深度扩到 40 米、情报与潜行规则排在相邻阶段。此次建议单独验证车钟和速度反馈，保持训练原尺度。这样能独立判断惯性对靠标、修正和观测位置的影响。
- 现成深度控制接受小数。方案的 0～8、9～30、31～40 米之间存在 8.5、30.5 米之类的区间空档。未来先定义连续区间、上下界归属和浅区通行规则，再同步调整海底、仪表刻度和训练验证。文档里的固定深度与探测数值仅用于虚构原型的平衡讨论。
- 舱外观察和海图需要一致的情报边界。未来做有限信息时，先决定玩家何时可以仅看到地形、何时可以看到观察目标。否则切舱外就可能直接得到海图原本留给玩家判断的答案。
- 推荐待确认的玩法取向是舱内驾驶优先、先做观察与避让、海图提供直观的模糊提示，声音随后增强反馈。水面舰船按观察对象、任务互动、可指挥单位的顺序扩展。用户仍可根据试玩选择。

## 下一步

1. 用户可从正式入口抽查撤离关和普通训练，随后提交本轮归并。
2. 下一项建议做独立「两条撤离路线」。重获接触后，在海图选择近一些但深度窗口窄的航标，或绕远一些但深度窗口更宽的航标。先用现有海图、车钟、转向和深度做出选择。两条路线的长度和具体深度保留为测试参数，接受用户反馈后再定。
3. 若批准开发，至少验证两条路线都能从同一重获位置抵达、选择与提示清晰、每条路线按自身深度判定、暂停和重开清空本轮状态。地形规则和复盘提示按后续需求安排。

## 踩过的坑

- 空格已有停车功能。把它分给另一项操作会破坏原训练和玩家习惯。将来需要主动探测时，GDD 提议的 F 可作为候选键。
- 短按 A/D 每次设定相差 15° 的目标航向，长按约 0.25 秒进入连续转向。暂停和恢复时要检查按住计时与已排队的转向目标，防止重复触发一步或带着旧输入继续转。鼠标按钮也有自己的输入路径，需要与键盘一起验证。
- 精调切换不改已排队的指令航向，也不清除按住计时。速率立即按新档执行，后续点按使用当前步长。航标偏差文字独立于档位显示，避免标准档把 6° 偏差标成正前方。长按松手的行为由自动验证覆盖，不把窗口短按测试描述成手动长按。
- 当前 `NavigationHelm.Update` 使用 `Time.deltaTime`。暂停同时挡住驾驶输入和 IMGUI 驾驶按钮，菜单保留继续及重开。点击继续不应透传给同一位置上的驾驶按钮。鼠标长按状态进入或离开暂停时清除，键盘长按在恢复时重新读取。将来给观察标记加时效时，计时应接训练的推进路径。
- 海图按水平位置计算。只升降时箭头应原地不动，北保持朝上。高航速越过航标圈由移动线段检查覆盖，未来调车钟和时间步长时要保留这项回归。
- 正式版 `Moving` 已改为由实际速度判定。船头航向仍指船头，倒车只改变位移方向。车钟停车和关卡结果冻结分别处理，避免通关后继续滑行。旧验证中的固定秒数与匀速距离断言已按新速度模型调整，继续保留功能回归。
- 练习 10 在同一帧发生换向时将移动分到速度为零的前后两段，分别做航标检查。航向沿用现有的按帧弧线位移。暂停读取冻结时的航速，不能把暂停误显示成实际归零。空格指的是下达停车，`R` 与通关才清零运动状态。
- 使用仓库固定 Unity 版本和正式的 `SubmarineTrainingBuild` 入口。独立练习有自己的程序名和打包路径，归并时按差异移植代码及所需的 `.meta`。修改前先看 `git status`，避免把独立练习的产品设置和打包路径带进正式项目。
- 本轮确认练习 8 的三个修改脚本仅包含主动观测与显示的差异。新增 `ObservationExercise.cs` 与其 `.meta` 配对迁移。两版共用场景和既有驾驶逻辑，正式构建要走仓库原有脚本并确认输出是 `BlueTheaterSubmarineTraining.exe`。
- 练习 9 分开记录最近一次有效请求和最近一次成功报告。失败要推进请求冷却，旧报告时间和编号要继续使用。冷却中的按键和暂停时的请求没有执行，不能覆盖上一条结果。开局观测超时可以按 `R` 重来。第二步看左上角的训练用时，避免按现实时间计暂停。
- 练习 11 的重获计时从上一份有效报告之后的首次失败开始。之后连续失败不能把计时归零。第一次就未找到目标时没有可重获的接触，之后成功仍是首份报告。预计滑停距离按同一减速率由实际速度计算，重获时保存快照。练习 9 原来的 7 秒匀速北向是 21 米，练习 11 从静止挂巡航 7 秒实际是 18 米，不能沿用旧位移断言。
- 撤离任务区分报告过期和确认丢失。过期只更新海图显示，必须在已有报告后请求失败才开始寻找。重获后锁存撤离资格，后续旧报告过期不会取消。航标有「已在圈内」和「运动线段穿圈」两个成功入口，都必须检查阶段与深度。提前进圈或深度不合格时可以继续操艇，任务不会提前结束。
- 正式撤离关和普通训练共用脚本但使用不同场景和构建入口。新场景的 `.meta` 使用新 GUID，独立场景开关只在撤离关启用。验证播放器实际切换场景，避免靠在同一场景里手动翻开关造成误判。场景地形目前各自序列化，若将来调整两边共有几何，再考虑提取共享资源。
- 报告计时跟随训练时间。`OnGUI` 重绘与收起海图无权重置时间。练习 7 首次开图触发初始报告，练习 8 首次开图只显示请求按钮。重开清除报告、冷却和路线进度。海图缩放纳入圈的半径，扩大时画面可能缩放，应以海图上的其他符号作位置参照。练习 8 的海图只接收报告中的近似位置，切到舱外也不会暴露逻辑目标坐标。
- 区分构建、自动回归和亲手试玩。播放器运行检查验证位置、深度、任务状态，窗口操作核对真实键盘与显示。练习 6 的初版菜单挡住航向仪，最终移到屏幕上方，方便暂停时对照各项数值。

## 会话内其他事项

- Gemini 官方 Windows 客户端已确认登录后出现 `p=no_access`，桌面上传还未成功。用户以前能在手机 App 登录，并已提交反馈。另有 Gemini Code Assist 个人版地区提示，出现在哪个入口尚未作为聊天客户端故障的证据。
- Minecraft 现有《山腰小屋与末影龙》存档已保存山腰温泉、暗门和书房，疏伐 7 棵树，保留周围林带。两处机关已验证，角色存为生存模式站在温泉边，改建前备份在 `D:\Minecraft\Backups`。
