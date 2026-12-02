# 潜艇航行训练

正式工程的 `SubmarineTraining` 场景整合了航行、升降、驾驶台海图、暂停菜单，以及练习 8 的移动目标观测。场景使用原创占位艇、驾驶台和固定深度刻度。Unity 版本为 `6000.3.29f1`。

## 打开和试玩

1. 双击 `Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe`。也可以在 Unity Hub 打开 `D:\Blue Theater`，在 **Project → Assets → Scenes** 双击 **SubmarineTraining**，再点编辑器顶部 **▶**。
2. 点一下游戏画面。短按两次 **D** 或 **→**，或点两次「右转」，等艇头从 **000°** 转到 **030°**。
3. 按住 **Q**，等右上角的深度表显示约 **5 米**再松手。**E** 上浮，舱内也可以按住对应的鼠标按钮。升降速度默认 **1 米/秒**，范围为水面 **0 米**到练习下限 **10 米**。松手时保持当前深度。
4. 按 **W** 或 **↑** 驶入航标圈。当位置和深度同时达标，仪表显示「训练完成 · 已停车」。**Tab** 切换舱内外，**R** 回到水面起点。平时也可以用 **S** 或 **↓** 倒车，**空格**停车。
5. 在 Unity 菜单选 **Blue Theater → Build Submarine Training for Windows**，可重新构建试玩包。

## 用海图修正航向

1. 在水面起点保持 **000°**，按 **W** 前进约三秒，再按**空格**停车。
2. 在舱内按 **M** 开图。北在上方，青绿色箭头表示本艇，金色圆圈表示航标。此时航标应在本艇右上方。
3. 短按 **D** 转向，直到箭头指向航标。若第一段航行约三秒，可先试 **045°**。
4. 按住 **Q** 下潜到约 **5 米**后松手，按 **W** 驶入航标圈。通过后按 **R**，确认潜艇回到水面起点，海图关闭。

再次按 **M** 可关图。按 **Tab** 看舱外时海图隐藏，回舱内后恢复原来的开关状态。海图以起点和航标的中点为中心，按本艇、航标和观测圈的范围调整显示比例。原地升降只改变深度，本艇在海图上的坐标保持原位。

## 观测移动目标

1. 按 **R** 回到起点，在舱内按 **M** 开图。虚构目标已沿固定路线移动，初始海图显示「还没有观测报告」。
2. 按 **F** 或点击「请求观测」。蓝色虚线圈显示本次报告的大致位置，报告编号和经过的秒数在海图下方。两次观测至少间隔 **3 秒**。
3. 试着先等 **6～8 秒**。第 **5 秒**起，报告标记为过期，圈中心留在当时报告的位置，颜色变淡，范围逐渐扩大。再按 **F** 会以目标当时的位置生成新报告。位置变化较小时，新旧报告也可能落在同一个区域。
4. 再开一轮，边开船边请求观测，看看新报告会不会让你转向。中间的航向仪指向金色训练航标。驶入蓝圈只代表抵达报告区域。用 **4～6 米**深度通过金色航标仍会结束本轮训练，按 **R** 可以重开。

按 **M** 关图后，目标航行和报告计时继续。**Esc** 会冻结目标、报告和请求间隔。**R** 会清除报告并复位目标路线。当前使用简化玩法，按钮准备就绪时可以在海域内请求报告，位置按网格近似。`ObservationExercise` 根据训练时间计算目标位置和报告，`NavigationHelm` 处理请求与重置，`NavigationChart` 绘制报告圈。

## 暂停、继续和重开

1. 点一下 **W** 前进，再按住 **Q** 下潜。深度开始变化后，保持按住 **Q**，按 **Esc**。
2. 看到「训练已暂停」后松开 **Q**，等五秒。比较艇头航向、距圈距离、深度和左上角的训练用时，读数应保持在暂停时的值。
3. 点「继续」或再按一次 **Esc**。已下达的前进指令恢复生效，松开的 **Q** 让潜艇维持当前深度。用鼠标驾驶时，继续后可重新按住控制按钮。
4. 按 **Esc** 后点「重开本关」，也可以直接按 **R**。回到舱内水面起点，停船，艇头 **000°**，海图关闭，计时从零开始。

