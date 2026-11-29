# 潜艇航行训练

练习 3 已迁入 Blue Theater。它是正式工程中可独立运行的训练场景，供后续原型验证操作与反馈。场景使用原创占位艇、驾驶台和水面参照物。迁移基线是 `main` 上的 `23446ce`，Unity 版本为 `6000.3.29f1`。

## 打开和试玩

1. 在 Unity Hub 打开 `D:\Blue Theater`。在编辑器底部的 **Project** 面板进入 **Assets → Scenes**，双击 **SubmarineTraining**，点击顶部 **▶**。
2. 点一下 **Game** 画面。按两次 **D** 或 **→**，或点两次「右转」，等艇头从 **000°** 转到 **030°**。
3. 按 **W** 或 **↑** 前进。途中可按 **S** 或 **↓** 倒车，再按**空格**停车。前进和倒车点按后持续，左转用 **A** 或 **←**，默认每次转 **15°**。
4. 再按 **W** 继续，看到「已到达 · 已停车」就完成了。按 **Tab** 可看见同一艘艇停在绿色目标圈边。按 **R** 回到起点。
5. 要单独构建试玩包，在 Unity 菜单点 **Blue Theater → Build Submarine Training for Windows**。程序位于 `Builds/SubmarineTraining/BlueTheaterSubmarineTraining.exe`。

## 渐进转向

短按 **A / ←**、**D / →** 或点击「左转」「右转」，每次增加或减少 **15°** 的指令航向。默认转向速度为 **30°/秒**，一次转向约需半秒，连续点按可以累加。仪表上的「艇头 008° → 015°」表示实际艇头在 008°，正在转向 015°。

按住对应方向键或鼠标转向按钮约 **0.25 秒**后，潜艇进入持续转向。按住多久就转多久，松开后保持当时的航向。停船时可以原地转向，航行中转向会沿弧线前进。键盘持续转向可以跨视角切换。重置或抵达时会清除尚未执行完的转向。

可在 Unity 的层级面板选择 **Cabin Helm**，在 **Navigation Course** 组件中调节 **Turn Rate**，单位为度/秒。

新版 Windows x64 构建为 0 错误、0 警告。35 项运行检查通过，包括短按一步、长按超过一步、松开保持航向、航行中长按切换视角和重置。长按和释放由运行检查逐帧模拟，试玩窗口另实测了鼠标点按和键盘点按。最新构建和测试日志以 `held-turn-` 开头。

## 迁移范围

| 路径 | 处理方式 | 验证 |
|---|---|---|
| `Assets/Scenes/Main.unity`、`Assets/Scripts/` | 原海面原型有自己的场景与运行逻辑，保留原入口和原文件 | 迁移前的原型在 Windows 播放器启动，找到相机、岛屿、边界和己方占位舰船 |
| `Assets/Scenes/SubmarineTraining.unity` 与其 `.meta` | 复制练习 3 场景，指向正式工程里的训练模块和材质 | 两份 Windows 构建成功，实际通关通过 |
| `Assets/SubmarineTraining/Runtime/` | `NavigationHelm` 接收鼠标和键盘操作，`NavigationCourse` 执行航行指令与判定到达，`SubmarineMotor` 保存起点并执行位移与旋转 | 验证速度、方向、跨视角连续性、抵达后的停车和重置 |
| `Assets/SubmarineTraining/Materials/` | 复制场景引用的 18 份材质，保留 GUID 供序列化引用 | 资源检查无错误，实际画面显示驾驶台、艇、浮标和目标圈 |
| `Assets/SubmarineTraining/Editor/` | 独立 Windows 构建入口，显式选择训练场景 | 全局构建场景列表及其余项目设置的文件校验一致 |

训练关使用单一艇对象。两台摄像机共享它的位置和任务状态，切换视角不重置当前指令。训练海面采用 XZ 平面，艇头沿 +Z 时显示 000°，右转角度增加。现在使用简单的每帧移动和占位海面。统一仿真时钟和 2D 战术地图按开发路线另行建设。

## 验证记录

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
