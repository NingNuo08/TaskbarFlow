# 参与贡献 TaskbarFlow

感谢你愿意改进 TaskbarFlow。本文说明如何构建、代码与界面约定、提交前自检与开发基准、PR 要求。开始前请先阅读 [README.md](README.md)，了解项目的功能边界、[性能与流畅度](README.md#性能与流畅度) 数据与 [已知限制](README.md#已知限制与验证边界)。

向本项目提交贡献，即表示你同意以 **GNU GPL v3.0** 授权你的贡献（与项目现有许可一致；本项目当前没有 CLA，也不需要转让版权）。

## 1. 环境与构建

目标平台是 Windows 11 x64，语言级别固定为 **C# 5**，编译目标为 **.NET Framework 4.8**。当前基线版本为 **1.0.2**（2026-12-26）。

- **主程序（日常开发只需这一步）**
  1. 取源码：仓库 `src/`，或发布包内的 `Source/TaskbarFlow-source.zip`（两者内容一致）。
  2. 在源码目录执行 `Build.cmd`。
  3. 脚本调用系统自带的 `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`：

     ```bat
     "%CSC%" -out:TaskbarFlow.exe @build.rsp
     ```

     输出当前目录下的 `TaskbarFlow.exe`。不联网、无需 Visual Studio、无需包还原、不改注册表。
  4. **`-out:TaskbarFlow.exe` 必须位于 `@build.rsp` 之前**：`build.rsp` 已列出源文件，`csc` 要求输出选项在源文件之前（1.0.2 修复了 1.0.1 中 `csc @build.rsp -out:...` 的顺序问题）。手工命令为：

     ```bat
     csc -out:TaskbarFlow.exe @build.rsp
     ```

- **新增 `.cs` 文件**必须同时加入 `build.rsp` 的源文件列表。1.0.2 的列表包含 `Version.cs`、`Assets.cs`、`Core.cs`、`Shell.cs`、`Classic.cs`、`Renderer.cs`、`Program.cs`、`Controls.cs`、`Panel.cs`、`Dialogs.cs`、`Checks.cs`，以及仅面向开发者的 `Bench.cs`。
- **不要改动 `Assets/render/` 下的 8 个文件**（`TranslucentTB.exe`、`ExplorerHooks.dll`、`ExplorerTAP.dll`、`ProgramLog.dll`、`Xaml.dll`、`resources.pri`、`Assets/SplashScreen.jpeg`、`Assets/SplashScreen.scale-400.jpeg`）。它们是上游 TranslucentTB 2026.4 portable-x64 的原样资源，`build.rsp` 的 `tf.render.0`–`tf.render.7` 与 `Assets.cs` 的 `Names` / `Digests` 必须和它们一一对应。要改变外观行为应通过配置模型或上游源码流程，而不是替换这些文件。
- **原生后端**只有在你需要修改渲染器本身时才涉及：完整上游源码在 `third_party/TranslucentTB-2026.4-source.zip`（发布包为 `Source/TranslucentTB-2026.4-source.zip`），请按其中的 `CONTRIBUTING.md` 准备对应版本的 Visual Studio、Windows SDK 与 vcpkg/NuGet。主程序构建不依赖它。
- 版本号位置、打包与发布流程见 [docs/构建与发布.md](docs/构建与发布.md)。

## 2. 代码风格

- 现有代码仍是**紧凑风格**：为了在单文件、离线 `csc` 构建的约束下保持紧凑，常见单行多语句、内联匿名委托、较短的成员名与紧凑的排版。1.0.2 的界面代码在保持紧凑的同时已拆分为明确的控件与主题类。
- **新增或改写的代码建议可读优先**：命名能表达意图，函数职责单一，注释解释“为什么这样做”和平台约束，而不是复述代码。
- 与周边紧凑代码衔接时保持局部一致即可；**不要提交与功能无关的大规模格式化、重排或重命名**，那会淹没真正的改动。
- **目标框架与语言限制**（构建会强制检查）：
  - `-langversion:5`：不要使用字符串内插（`$"..."`）、`?.`、`nameof`、表达式体成员（`=>` 方法/属性）、`out var`、元组、模式匹配、`using var` 等 C# 6 及以上语法。
  - 只使用 .NET Framework 4.8 的 API。不要依赖仅在 .NET Core / .NET 5+ 存在的重载或程序集；也不要依赖 Mono 才有的便利重载（原版曾因 `String.Split(Char, StringSplitOptions)` 在 .NET Framework 4.x 上启动失败，本版改为显式调用 `String.Split(Char[], StringSplitOptions)`）。
  - `build.rsp` 中显式引用了 `System.Web.Extensions.dll` 等框架程序集；新增依赖前先确认它随 Windows 的 .NET Framework 4.8 提供，且不需要管理员安装。
- **主题与界面（1.0.2 起）**：
  - 不要在控件或对话框里硬编码颜色；统一从 `Theme.*` 调色板取色（如 `Theme.WindowBg`、`Theme.CardBg`、`Theme.Text`、`Theme.Accent`、`Theme.InputBg`），并确保浅色与深色下都清晰可读。
  - 新页面 / 控件沿用 `Controls.cs` 的轻量控件（`StackPanel`、`WrapPanel`、`PillButton`、`SwitchBox`、`IosComboBox`、`NavButton`）；新建或弹出的 `Form` 在 `OnHandleCreated` 中调用 `Ui.DarkTitle(this)` 以支持深色标题栏，并开启双缓冲。
  - 新增可交互控件请设置唯一且有意义的 `Name`（`--ui-self-test`、`--bench` 通过 `Name` 查找并操作控件），并为自绘控件实现可访问性名称 / 角色。
  - 页面应接入 `MainPanel` 的页面缓存（首次访问构建、之后显示 / 隐藏），不要回到每次切页销毁重建整页的做法；状态文本使用 `Ui.StatusText` 或加入 `RefreshStatus` 的标签集合，只做差量更新，避免每次刷新触发整页布局。
  - 拖动类控件（如不透明度滑杆）的写入 / 通知应合并节流，并在拖动结束时提交最终值；不要在拖动过程中高频重写配置。
- **配置与持久化**：通过 `Files.Write` / `Files.WriteChanged` 原子写入，只写 `%LOCALAPPDATA%\TaskbarFlow` 或用户明确选择的位置。1.0.2 的 `Preferences` 新增 `theme` 字段（`system` / `light` / `dark`，默认 `system`）：读取旧备份（缺少该字段）时必须按默认值兼容；无效值应被验证拒绝；新增偏好时请同时更新导出、导入、校验与 `Checks.cs` 断言。
- **Win32 / COM 互操作**：结构体布局、字段顺序与 64 位 ABI 大小必须正确（`Checks.cs` 对 `MONITORINFO`、`APPBARDATA`、`RECT` 有尺寸断言）；新增 P/Invoke 沿用现有的字符集、`EntryPoint` 与 `ExactSpelling` 写法，不要顺手改动已有签名。涉及结束资源管理器等破坏性操作时，必须只在用户明确确认后执行，并在确认框如实说明影响（例如已打开的文件资源管理器窗口会关闭）。

## 3. 提交前自检

在解压好的程序目录（或构建输出目录）打开 CMD 或 PowerShell，依次运行（输出路径可换）：

```powershell
.\TaskbarFlow.exe --self-test    "$env:TEMP\TaskbarFlow-core.txt"
.\TaskbarFlow.exe --ui-self-test "$env:TEMP\TaskbarFlow-ui.txt"
.\TaskbarFlow.exe --diagnose     "$env:TEMP\TaskbarFlow-system.txt"

# 可选：仅开发者的性能基准（不是只读命令，见下）
.\TaskbarFlow.exe --bench        "$env:TEMP\TaskbarFlow-bench.txt"
```

| 命令 | 作用 | 副作用 | 1.0.2 基线结果 |
| --- | --- | --- | --- |
| `--self-test <报告.txt>` | 在同一 EXE 内运行核心断言：配置校验与迁移、主题偏好默认值与往返、颜色解析、显隐决策、任务栏发现与属主信任、运行库版本判断、资源释放与损坏缓存修复、旧 `ExplorerTAP.dll` / `ExplorerHooks.dll` 摘要比对、启动命令转义等 | 只写报告文件；系统调用由测试替身代替 | **48 项 PASS**（见 `docs/测试记录-核心.txt`） |
| `--ui-self-test <报告.txt>` | 在核心断言之外短暂打开控制中心并自动操作：页面缓存复用、下拉框、滑条、开关、强制预览、规则对话框、主题切换（深色 / 浅色 / 侧栏快捷按钮）、修复透明按钮与边界、高级 JSON 校验、临时会话、关闭 / 再激活、无托盘启动等 | 同上；不修改注册表、不写自启、不启动任何真实渲染进程，也不改动真实任务栏 | **72 项 PASS**（含 48 项核心断言，不重复相加；见 `docs/测试记录.txt`） |
| `--diagnose <报告.txt>` | 只读系统诊断：Windows build、CLR、任务栏发现情况、自动隐藏状态、当前路径是否登记为登录启动项、独立版/已有渲染器是否占用内核、资源管理器是否仍驻留旧外观组件（含路径）、运行库检查等 | 只写指定报告；不应用外观、不注册启动项 | 成功退出码 0；参数不是恰好一个输出路径返回 2；失败返回 1 |
| `--bench [报告.txt]` | **仅开发者**的微基准：测量 `WindowsBridge.Tick`、`Bar.Scan`、五页首次构建、缓存切换、概览↔智能显隐交替、`RefreshStatus` 等 | **不是只读命令**：用真实 `WindowsBridge` 驱动本机任务栏逻辑，测量期间可能临时接管任务栏自动隐藏并发送显隐消息，结束时恢复；不启动渲染器。界面部分使用 `FakeBridge` | 不设 PASS/FAIL；输出毫秒均值。1.0.2 见 `docs/性能基准-1.0.2.txt` |

说明：

- 自检通过时退出码为 0，失败为 1；每项打印 `PASS`，报告末尾为 `OK. No shell changes, no login entry and no renderer process launched during tests.`。`--self-test` 与 `--ui-self-test` 的完整基线记录见 `docs/测试记录-核心.txt` 与 `docs/测试记录.txt`（发布包中为 `指南/测试记录.txt`）。
- 自检使用**模拟的系统边界**（界面部分为 `FakeBridge`），不触碰真实注册表、任务栏或渲染器。通过自检只能说明逻辑与界面自动化正常，**不能替代真实 Windows 11 实机验证**。
- 涉及外观、显隐、启动项、资源管理器修复或主题的改动，请在 PR 中写明实机环境（Windows 版本与 build）与观察到的结果，可参考 `docs/功能与验证.txt` 的「五分钟实机验收」（含透明修复与主题切换步骤）。未在实机验证的内容请如实写“未在实机验证”。
- 提交测试记录、诊断报告与基准原始输出时放在 PR 描述或评论中，不要提交进仓库；只有维护者在发布时更新 `docs/测试记录*.txt`、`docs/性能基准-*.txt` 与发布包 `指南/测试记录.txt`。
- `--bench` 不属于发布验证命令，也不是用户功能；在虚拟机、演示或正在使用任务栏的场合运行前请知悉它可能短暂影响任务栏自动隐藏行为。运行前保存手头工作。
- 涉及 `docs/功能与验证.txt`、`README.md` 或界面文案的变化，请同步更新对应文档，保持“已验证 / 未验证”的表述真实。

## 4. 提交 PR 的要求

1. **先对齐范围**：较大的功能或行为变更建议先开 Issue 说明动机与方案；小修复、文档修正可以直接提 PR。
2. **一个 PR 聚焦一件事**：把重构、格式化与功能改动拆开。描述里写清楚：改了什么、为什么、对用户可见的影响、如何验证的（实际运行的命令与结果、实机或测试环境）。涉及性能的改动请附 `--bench` 前后数据并注明机器环境（CPU 逻辑核数、Windows build、是否 FakeBridge 界面基准）。
3. **同步文档与截图**：用户可见的行为、界面文案、配置项或命令变化，需要同时更新 `README.md`、相关 `docs/` 文档与 `docs/功能与验证.txt`；在 `CHANGELOG.md` 顶部按现有格式增加一条面向下一版本的变更记录，或先在 PR 描述中说明、由维护者发版时统一整理，不要改写已发布版本的历史条目；界面或主题变化时更新 `docs/screenshots/` 中对应截图（保持 `legacy-1.0.1.png` 不动为历史记录）。版本号与发布日期由维护者在发布时统一修改，普通 PR 不要改版本号。
4. **保持产品边界**，不要引入以下内容：
   - 网络请求、遥测、自动更新、账号或云端功能；
   - 要求管理员权限的清单、服务、驱动或系统级安装；
   - 自动下载 / 自动安装运行库或其他软件；
   - 未经用户确认就重启、结束资源管理器或其他进程；或卸载、强行结束、搬移、改写独立版 TranslucentTB、SmartTaskbar 等第三方程序的进程与配置；
   - 绕过或削弱 Windows 安全功能、签名校验、SmartScreen 或组织策略的做法；
   - 对 `Assets/render/` 下 8 个上游原生资源的任何修改，或新增未经许可说明的二进制文件。
5. **第三方代码与资源**：仅在许可与 GPL-3.0 兼容、且补充了归属与许可文件（根目录 `LICENSE` 保持 GPL-3.0 全文；`licenses/`、`src/` 与发布包 `Licenses/` 的归属文件保持同步）时才可引入；涉及二进制时须同时提供对应源码或可复现的获取方式。来源不明的代码请勿提交。新增运行时下载或修改系统设置的功能需要特别审慎并事先讨论。
6. **不要提交**：
   - 构建产物：`TaskbarFlow.exe`、`*.pdb`、`obj/`、`bin/`、`*.obj`、`*.exp`、`*.ilk` 等；
   - 开发暂存目录 `.work/`（已被 `.gitignore` 忽略，仓库不跟踪）；
   - `%LOCALAPPDATA%\TaskbarFlow` 下的任何个人数据：`settings.json`、`visibility-session.json`、`renderer-2026.4-x64/`、`renderer-temp/`、日志、导出备份、状态快照、诊断报告；
   - IDE 与个人文件：`.vs/`、`*.user`、`*.suo`、临时文件；
   - 发布压缩包与生成的 `SHA256.txt`（统一放在被 `.gitignore` 忽略的 `release/` 或 `dist/` 目录）。
   `.gitignore` 已覆盖这些内容，但请仍用 `git status` 自查。`docs/screenshots/`、`docs/测试记录*.txt`、`docs/性能基准-*.txt`、`third_party/`、`runtime/`、`licenses/` 属于应跟踪的文件，不要误删或误忽略。
7. **提交信息**：用简明的一句话说明改动目的；PR 标题同理。不要提交密钥、令牌或任何个人隐私信息。

## 5. 报告问题

在 Issue 中尽量提供：

- TaskbarFlow 版本（侧栏底部或 `--diagnose` 报告首行，应为 `TaskbarFlow 1.0.2 | Windows x64`）、Windows 版本与 build（`winver`）；
- 是否同时安装或运行独立版 TranslucentTB、SmartTaskbar；是否从 1.0.1 或更早版本升级而来；
- 若涉及透明失效：外观服务状态文字（「需要重启资源管理器」/「外观组件已退出」等）与是否尝试过「修复透明（重启资源管理器）」；
- 若涉及界面主题：系统深浅色设置、所选主题与期望效果；
- 复现步骤、期望结果与实际结果（可附截图）；
- 如方便，附上 `--diagnose` 报告，或在「设置与诊断 → 保存状态快照」保存的文本。两者都不含窗口标题；但 `--diagnose` 中“Explorer still hosts an older appearance engine”一行会包含旧组件 DLL 的文件路径（可能带用户名 / 临时目录），公开粘贴前请检查或遮盖。

涉及安全或隐私的内容，请先删除个人信息，不要在公开 Issue 中粘贴无关的日志或截图。

## 6. 许可证

TaskbarFlow 新增的主程序及其源代码以 GNU GPL v3.0 发布（仓库根目录 `LICENSE`）；第三方组件按各自原有条款，归属见 `licenses/组件归属.txt`（发布包为 `Licenses/组件归属.txt`）。本程序无任何担保。
