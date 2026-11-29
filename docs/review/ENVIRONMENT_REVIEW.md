# 开发环境检查与运行记录

审查日期：2026-11-26。审查前后校验了原工程 50 个 Unity 输入文件的路径与 SHA-256，全部一致。工作区只新增六份 Markdown 报告。原工程为 `D:\Blue Theater`。原 Unity 会话已打开 Main，批处理在系统临时目录的独立副本进行。只复制 `Assets`、`Packages`、`ProjectSettings`，包含本地未提交的舰船改动。临时 Editor 和运行探针仅写入副本，原工程未运行场景生成菜单。验证日志、截图与探针留在临时目录 `%LOCALAPPDATA%\Temp\BlueTheater-review-20261126-195158`。

## 状态

| 状态 / 优先级 | 项目与证据 | 影响与建议 |
|---|---|---|
| 已验证 | [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt) 与实际 Unity 均为 `6000.3.29f1 (96d2fe17529c)`。安装目录 `D:\DevTools\Unity\6000.3.29f1` 含 Windows Standalone 模块。原 Editor 已打开 Main，批处理获得授权后成功编译和构建。 | 足以继续当前 Windows 原型。旧文档的待激活结论已过时。授权长期状态未测。 |
| 已验证 | Unity 自带编译器生成运行、编辑器两程序集。Bee 响应文件显示 `-langversion:9.0` 和 .NET Standard 2.1 引用。Windows 构建为 Mono。`dotnet --info` 有 Runtime 7.0.20 和 9.0.5，无独立 SDK。 | 当前 Unity 编译完整通过；独立 SDK 仅在建立独立工具或 IDE 工作流需要时评估。未验证 IDE 调试或补全。 |
| 已验证 | [manifest.json](../../Packages/manifest.json)、[packages-lock.json](../../Packages/packages-lock.json) 一致。8 个顶层依赖是 audio、imgui、jsonserialize、physics、physics2d、ui、uielements、unitywebrequest；加 hierarchycore 共 9 个锁定条目，均 `builtin 1.0.0`。无 scoped registry、插件 DLL、UPM 的 Git/本地包。 | 没有发现此版本上的包兼容问题。音频模块供 AudioListener 使用；其余内置模块具有工具或未来用途，原型阶段没有移除它们的必要。 |
| 已验证 | [GraphicsSettings.asset](../../ProjectSettings/GraphicsSettings.asset#L40) 及 Quality 各档管线引用均空，Player 中当前 SRP 同样为空。无 URP/HDRP 和水面插件。 | 维持现有 Built-in 渲染即可。现有 Editor 和首次 Player 日志为 D3D12，诊断渲染使用 D3D11。 |
| 已配置，待接入 | [ProjectSettings.asset](../../ProjectSettings/ProjectSettings.asset#L682) 为 `activeInputHandler: 0`；存在 `InputManager.asset`，无 Input System UPM 包、输入资产、UI EventSystem 或输入消费者。 | 当前无交互需求触发输入错误。点选实现前确定输入入口，初次鼠标试验可沿用现有设置。 |
| 已配置，待接入 | `Physics2DSettings.asset` 默认二维重力、碰撞矩阵与物理步设置；`DynamicsManager.asset` 是三维物理项目设置。运行探针验证场景没有 Collider2D 或 Rigidbody2D。 | 岛和边界不能阻挡任何物理对象；地面 `NavMeshAreas.asset` 是默认设置，Main 无导航烘焙数据。 |
| 存在问题 · P1 | [EditorBuildSettings.asset](../../ProjectSettings/EditorBuildSettings.asset#L7) 的全局列表为空，资源中没有独立 Build Profile；默认 Win64 命令返回 1。 | 后续许可下注册 Main，验证普通构建路径，不必运行会覆盖场景的生成菜单。 |
| 验证环境问题 · P2 | 两次通过 Windows 短路径首次导入临时副本后，场景无法解析已编译的 GameManager。全长路径首次导入的副本能绑定；既有短路径副本切换全长路径并触发运行程序集重编译后恢复。 | 自动化使用一致的绝对长路径，冷启动同时检查场景能否获取组件。问题与本次导入路径组合有关；本机原工程的缓存和其他电脑未做同样对照。 |
| 已配置 | `EditorSettings.asset:8` 使用文本序列化；`VersionControlSettings.asset:6` 为 Visible Meta Files。自带检查器扫描 18 个文件，0 错误、0 警告。 | Assets 里的目录划分足够当前规模，移动资源需连 .meta 一起。临时生成以外的原始资产无缺失元数据。 |
| 已配置 / 待补充 | [.gitignore](../../.gitignore) 排除 Library、Temp、Obj、Builds、Logs、UserSettings、生成的 IDE 工程、常见密钥文件。共享 `.vscode/settings.json` 仅设字体大小。Git 为 `core.autocrlf=true`，`git diff --check` 通过并有 LF 转 CRLF 提示。 | 缓存与可执行构建应继续留在 Git 外。目录命名已清楚，`requestment` 拼写在既有项目中继续沿用即可。换行策略可等协作需要再统一。 |
| 待补充 | 无项目自动化测试、测试程序集或 Test Framework 依赖。已有菜单成功日志；运行脚本暂无日志，Unity Cloud Diagnostics 关闭。 | 随点选、移动和重开加入可重复验收；先用现有 Editor、Player 日志即可。 |
| 暂不需要 | 无 URP、Addressables、联网框架、AI Navigation、Cinemachine、分析/云服务或跨平台 CI。 | 等到出现明确的使用需求或性能证据再评估。`Assets/Resources` 目前为空，新增资产优先考虑直接引用。 |

本机补核版本：Git `2.56.1.windows.1`，OpenSSH for Windows `9.5p2`，Unity CLI `1.0.1`，Unity Hub 的 MSIX 显示 `3.21.0.65535`，VS Code `1.147.0`，Python `3.13.17`，Node `26.13.1`，npm `11.20.0`。CLI 已安装，但 `unity status` 未列出可连接的 Editor。未安装 Editor 桥接包。

## 运行验证

命令中 `$unity` 为固定版本 Unity.exe，`$copy` 是日志对应的隔离副本，`$audit` 是上述临时目录。Editor 命令通过 PowerShell 启动并等待进程，记录退出码。构建和核验的临时脚本均可在该目录对应的副本中查看。使用长路径可复现健康结果，短路径用于复现异常。 [Unity 6.3 命令行构建](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-command-line)

| 项目 / 命令 | 结果与证据 |
|---|---|
| `python .agents/skills/unity-csharp-scripting/scripts/check_unity_project.py .` | 退出 0，18 个文件，0 错误、0 警告。静态校验对照 GUID，不验证 Unity 能否把 MonoScript 关联到类型。 |
| `& $unity -batchmode -nographics -quit -projectPath $copy -buildTarget Win64 -logFile "$audit/import.log"` | 首次导入退出 0，生成 Assembly-CSharp 和 Assembly-CSharp-Editor，日志未见项目 C# 编译错误。首次副本使用了 Windows 8.3 短路径。第二份用长路径的冷导入也退出 0，见 `independent-import.log`。 |
| `& $unity -batchmode -nographics -quit -projectPath $copy -buildTarget Win64 -buildWindows64Player "$audit/default-build/BlueTheater.exe" -logFile "$audit/default-build.log"` | 退出 1，报告空场景路径不合法；长路径副本也退出 1，见 `long-default-build.log`。与原工程空构建列表一致。 |
| `& $unity -batchmode -nographics -quit -projectPath $copy -buildTarget Win64 -executeMethod ReviewProbe.Build -logFile "$audit/explicit-build.log"` | 仅向 `BuildPipeline.BuildPlayer` 显式传入 Main；首次返回 `Succeeded`、0 错误、1 警告、89,538,065 字节。唯一构建警告是 Main 的 GameManager 引用未解析。 |
| `BlueTheater.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$audit/player.log"` | 首次包进入 Unity 和 D3D12 初始化，但日志明确报告 GameManager 脚本丢失。探测不到可供关闭的窗口，结束了本次启动的隔离 Player。 |
| `& $unity -batchmode -force-d3d11 -projectPath $copy -buildTarget Win64 -executeMethod ReviewProbe.Play -logFile "$audit/play.log"` | 首个副本的 Editor Play 尝试未完成，日志有 SearchDatabase 越界异常和缺失脚本提示。结束隔离进程；不以该次作为功能验收。 |
| `-executeMethod ReviewProbe.Diagnose` 及 `ReviewReimport.Run` | `diagnose.log` 显示 GameManager/Ship 的 MonoScript 资源可读取，GameManager 的 GUID/fileID 与 Main 匹配，运行程序集也含类型，但 `GetClass()` 返回空。`short-import.log`、`short-reimport.log` 独立复现短路径冷导入后失联，单独强制重导入仍失败。`independent-reimport.log` 的长路径冷导入副本一开始就正常。`short-recompile.log` 显示长路径重编译运行程序集后恢复，强制重导入前已可绑定。 |
| `-executeMethod ReviewProbe.DiagnosticBuild`，再运行 `BlueTheater.exe -reviewProbe -force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$audit/diagnostic-player.log"` | 第一次探针使用未随 Player 启用的 `EncodeToPNG`，故临时探针编译失败；改用 PPM 输出，无依赖变化。重新编译、重导入和显式构建后 0 错误、0 警告；诊断 Player 退出 0。探针确认 Main 的原序列化 GameManager 存在，未临时补加。实际生成 3 岛、4 边、1 舰；舰船初值、裁边函数、相机以及两种比例的像素检测通过。 |
| `-executeMethod ReviewReimport.Build` | 用全长路径导入的独立副本，显式提供 Main。`long-path-build.log` 为 `Succeeded`、0 错误、0 警告。运行 `BlueTheater.exe -batchmode -nographics -logFile "$audit/long-path-player.log"`，10 秒后仍运行，日志完成引擎和场景初始化，未见缺失脚本或异常，随后结束隔离 Player。 |

旧资产导入日志中有 DX12 信息队列查询失败、Licensing 握手重试、Curl 3。批处理也有握手和令牌更新提示，后续授权资格解析及构建成功。它们未形成可确认的当前阻塞。没有测量帧率、持续帧时间、重开内存或不同设备驱动，不把 DX11 的像素验证推广为全平台表现。

## GitHub SSH 与密钥

- `git remote -v` 指向 `git@github.com:DYPhang/Blue_theater.git`，本地 `main` 跟踪 `origin/main`。本地 `23446ce`，远程 `HEAD`、`refs/heads/main` 都为 `bd80701`，本地领先两提交。
- `ssh -o BatchMode=yes -o StrictHostKeyChecking=yes -o ConnectTimeout=8 -T git@github.com` 返回 `Hi DYPhang!` 和成功认证提示，退出 1 符合 GitHub 无 shell 的行为。本机现有公钥指纹与历史记录匹配，GitHub 主机 Ed25519 指纹与官方记录一致。 [GitHub SSH 连接测试](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/testing-your-ssh-connection) · [GitHub 主机指纹](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/githubs-ssh-key-fingerprints)
- `git ls-remote --exit-code origin HEAD refs/heads/main` 在显式 Windows OpenSSH 严格检查和原 Git 默认环境中均返回 0。现有 SSH 身份可用，无需重建、上传或替换密钥。没有变更 Git/SSH 配置，没有提交或推送。远程写权限未验证。
- 仅扫描工作区项目文本和 Git 可达 7 个提交中的常见私钥头、GitHub token 和部分常见密钥格式，仅输出匹配文件名，没有命中。常见敏感文件名的历史检查也无命中。用户目录的 Claude 设置、SSH 私钥内容、非标准格式和不可达 Git 对象在审查范围之外；扫描结论限于已用规则。若未来新增凭证，仍存放在仓库外。

## 审查覆盖与限制

检查原工程 50 个 Unity 输入文件的盘点、4 个项目 C# 脚本及元数据、场景序列化、包清单、ProjectSettings 主要配置、README/CLAUDE/AGENTS、环境与两份阶段需求、初始工作区和七个可达提交。对小型项目设置按作用查阅，未逐字段审计所有默认值。Library、Temp、UserSettings、缓存和构建产物跳过内容遍历，只看了相关生成编译信息、日志/构建结构和项目的依赖。技能包按任务阅读，未逐个审计其他技能内容，两个技能目录各 51 个文件，相对路径和哈希一致。未打开独立于仓库的 Claude 对话或凭证配置，也未运行原 Editor 的 Play。未来的输入选中、移动、碰撞、寻路、战斗和持续性能都未验证。