训练用时随场景推进累加，暂停时冻结，过标后停在本次结果。暂停期间可以操作菜单，新按下的航行指令会被忽略。

## 按深度通过航标

训练要求潜艇的平面位置在半径 **3 米**的航标圈内，当前深度在 **4～6 米**之间，两个边界也算达标。圈外可先调整深度。深度不足或过深时，进圈后仍可操艇，深度表会提示继续下潜或上浮。可以在圈内按空格停车，调到合格深度同样能完成。通关后艇保持通过时的位置、航向和深度，按 **R** 可重试。

- **Submarine** 上的 **Submarine Depth → Vertical Speed** 调整升降速度。
- **Cabin Helm** 上的 **Navigation Course → Target Depth** 和 **Depth Tolerance** 调整目标深度和容许偏差。当前是 **5 米 ± 1 米**。
- `SubmarineDepth` 以水面为零点计算实际深度。`NavigationCourse` 处理进圈、深度判定和通关停车。`NavigationHelm` 把鼠标、键盘和两台摄像机接到同一训练状态。

## 渐进转向

短按 **A / ←**、**D / →** 或点击「左转」「右转」，每次增加或减少 **15°** 的指令航向。默认转向速度为 **30°/秒**，一次转向约需半秒，连续点按可以累加。仪表上的「艇头 008° → 015°」表示实际艇头在 008°，正在转向 015°。

按住对应方向键或鼠标转向按钮约 **0.25 秒**后，潜艇进入持续转向。按住多久就转多久，松开后保持当时的航向。停船时可以原地转向，航行中转向会沿弧线前进。键盘持续转向可以跨视角切换。重置或抵达时会清除尚未执行完的转向。

可在 Unity 的层级面板选择 **Cabin Helm**，在 **Navigation Course** 组件中调节 **Turn Rate**，单位为度/秒。

新版 Windows x64 构建为 0 错误、0 警告。35 项运行检查通过，包括短按一步、长按超过一步、松开保持航向、航行中长按切换视角和重置。长按和释放由运行检查逐帧模拟，试玩窗口另实测了鼠标点按和键盘点按。最新构建和测试日志以 `held-turn-` 开头。

## 练习 3 迁移记录

以下为练习 3 初次迁入正式工程时的记录，迁移基线为 `main` 上的 `23446ce`。

| 路径 | 处理方式 | 验证 |
|---|---|---|
| `Assets/Scenes/Main.unity`、`Assets/Scripts/` | 原海面原型有自己的场景与运行逻辑，保留原入口和原文件 | 迁移前的原型在 Windows 播放器启动，找到相机、岛屿、边界和己方占位舰船 |
| `Assets/Scenes/SubmarineTraining.unity` 与其 `.meta` | 复制练习 3 场景，指向正式工程里的训练模块和材质 | 两份 Windows 构建成功，实际通关通过 |
| `Assets/SubmarineTraining/Runtime/` | `NavigationHelm` 接收鼠标和键盘操作，`NavigationCourse` 执行航行指令与判定到达，`SubmarineMotor` 保存起点并执行位移与旋转 | 验证速度、方向、跨视角连续性、抵达后的停车和重置 |
| `Assets/SubmarineTraining/Materials/` | 复制场景引用的 18 份材质，保留 GUID 供序列化引用 | 资源检查无错误，实际画面显示驾驶台、艇、浮标和目标圈 |
| `Assets/SubmarineTraining/Editor/` | 独立 Windows 构建入口，显式选择训练场景 | 全局构建场景列表及其余项目设置的文件校验一致 |

训练关使用单一艇对象。两台摄像机共享它的位置和任务状态，切换视角不重置当前指令。水平移动采用 XZ 平面，艇头沿 +Z 时显示 000°，右转角度增加。深度沿 Y 轴计算，水面参考高度为 Y=0。训练使用每帧位移和占位水域。

## 验证记录

2026-12-02 归并练习 8 后，资源检查覆盖 **76 个文件**。正式 Windows x64 试玩版和验证版均为 **0 错误、0 警告**。正式场景的 **96 项**运行检查全部通过，其中 80 项覆盖既有训练，16 项覆盖固定路线、主动观测、旧报告、暂停和重置。正式试玩窗口另验证了键盘与鼠标请求、报告过期和菜单重开。构建和运行日志以 `tracking-merge-` 开头。

