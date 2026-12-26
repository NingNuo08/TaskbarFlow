# 参与贡献 TaskbarFlow

感谢你愿意改进 TaskbarFlow。本文说明如何构建、代码与界面约定、本地化 / 主题 / DPI / 无障碍规则、提交前自检与开发命令、PR 要求。开始前请先阅读 [README.md](README.md)（或 [README.en.md](README.en.md)），了解功能边界、[性能与流畅度](README.md#性能与流畅度) 数据与[已知限制](README.md#已知限制与验证边界)。

向本项目提交贡献，即表示你同意以 **GNU GPL v3.0** 授权你的贡献（与项目现有许可一致；本项目没有 CLA，也不需要转让版权）。

## 1. 环境与构建

目标平台是 Windows 11 x64，语言级别固定为 **C# 5**，编译目标为 **.NET Framework 4.8**。当前基线版本为 **1.0.3**（2026-12-26）。

- **主程序（日常开发只需这一步）**
  1. 取源码：仓库 `src/`，或发布包内的 `Source/TaskbarFlow-source.zip`（两者内容一致）。
  2. 在源码目录执行 `Build.cmd`。
  3. 脚本先运行 `sync-version.ps1`，再调用系统自带的 `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`；关键步骤等价于：

     ```bat
     powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0sync-version.ps1"
     "%CSC%" -out:TaskbarFlow.exe @build.rsp
     ```

     输出当前目录下的 `TaskbarFlow.exe`。全程本地离线：不联网、无需 Visual Studio、无需包还原、不改注册表、不安装软件；`sync-version.ps1` 只依赖 Windows 自带的 PowerShell。
  4. **`-out:TaskbarFlow.exe` 必须位于 `@build.rsp` 之前**：`build.rsp` 已列出源文件，`csc` 要求输出选项在源文件之前（1.0.2 修复、1.0.3 沿用）。
  5. 若系统精简掉了 .NET Framework 编译器，可用 Visual Studio 或 .NET Framework 4.x SDK 的 `csc`；**编译前仍需先运行同步脚本**：

     ```bat
     powershell -NoProfile -ExecutionPolicy Bypass -File .\sync-version.ps1
     csc -out:TaskbarFlow.exe @build.rsp
     ```

- **单一版本源与构建时的清单 / 版本资源（1.0.3）**
  - 只在 `src/Version.cs` 的 `AppInfo` 中写版本：`AppInfo.Version="1.0.3"`、`AppInfo.FileVersion="1.0.3.0"`。
  - `Program.cs` 的 `[assembly:AssemblyVersion(TaskbarFlow.AppInfo.FileVersion)]` / `AssemblyFileVersion` 引用它；侧栏版本、`--diagnose` 首行、状态快照头等引用 `AppInfo.Version`。**新代码不要再硬编码版本号。**
  - `sync-version.ps1` 从 `Version.cs` 读取 `FileVersion`，把 `Assets/TaskbarFlow.manifest` 的 `assemblyIdentity version` 同步为同一值；找不到或缺文件会失败退出。
  - 1.0.3 已删除预编译的 `Assets/TaskbarFlow.res`。`build.rsp` 使用 `-win32icon:Assets/TaskbarFlow.ico` 与 `-win32manifest:Assets/TaskbarFlow.manifest`，Win32 `VS_VERSION_INFO` 由 `csc` 依据程序集版本属性生成；`VersionInfo.FileVersion` / `ProductVersion` 应为 `1.0.3.0`。仓库中不存在也不应再提交 `TaskbarFlow.res`。
- **新增 `.cs` 文件**必须同时加入 `build.rsp` 的源文件列表。当前列表包含 `Version.cs`、`Assets.cs`、`Core.cs`、`Shell.cs`、`Classic.cs`、`Renderer.cs`、`Program.cs`、`Controls.cs`、`Panel.cs`、`Dialogs.cs`、`Checks.cs`、`Bench.cs`。
- **不要改动 `Assets/render/` 下的 8 个文件**（`TranslucentTB.exe`、`ExplorerHooks.dll`、`ExplorerTAP.dll`、`ProgramLog.dll`、`Xaml.dll`、`resources.pri`、`Assets/SplashScreen.jpeg`、`Assets/SplashScreen.scale-400.jpeg`）。它们是上游 TranslucentTB 2026.4 portable-x64 的原样资源，`build.rsp` 的 `tf.render.0`–`tf.render.7` 与 `Assets.cs` 的 `Names` / `Digests` 必须和它们一一对应。要改变外观行为应通过配置模型或上游源码流程，而不是替换这些文件。`TaskbarFlow.ico`、`TaskbarFlow.manifest` 是构建必需文件，不要忽略或删除。
- **原生后端**只有在你需要修改渲染器本身时才涉及：完整上游源码在 `third_party/TranslucentTB-2026.4-source.zip`（发布包为 `Source/TranslucentTB-2026.4-source.zip`），请按其中的 `CONTRIBUTING.md` 准备对应版本的 Visual Studio、Windows SDK 与 vcpkg/NuGet。主程序构建不依赖它。
- 版本机制、发布包清单与打包流程见 [docs/构建与发布.md](docs/构建与发布.md)。

## 2. 代码与界面约定

### 基本风格

- 现有代码仍是**紧凑风格**：为了在单文件、离线 `csc` 构建约束下保持紧凑，常见单行多语句、内联匿名委托与紧凑排版。1.0.2 起界面已拆分为明确的控件、主题与对话框类；1.0.3 进一步按本地化、DPI、无障碍职责分层。
- **新增或改写的代码建议可读优先**：命名能表达意图，函数职责单一，注释解释“为什么这样做”和平台约束，而不是复述代码。
- 与周边紧凑代码衔接时保持局部一致即可；**不要提交与功能无关的大规模格式化、重排或重命名**。
- **目标框架与语言限制**（构建会强制检查）：
  - `-langversion:5`：不要使用字符串内插（`$"..."`）、`?.`、`nameof`、表达式体成员、`out var`、元组、模式匹配、`using var` 等 C# 6+ 语法。
  - 只使用 .NET Framework 4.8 的 API，不依赖仅 .NET Core / .NET 5+ 存在的重载或程序集；也不依赖 Mono 专有重载（历史问题：`String.Split(Char, StringSplitOptions)` 在 .NET Framework 4.x 启动失败，应显式使用 `Split(Char[], StringSplitOptions)`）。
  - `build.rsp` 引用了 `System.Web.Extensions.dll` 等框架程序集；新增依赖前确认它随 Windows 的 .NET Framework 4.8 提供，且不需要管理员安装。
- **Win32 / COM 互操作**：结构体布局、字段顺序与 64 位 ABI 大小必须正确（`Checks.cs` 对 `MONITORINFO`、`APPBARDATA`、`RECT` 等有断言）；新增 P/Invoke 沿用现有字符集、`EntryPoint`、`ExactSpelling` 写法。任何结束资源管理器、结束子进程等破坏性操作必须只在用户明确确认后执行（看门狗只能结束程序自己启动的外观子进程），并在确认框如实说明影响。

### 本地化 / 双语（1.0.3）

- 所有用户可见文本一律通过 `L.S("中文","English")` 或 `L.F("中文 {0}","English {0}", args)` 提供；**不允许只加中文或只加英文**。`L.Apply(mode)` 决定 `L.English`：`en` 为真、`zh` 为假、`system` 按当前进程 UI 语言是否为中文判断；`Model.Localize()` 负责场景、材质、过滤方式、显隐方式、退出策略等模型选项名称。新增选项数组 / 枚举时同时更新 `Model.Localize()`、合法值校验与自检。
- 覆盖范围包括：导航与五页全部文本、状态发现与错误提示、外观组件状态 / 详情 / 缺失运行库 / 修复提示（Renderer / Classic）、托盘菜单与提示、`MessageDialog`、`ColorPickerDialog`、规则编辑器、高级 JSON 对话框、确认 / 通知以及模型选项；窗口标题与托盘提示也要随语言切换。
- `--diagnose` 报告是**英文技术格式**，不随界面语言变化；状态快照字段名保持英文，动态状态值可本地化。界面控件仍通过唯一 `Name` 供 `--ui-self-test` / `--bench` 查找；新增可访问性名称时使用当前语言。
- `settings.json` 顶层新增 `"language": "system" | "zh" | "en"`（默认 `system`）。读取旧备份 / 缺省字段按 `system`；无效值必须拒绝导入。修改 `Preferences` 时同步更新 `Export`、`From`、默认值、校验与 `Checks.cs`。

### 主题、对话框与自绘控件

- 不要在控件或对话框里硬编码颜色；统一从 `Theme.*` 调色板取色（`Theme.WindowBg`、`Theme.CardBg`、`Theme.Text`、`Theme.Accent`、`Theme.InputBg`、`Theme.Danger` 等），确保浅色与深色下都清晰可读。托盘菜单用 `ThemeMenuColors` 自定义 `ProfessionalColorTable`。
- 新对话框请使用自绘 `MessageDialog`（`Ask` / `Info`）而不是原生 `MessageBox`；颜色选择使用 `ColorPickerDialog`（HSV 滑杆 + 数值步进器 + 实时预览 + Hex）而不是原生 `ColorDialog`；新建或弹出的 `Form` 在 `OnHandleCreated` 中调用 `Ui.DarkTitle(this)` 以支持深色标题栏并开启双缓冲。Windows 的 `OpenFileDialog` / `SaveFileDialog` 保持系统原生外观是有意行为，不要强行改暗。
- 新页面 / 控件沿用 `Controls.cs` 的轻量控件（`StackPanel`、`WrapPanel`、`PillButton`、`SwitchBox`、`SelectBox`、`IosSlider`、`IosStepper`、`IosScrollBar`、`IosListView`、`NavButton`）；不要回到嵌套 `AutoSize` 布局面板。
- **页面缓存与就地更新**：页面应接入 `MainPanel` 的 `pageViews` 缓存与后台预热，不要每次切页销毁重建整页。主题切换由 `ApplyTheme` 就地对已缓存页面换色（`Tag` 语义角色 + 控件主题属性），**不要重建控件或改变引用**；语言切换由 `ApplyLanguage` / `ApplySettingsFromPreferences` 即时刷新。状态文本使用 `Ui.StatusText` 或加入 `RefreshStatus` 的标签集合做差量更新；状态标签保持固定高度。拖动类控件（不透明度滑杆等）在拖动期间合并节流（70 ms，约 14 次/秒），松手提交最终值。
- 主题 / 语言在窗口隐藏时切换应延迟标记（`visualDirty`），下次打开再应用；`--tray` 启动不预热隐藏页面。

### DPI 缩放（1.0.3）

- 主窗口与对话框使用 `AutoScaleMode.None`；`Ui.InitDpi()` 按系统 DPI 计算 `Ui.Scale`。**所有自绘尺寸、间距、圆角、滚动条、开关、下拉、滑杆、步进器、图标、列表列宽与内边距都必须经 `Ui.S(...)` / `Ui.SF(...)` 换算**，不要写死像素；字体保持 point 字号，由 GDI+ 随 DPI 渲染。
- 100% 布局已复核，`Checks.cs` 有 `Ui.S` 缩放断言；**物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换尚未实机验证**，PR 中不要声称已通过高 DPI 实机验收。

### 可访问性与键盘（1.0.3）

- 自绘可交互控件必须暴露 MSAA 无障碍对象 / 角色：按钮 / 导航用 `ButtonAccessible`（`PushButton`、`DefaultAction`、`DoDefaultAction` 执行点击）；开关用 `SwitchAccessible`（`CheckButton`、`Checked` 状态、默认动作切换）；下拉框对应 ComboBox、滑杆 Slider、步进器 SpinButton、滚动条 ScrollBar；列表使用原生 `ListView`。自绘控件要有可访问名称 / 角色与焦点高亮描边，键盘可到达或用等效键盘操作。
- 主视图支持 `PageUp` / `PageDown` / `Home` / `End` 键盘滚动；焦点在 `TextBox` 时不拦截。`SelectBox` 支持方向键、空格、回车、首字母跳转；下拉框与步进器应把滚轮事件标记为已处理，避免同时滚页。新增快捷键时不要与文本输入冲突。
- 自检已覆盖部分角色 / 默认动作，但**没有屏幕阅读器 / Narrator 端到端人工验收**，UIA 高级模式（如滑杆 `RangeValue`）未逐一验证；新增交互时请如实说明验证范围，并优先在实机上用键盘完整操作一遍。

### 轮询、线程与配置持久化

- 约 150 ms 的显隐轮询由后台线程 `TaskbarFlow visibility poll` 执行；涉及 `Tick` / `Configure` / `Preview` / `Stop` / 异步修复的共享状态必须通过 `lock(sync)` 或等价同步访问，不要从后台线程直接操作 WinForms 控件；UI 更新用 `BeginInvoke`。耗时操作（等待 Explorer 等）不得阻塞 UI 线程，沿用 `BeginRepair` / `FinishRepair` 的异步模式，并在操作期间禁用相关入口防止重复。
- 通过 `Files.Write` / `Files.WriteChanged` 原子写入，只写 `%LOCALAPPDATA%\TaskbarFlow` 或用户明确选择的位置。`theme` 与 `language` 都遵循“旧配置缺省按 `system`、非法值拒绝”的兼容规则。
- 任务栏发现 / 进程校验沿用现有的属主与句柄验证、`Model.Decide` 决策与兼容回退；不要放宽只向经验证的真实任务栏窗口发送私有消息的约束。

## 3. 提交前自检与开发命令

在解压好的程序目录（或 `src\` 构建输出目录）打开 CMD 或 PowerShell，依次运行（路径可换）：

```powershell
.\TaskbarFlow.exe --self-test    "$env:TEMP\TaskbarFlow-core.txt"
.\TaskbarFlow.exe --ui-self-test "$env:TEMP\TaskbarFlow-ui.txt"
.\TaskbarFlow.exe --diagnose     "$env:TEMP\TaskbarFlow-system.txt"

# 以下仅面向开发者，不是只读命令或用户功能，见下
.\TaskbarFlow.exe --bench        "$env:TEMP\TaskbarFlow-bench.txt"
.\TaskbarFlow.exe --shots        "$env:TEMP\TaskbarFlow-shots"
.\TaskbarFlow.exe --soak         "$env:TEMP\TaskbarFlow-soak.txt"
```

| 命令 | 作用 | 副作用 | 1.0.3 基线结果 |
| --- | --- | --- | --- |
| `--self-test <报告.txt>` | 核心断言：配置 / 主题 / 语言偏好的默认值、往返与非法值拒绝；本地化；DPI 缩放；单一版本源到程序集与 Win32 文件版本；显隐决策与任务栏属主校验；颜色 / HSV 转换；资源释放与损坏缓存修复；旧 TAP/Hooks 摘要比对；看门狗对话框宽限与 15 秒启动超时；无障碍角色与默认动作；启动命令转义等 | 只写报告；系统调用由测试替身代替 | **66 项 PASS**（`docs/测试记录-核心.txt`） |
| `--ui-self-test <报告.txt>` | 在核心断言之外短暂打开控制中心并自动操作：页面缓存复用、主题切换就地复用缓存控件、English / 简体中文切换与持久化、下拉 / 滑条 / 开关 / 步进器、强制预览、规则对话框、异步修复按钮与边界、退出码 1 无冲突时仍显示修复按钮、无托盘启动等 | 同上；不修改真实注册表、不写自启、不启动真实渲染进程，也不改动真实任务栏 | **95 项 PASS**（含 66 项核心断言，不重复相加；`docs/测试记录.txt`） |
| `--diagnose <报告.txt>` | 只读系统诊断（英文技术格式）：Windows build、CLR、任务栏发现、自动隐藏状态、当前路径是否登记为登录启动项、独立版 / 已有渲染器是否占用内核、资源管理器是否仍驻留旧外观组件（含路径）、运行库检查等 | 只写指定报告；不应用外观、不注册启动项、不重启资源管理器 | 成功 0；参数不是恰好一个输出路径返回 2；失败返回 1。1.0.3 见下 |
| `--bench [报告.txt]` | **仅开发者**的微基准：`WindowsBridge.Tick`、`Bar.Scan`、冷构建、缓存切页、滚动、主题切换、概览↔智能显隐交替、`RefreshStatus` 等 | **不是只读命令**：用真实 `WindowsBridge` 驱动本机任务栏逻辑，测量期间可能临时接管任务栏自动隐藏并发送显隐消息，结束时恢复；不启动渲染器。界面部分用 `FakeBridge` | 不设 PASS/FAIL；输出毫秒均值。1.0.3 见 `docs/性能基准-1.0.3.txt` |
| `--shots [输出目录]` | **仅开发者**的文档截图离屏渲染：生成中文浅 / 深色页面、English 深色页面、规则编辑器、HSV 取色器、示例消息框等 PNG | 使用 `ShotBridge` 测试替身并在 `%TEMP%` 临时宿主中离屏渲染，不改真实设置 / 不显示托盘；默认输出 `%TEMP%\TaskbarFlow-shots` | 输出 PNG；失败返回 1 |
| `--soak [报告.txt]` | **仅开发者**的短时浸泡：`FakeBridge` 下 40 轮（40 次主题切换 + 200 次页面导航），比较 GDI / USER 句柄与工作集 | 仅测试宿主与 `FakeBridge`，不接触真实任务栏 / 渲染器；默认报告 `%TEMP%\TaskbarFlow-soak.txt` | 1.0.3 见 `docs/浸泡测试-1.0.3.txt` |

说明：

- 自检通过时退出码为 0，失败为 1；每项打印 `PASS`，`--ui-self-test` 报告末尾为 `OK. No shell changes, no login entry and no renderer process launched during tests.`。完整基线见 `docs/测试记录-核心.txt` 与 `docs/测试记录.txt`（发布包中为 `指南/测试记录.txt`）。
- 自检使用**模拟的系统边界**（界面部分为 `FakeBridge`），不触碰真实注册表、任务栏或渲染器。通过自检只能说明逻辑与界面自动化正常，**不能替代真实 Windows 11 实机验证**。
- 涉及外观、显隐、启动项、资源管理器修复、看门狗、主题 / 语言或 DPI 的改动，请在 PR 写明实机环境（Windows 版本与 build）与观察结果，可参考 `docs/功能与验证.txt` 的「五分钟实机验收」。1.0.3 的异步修复 / 看门狗 / 退出码兜底只在自检边界中验证；未在实机验证的内容请如实写“未实机验证”。
- 提交测试记录、诊断报告与基准 / 浸泡原始输出时放在 PR 描述或评论中，不要提交进仓库；只有维护者在发布时更新 `docs/测试记录*.txt`、`docs/性能基准-*.txt`、`docs/浸泡测试-*.txt` 与发布包 `指南/测试记录.txt`。
- `--bench` 会在真实桥接部分驱动本机任务栏逻辑，运行前保存工作；`--shots` / `--soak` 使用测试替身，不是用户功能，也不属于发布验证。截图生成后不要手工修改像素；离屏渲染产物与实机任务栏截图 `taskbar-transparent.png` 用途不同。
- 涉及 `README.md`、`README.en.md`、`docs/功能与验证.txt` 或界面文案的变化，请同步更新对应文档，保持“已验证 / 未验证”的表述真实。

### 持续集成

仓库包含 `.github/workflows/build.yml`（GitHub Actions，`windows-latest`）：在推送到 `main`、Pull Request 与手动触发时运行 `src\Build.cmd` 离线构建，执行 `--self-test`（66 项）与 `--ui-self-test`（95 项），校验 `Version.cs` 的 `FileVersion` 与 EXE 的 `FileVersion` / `ProductVersion`、清单 `assemblyIdentity version` 一致，并无论成败上传 `TaskbarFlow-*.txt` 测试报告 artifact；工作流权限仅为 `contents: read`。CI 是否通过以仓库 Actions 实际运行记录为准；本地仍需按本节运行自检，涉及真实系统行为的改动需实机验证。PR 模板见 `.github/PULL_REQUEST_TEMPLATE.md`。

## 4. 提交 PR 的要求

1. **先对齐范围**：较大的功能或行为变更建议先开 Issue 说明动机与方案；小修复、文档修正可直接提 PR。新 Issue 使用 `.github/ISSUE_TEMPLATE/` 的 Bug report / Feature request 模板（可用 English 或简体中文）。
2. **一个 PR 聚焦一件事**：重构、格式化与功能改动分开。描述写清楚：改了什么、为什么、对用户可见的影响、如何验证（实际命令与结果、实机或测试环境）。涉及性能的改动请附 `--bench` 前后数据并注明机器环境（CPU 逻辑核数、Windows build、是否 `FakeBridge` 界面基准）。
3. **同步文档与截图**：用户可见的行为、界面文案、配置项或命令变化，需要同时更新 `README.md` **和** `README.en.md`、相关 `docs/` 文档（含 `docs/功能与验证.txt`、`docs/构建与发布.md` / `docs/故障排查.md` 如适用），并在 `CHANGELOG.md` 顶部按现有格式增加一条面向下一版本的变更记录（或先在 PR 描述中说明、由维护者发版时整理），不要改写已发布版本的历史条目。界面变化时用 `--shots` 重新生成 `docs/screenshots/` 对应图片并检查两份 README 的引用；保留 `legacy-1.0.1.png` 作为历史记录，`taskbar-transparent.png` 是实机任务栏截图，不要用离屏渲染图冒充。版本号与发布日期由维护者在发布时统一修改，普通 PR 不要改版本号。
4. **PR 自查清单**（与 `.github/PULL_REQUEST_TEMPLATE.md` 一致，至少覆盖）：
   - [ ] `src\Build.cmd` 离线构建成功；
   - [ ] `--self-test` 通过（本地报告，不提交进仓库）；
   - [ ] `--ui-self-test` 通过（界面改动时必跑）；
   - [ ] 版本 / 清单一致：未硬编码新版本号，`Version.cs`、EXE `VersionInfo`、manifest 身份一致；
   - [ ] 新增 / 修改的用户可见文本同时提供中文与 English（`L.S` / `L.F`），并在两种语言下检查过界面；
   - [ ] 新控件在浅色 / 深色下可读、可键盘到达、具可访问性名称 / 角色与焦点视觉；自绘尺寸使用 `Ui.S` / `Ui.SF`；
   - [ ] 涉及透明修复 / Explorer / 托盘 / 显隐等行为改动时已在真实 Windows 11 上验证（注明 build），或在 PR 中明确标注未实机验证；
   - [ ] 文档（`README.md`、`README.en.md`、`docs/`、`CHANGELOG.md`）与截图已同步；
   - [ ] 未提交构建产物、个人数据、日志或含隐私的截图。
5. **保持产品边界**，不要引入以下内容：
   - 网络请求、遥测、自动更新、账号或云端功能；
   - 要求管理员权限的清单、服务、驱动或系统级安装；
   - 自动下载 / 自动安装运行库或其他软件；
   - 未经用户确认就重启、结束资源管理器或其他进程；或卸载、强行结束、搬移、改写独立版 TranslucentTB、SmartTaskbar 等第三方程序的进程与配置；
   - 绕过或削弱 Windows 安全功能、签名校验、SmartScreen 或组织策略的做法；
   - 对 `Assets/render/` 下 8 个上游原生资源的任何修改，或新增未经许可说明的二进制文件。
6. **第三方代码与资源**：仅在许可与 GPL-3.0 兼容、且补充了归属与许可文件（根 `LICENSE` 保持 GPL-3.0 全文；`licenses/`、`src/` 与发布包 `Licenses/` 的归属文件同步）时才可引入；涉及二进制须同时提供对应源码或可复现的获取方式。来源不明的代码请勿提交；新增运行时下载或修改系统设置的功能需先讨论。
7. **不要提交**：
   - 构建产物：`TaskbarFlow.exe`、`*.pdb`、`obj/`、`bin/`、`*.obj`、`*.exp`、`*.ilk` 等；
   - 开发暂存目录 `.work/`（已被 `.gitignore` 忽略，仓库不跟踪）；
   - `%LOCALAPPDATA%\TaskbarFlow` 下的任何个人数据：`settings.json`、`visibility-session.json`、`renderer-2026.4-x64/`、`renderer-temp/`、日志、导出备份、状态快照、诊断报告；
   - IDE 与个人文件：`.vs/`、`*.user`、`*.suo`、临时文件；
   - 发布压缩包与生成的 `SHA256.txt`（统一放在被 `.gitignore` 忽略的 `release/` 或 `dist/` 目录）。
   `.gitignore` 已覆盖这些内容，但请仍用 `git status` 自查。`.github/`、`SECURITY.md`、`README.en.md`、`docs/screenshots/`、`docs/测试记录*.txt`、`docs/性能基准-*.txt`、`docs/浸泡测试-*.txt`、`third_party/`、`runtime/`、`licenses/` 属于应跟踪内容，不要误删或误忽略。
8. **提交信息**：用简明的一句话说明改动目的；PR 标题同理。不要提交密钥、令牌或个人隐私信息。

## 5. 报告问题与安全问题

在 Issue 中尽量提供：

- TaskbarFlow 版本（侧栏底部或 `--diagnose` 报告首行，应为 `TaskbarFlow 1.0.3 | Windows x64`）、Windows 版本与 build（`winver`）；
- 界面语言与主题（English / 简体中文；跟随系统 / 浅色 / 深色）、系统 DPI 与显示器数量（如涉及布局问题）；
- 是否同时安装或运行独立版 TranslucentTB、SmartTaskbar；是否从旧版本升级而来；
- 若涉及透明失效：外观服务状态文字（「需要重启资源管理器」/「外观组件被对话框阻塞」/「外观组件启动超时」/「外观组件已退出」等；English 对应 “Explorer restart required” / “Appearance engine blocked by a dialog” / “Appearance engine startup timed out” / “Appearance engine exited”）与是否尝试过「修复透明（重启资源管理器）」及结果；
- 若涉及界面：所用语言 / 主题、是否使用键盘或读屏软件、期望效果；若涉及取色器，请说明是否需要滴管（当前不支持）；
- 复现步骤、期望结果与实际结果（可附截图）；
- 如方便，附上 `--diagnose` 报告或在「设置与诊断 → 保存状态快照」保存的文本。`--diagnose` 中 `Explorer still hosts an older appearance engine` 一行会包含旧组件 DLL 的文件路径（可能带用户名 / 临时目录）；状态快照包含 `Language`、`RepairSuggested` 等字段。两者都不含窗口标题；公开粘贴前请检查并遮盖个人信息。

**安全漏洞请不要开公开 Issue**：按 [SECURITY.md](SECURITY.md) 使用 GitHub 私下漏洞报告，并提供版本、Windows build、影响说明与可复现步骤；给维护者合理的响应时间后再公开。涉及 `TranslucentTB.exe` 等上游组件的漏洞也可同时报告给上游项目。

## 6. 许可证

TaskbarFlow 新增的主程序及其源代码以 GNU GPL v3.0 发布（仓库根目录 `LICENSE`）；第三方组件按各自原有条款，归属见 `licenses/组件归属.txt`（发布包为 `Licenses/组件归属.txt`）。本程序无任何担保。
