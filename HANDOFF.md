# Blue Theater 项目交接

更新于 2026 年 12 月 2 日，北京时间。

## 当前任务

审阅用户提供的两份初步 GDD，对照实际工程，确定下一个可试玩的小任务。本轮完成了方案审阅、Git 和目录核对，以及现有 Windows 验证程序的回归。以下建议等待用户决定开发时点。

- [GDD v0.1 玩法草稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD.docx>)。保留单艇潜航、舱内仪表、海图和有限情报这条主线，提出「静默过海峡」「盲航寻黑匣」等任务。
- [GDD v0.2 工程校准稿](<C:/Users/pengdingyi/Desktop/Blue_Theater_GDD (1).docx>)。可作设计参考。它写的逐日任务、键位裁定、配置类和技术选型都是提案。后续按用户明确提出的任务实施。
- [原开发路线](<C:/Users/pengdingyi/Desktop/潜艇模拟游戏_Codex开发路线.docx>)。近期以单艇、水下、有限信息与短任务为主。海图指挥和可操控水面舰船属于后期。使用原创虚构场景和抽象游戏规则。

## 已完成与可复用内容

- 正式工程在 `D:\Blue Theater`，Unity `6000.3.29f1`。单艇训练入口是 [SubmarineTraining.unity](Assets/Scenes/SubmarineTraining.unity)。旧原型入口是 [Main.unity](Assets/Scenes/Main.unity)。
- 已实现前进、倒车、停车、渐进转向、按住升降、松手保持深度、舱内外切换、航标通关和重置。水平方向用 XZ，Y 为高度，水面为 0，+Z 对应 000°。默认航速 **3 米/秒**，升降 **1 米/秒**，深度 **0～10 米**。通关条件是进入半径 **3 米**的圈且深度在 **4～6 米**。
- `W/S` 前进和倒车，空格停车，`A/D` 转向，`Q/E` 按住下潜和上浮。练习 5 的 `M` 键海图已归并到正式工作区。它显示本艇、航标和北向，`Tab` 去舱外时隐藏，回舱后恢复，`R` 重来时关闭。
- [NavigationHelm](Assets/SubmarineTraining/Runtime/NavigationHelm.cs) 读取输入并绘制 IMGUI，[NavigationCourse](Assets/SubmarineTraining/Runtime/NavigationCourse.cs) 推进控制并判定到达，[SubmarineMotor](Assets/SubmarineTraining/Runtime/SubmarineMotor.cs) 执行平面运动，[SubmarineDepth](Assets/SubmarineTraining/Runtime/SubmarineDepth.cs) 管理深度，[NavigationChart](Assets/SubmarineTraining/Runtime/NavigationChart.cs) 投影海图。
- [正式 Windows 试玩版](Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe) 与验证版均于 12 月 1 日构建成功，零错误、零警告。当天在正式窗口实测过海图、视角切换和重置。12 月 2 日重跑现有验证程序，退出码为 0，**70 项全部通过**。日志在 `Builds/SubmarineTrainingVerification/gdd-review-20261202-player.log`，构建记录和验证命令见 [潜艇航行训练](docs/submarine-training.md#可重复执行的命令)。
- Git 当前可用。分支 `main`，查看时与 `origin/main` 同在 `139e0b9`，这是已验收的深度航标关基线。海图归并仍在工作区，涉及 `NavigationCourse.cs`、`NavigationHelm.cs`、`TrainingVerification.cs`、`NavigationChart.cs` 及其 `.meta`、`docs/submarine-training.md`。用户当时说晚上再试，尚无归并后亲手验收回报。交接文档本轮新增。
- `D:\Blue Theater Exercises` 仍有五个独立练习工程，练习 5 在 `Blue Theater Chart Practice`。四周计划和游戏全栈教材在 [12 月学习资料](<D:/Blue Theater Exercises/学习资料/2026年12月>)。

## 待确认与方案风险

- 当前工程可以验证和打包。下一步的交付确认点是用户试玩正式版海图后，决定是否把这批归并改动提交为本地基线。
- 暂停、统一任务计时、车钟档位、接触信息、巡逻单位、第二关和结算仍属于计划。GDD 写的 Git 故障及练习副本删除与 12 月 2 日的实查结果不符。
- 方案把车钟重构、深度扩到 40 米、抬高地形要求、情报系统、巡逻 AI 和第二关集中到一周，对单人练习节奏偏重。将 Day1 的暂停闭环独立验收，再挑一个玩家判断做小任务。
- 现成深度控制接受小数。方案的 0～8、9～30、31～40 米之间存在 8.5、30.5 米之类的区间空档。未来先定义连续区间、上下界归属和浅区通行规则，再同步调整海底、仪表刻度和训练验证。文档里的固定深度与探测数值仅用于虚构原型的平衡讨论。
- 舱外观察和海图需要一致的情报边界。未来做有限信息时，先决定玩家何时可以仅看到地形、何时可以看到观察目标。否则切舱外就可能直接得到海图原本留给玩家判断的答案。
- 推荐待确认的玩法取向是舱内驾驶优先、先做观察与避让、海图提供直观的模糊提示，声音随后增强反馈。水面舰船按观察对象、任务互动、可指挥单位的顺序扩展。用户仍可根据试玩选择。

## 下一步

1. 验收海图归并。从 000° 前进约三秒，空格停车，按 M 找航标，修正方向后在约 5 米深度进圈。按 R 确认回到水面起点并关图。用户确认后，给海图归并建立一个清晰的本地提交。
2. 下一个独立练习专做 **Esc 暂停、继续和重开**。建议在现有训练里复用驾驶台和航标，给暂停界面放「继续」和「重开本关」。暂停期间艇位、航向、深度和任务时间冻结，按钮可操作。玩家松开 Q 或转向键后继续，升降与转向应按恢复时的实际输入走，恢复之前的持续前进指令。暂停期间新下达的航行点击或短按建议丢弃。重开恢复起点、000°、水面、舱内和关闭海图。
3. 扩展现有 [TrainingVerification](Assets/SubmarineTraining/Runtime/TrainingVerification.cs)。覆盖中途暂停、暂停时释放按键、继续、重开和旧航标关回归，再出 Windows 试玩包。任务目标文案建议直接复用现有「过标深度 4～6 米」提示。
4. 暂停通过后，在纸上先演一遍简化的「静默过海峡」。建议从一条有时效的虚构观察提示开始，给玩家「等下一次更新」或「改道去观察点」的选择。用一个预先安排的事件验证提示有没有改变玩家决定，再按试玩结果决定是否加入第一艘航线固定的中立水面艇。

## 踩过的坑

- 空格已有停车功能。把它分给另一项操作会破坏原训练和玩家习惯。将来需要主动探测时，GDD 提议的 F 可作为候选键。
- 短按 A/D 每次设定相差 15° 的目标航向，长按约 0.25 秒进入连续转向。暂停和恢复时要检查按住计时与已排队的转向目标，防止重复触发一步或带着旧输入继续转。鼠标按钮也有自己的输入路径，需要与键盘一起验证。
- 当前推进在 `NavigationHelm.Update` 里使用 `Time.deltaTime`。只冻结推进仍可能接受键盘指令和 IMGUI 点击。暂停边界应同时覆盖输入和推进，保留继续与重开操作。
- 海图按水平位置计算。只升降时箭头应原地不动，北保持朝上。高航速越过航标圈由移动线段检查覆盖，未来调车钟和时间步长时要保留这项回归。
- 使用仓库固定 Unity 版本和正式的 `SubmarineTrainingBuild` 入口。独立练习有自己的程序名和打包路径，归并时只移植相关代码及 `.meta`。修改前先看 `git status`，现有未提交内容包括用户授权的海图归并。
- 区分构建、自动回归和亲手试玩。播放器运行检查能重复验证位置、深度、任务状态，窗口操作用于核对真实键盘与显示。正式工作区的海图已完成前两项和局部窗口实测，完整路线由用户试玩确认。

## 会话内其他事项

- Gemini 官方 Windows 客户端已确认登录后出现 `p=no_access`，桌面上传还未成功。用户以前能在手机 App 登录，并已提交反馈。另有 Gemini Code Assist 个人版地区提示，出现在哪个入口尚未作为聊天客户端故障的证据。
- Minecraft 现有《山腰小屋与末影龙》存档已保存山腰温泉、暗门和书房，疏伐 7 棵树，保留周围林带。两处机关已验证，角色存为生存模式站在温泉边，改建前备份在 `D:\Minecraft\Backups`。