2026-12-02 归并练习 6 后，资源检查覆盖 **74 个文件**，正式 Windows x64 试玩版和验证版均为 **0 错误、0 警告**。正式场景通过 **80 项**运行检查，包含暂停冻结运动和计时、暂停期间松开升降与转向键、保留前进指令、重开后在 5 米深度通过航标，以及海图和旧航标关回归。独立练习的窗口试玩验证了 **Esc** 和「继续」「重开本关」按钮。正式版日志以 `pause-merge-` 开头。

2026-12-01 归并练习 5 后，资源检查覆盖 **74 个文件**，Windows x64 试玩版和验证版均为 **0 错误、0 警告**。正式场景通过 **70 项**运行检查，包含朝 000° 开偏、修正到 045° 后以 5 米深度进圈，以及重来关图。另在正式试玩窗口用 **M** 打开海图，用 **Tab** 验证舱外隐藏及回舱恢复，再按 **R** 回到水面起点。构建和运行日志以 `chart-merge-` 开头。

2026-11-30 归并练习 4 后，资源检查覆盖 **72 个文件**，Windows x64 试玩版和验证版构建各为 **0 错误、0 警告**。正式场景的验证播放器通过 **58 项**运行检查，覆盖正常航行到 **5 米**过标、水面进圈后下潜到 **4 米**过标、以 **8 米**进圈后上浮到 **6 米**过标，以及升降限位、松手保持和重置。另在窗口版实际操作右转、前进、停车、短按下潜按钮、舱内外切换及重置，核对了水面进圈的「太浅，继续下潜」提示。构建及验证日志以 `depth-marker-` 开头。

练习 3 迁移时的验证结果如下。

| 检查 | 结果 |
|---|---|
| Unity 资源检查 | 检查 70 个文件，0 错误、0 警告 |
| 正式工程 Windows x64 构建 | 试玩版和验证版均为 0 错误、0 警告 |
| 训练关运行检查 | 21 项通过，覆盖转向、前进、倒车、停车、到达、视角切换和重置 |
| 仅 Git 基线加本次迁移的副本 | 构建成功，21 项检查全部通过，可独立于本机已有改动运行 |
| 试玩版操作 | 从舱内对准目标，经过倒车和中途停车后驶入目标圈，切到舱外确认后按 R 重置 |
| 原海面原型 | 在迁移前文件的副本中构建和启动成功，保留实拍截图 |
| 文件保护 | 迁移前记录的 57 个既有资源、依赖、配置与文档文件在迁移后逐一核对，哈希相同 |

本机日志和原海面原型截图放在 `Builds/SubmarineTrainingVerification/`，随本地构建产物一起由 Git 忽略。直接在 Unity 编辑器的 Play 模式试玩可作为使用者验收步骤，本轮运行验证使用 Windows 播放器。

### 可重复执行的命令

在工程根目录打开 PowerShell，使用已安装的 Unity 6000.3.29f1。

```powershell
python .agents/skills/unity-csharp-scripting/scripts/check_unity_project.py .
$project = (Get-Location).Path
$unity = 'D:\DevTools\Unity\6000.3.29f1\Editor\Unity.exe'
$reports = Join-Path $project 'Builds\SubmarineTrainingVerification'
New-Item -ItemType Directory -Force -Path $reports | Out-Null
$arguments = '-batchmode -nographics -quit -projectPath "' + $project +
    '" -buildTarget win64 -executeMethod BlueTheater.SubmarineTraining.SubmarineTrainingBuild.BuildVerification -logFile "' +
    $reports + '\verification-build.log"'
$build = Start-Process -FilePath $unity -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
if ($build.ExitCode -ne 0) { throw "Unity build failed ($($build.ExitCode))." }
$arguments = '-batchmode -nographics -submarine-training-smoke-test -logFile "' +
    $reports + '\verification-player.log"'
$player = Start-Process -FilePath (Join-Path $reports 'Player\BlueTheaterSubmarineTraining.exe') `
    -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
if ($player.ExitCode -ne 0) { throw "Training verification failed ($($player.ExitCode))." }
```

要构建试玩版，使用相同的 Unity 启动参数，把 `BuildVerification` 改成 `BuildWindows`。
