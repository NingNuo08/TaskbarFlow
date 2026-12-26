# 更新日志

本文档记录 TaskbarFlow 各版本的主要变更。发布日期与最终条目以 GitHub Release 和随包 `先读我.txt` 为准；每个已发布版本的条目只记录该版本实际交付的内容。

## [1.0.3] — 2026-12-26

### 新增

- **English 界面与界面语言偏好**：`settings.json` 顶层新增 `"language": "system" | "zh" | "en"`（默认 `system`；旧备份或缺少该字段按跟随系统读取，无效值拒绝导入）。「设置与诊断 → 语言 / Language」为页面第一张卡片，可选跟随系统 / 简体中文 / English，切换即时生效并持久化。导航与五页全部文本、状态与发现提示、外观组件状态 / 详情 / 缺失运行库 / 修复提示、托盘菜单与提示、消息对话框、HSV 取色器、规则编辑器、高级 JSON 对话框、错误 / 确认通知及场景 / 材质 / 显隐方式 / 退出策略 / 过滤方式 / 日志级别等选项名称全部通过 `L.S` / `L.F` 本地化；`--diagnose` 保持英文技术格式。英文说明见 `README.en.md`。
- **自绘深色收尾**：托盘右键菜单用 `ThemeMenuColors` 随主题绘制；所有确认 / 提示（含启动阶段致命错误提示）改用自绘 `MessageDialog`（胶囊按钮、随主题）；原生 `ColorDialog` 改为自绘 HSV 取色器 `ColorPickerDialog`（色相 / 饱和度 / 明度滑杆与步进器、实时预览、Hex 输入；无滴管）。Windows 原生 `OpenFileDialog` / `SaveFileDialog` 仍跟随系统外观，不被应用主题强制变暗。
- **启动看门狗**：外观组件启动后，若 2.5 秒内出现上游模态对话框（`#32770`）或 15 秒内仍无 `TrayWindow`，自动结束子进程并显示「外观组件被对话框阻塞」或「外观组件启动超时」与修复按钮，不再无限停在「组件启动中」。
- **键盘滚动与焦点视觉**：主视图支持 `PageUp` / `PageDown` / `Home` / `End`（焦点在文本框时不拦截）；滚轮与自绘滚动条拖动可用；`SelectBox` 支持方向键、空格、回车与首字母跳转，下拉框与步进器消费滚轮避免同时滚页。按钮、导航、开关、下拉、滑杆、步进器获得焦点时绘制高亮描边。
- **MSAA 可访问性**：`PillButton` / `NavButton` 暴露 `ButtonAccessible`（PushButton、DefaultAction、`DoDefaultAction` 点击）；`SwitchBox` 暴露 `SwitchAccessible`（CheckButton、Checked、默认动作切换）；`SelectBox`、`IosSlider`、`IosStepper`、`IosScrollBar` 分别报告 ComboBox、Slider、SpinButton、ScrollBar 角色；`IosListView` 使用原生 List。
- **按系统 DPI 缩放**：主窗口与全部对话框使用 `AutoScaleMode.None`；新增 `Ui.InitDpi()` 与 `Ui.Scale` / `Ui.S()` / `Ui.SF()`，自绘度量、圆角、间距、开关、下拉、滑杆、步进器、滚动条、列表列宽、内边距与图标统一按 DPI 缩放，字体保持 point 字号。100% 布局已复核；物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换尚未实机验证。
- **开发者截图与浸泡命令**：`--shots [目录]` 离屏渲染中文浅 / 深色各页、English 深色各页、规则编辑器、取色器与示例消息框；`--soak [报告]` 在 `FakeBridge` 下做 40 轮短时句柄 / 工作集浸泡。均为开发用途，不是用户功能。
- **仓库协作材料**：新增 `README.en.md`（完整英文对应）、`.github/workflows/build.yml`、`.github/ISSUE_TEMPLATE/`（bug report / feature request / config）、`.github/PULL_REQUEST_TEMPLATE.md` 与 `SECURITY.md`（私下漏洞报告与范围）。

### 修复与可靠性

- **修复透明改为后台异步执行**：1.0.2 的同步修复会阻塞 UI 线程等待 Explorer（最长约 12 秒）。1.0.3 在确认后由后台线程 `TaskbarFlow repair` 执行 `RestartExplorerAndRetry`，完成时通过 `BeginInvoke` 回到 UI 线程收尾；修复期间面板暂时禁用、显示等待光标与「正在重启 Windows 资源管理器，请稍候…」提示，完成后恢复并提示成功 / 失败，避免重复操作。任务栏 / 桌面短暂消失后恢复，已打开的文件资源管理器窗口会关闭，其他程序不受影响；重启 Explorer 并自动重连的底层路径不变。修复期间保存、编辑、配置、预览入口均被拦截并提示「正在修复任务栏外观，请稍候…」。
- **退出码 1 的修复按钮兜底**：即使预检未发现旧 `ExplorerTAP.dll` / `ExplorerHooks.dll`，子进程以退出码 1 退出时也设置 `RepairSuggested=true` 并显示「修复透明（重启资源管理器）」按钮，状态为「外观组件已退出」；其他退出码给出对应代码与排查提示。
- **看门狗代替无限等待**：见上「启动看门狗」；若看门狗触发后重查仍检测到旧模块，详情同时指出旧模块路径。
- **正常停止等待缩短**：关闭外观组件时等待子进程退出的时间由 1800 ms 降至 900 ms，超时再结束进程并回收 Job Object。

### 优化与性能

- **显隐轮询移出 UI 线程**：约 150 ms 的 `WindowsBridge.Tick` 在独立后台线程 `TaskbarFlow visibility poll` 中执行，`Host` 以 `lock(sync)` 保护 `Tick` / `Configure` / 预览 / 停止 / 异步修复等共享状态；UI 定时器只处理激活事件、预览超时、系统主题检查、状态刷新与错误提示。`Bar.Scan` 保持约 1.2 秒一次，任务栏句柄失效或找不到任务栏时 `forceScan` 让下一 tick 立即重扫。
- **主题切换改为就地换肤**：不再销毁重建页面，遍历已缓存页面更新 `StackPanel` 背景与 `Label` 语义颜色（`Tag` 角色）并重绘，控件引用不变（自检断言主题切换复用缓存控件）。同一 1.0.3 代码下主题切换基准由 164.68 ms/次降至 23.44 ms/次。窗口隐藏时切换主题只标记 `visualDirty`，下次打开再应用；`--tray` 登录启动不预热隐藏页面。
- **本机基准结果（1.0.3 最终版，Windows 11 专业版 build 26300、12 逻辑核；仅代表本机）**：`WindowsBridge.Tick`（智能模式、外观关闭）0.365 ms/次；`Bar.Scan` 0.866 ms/次；禁用预热的冷构建（`Navigate + DoEvents`）：智能显隐 84.62 ms、外观场景 129.40 ms、窗口规则 78.56 ms、设置与诊断 167.28 ms；命中缓存后切页（10 次均值）：概览 6.393 ms、智能显隐 6.797 ms、外观场景 6.645 ms、窗口规则 4.353 ms、设置与诊断 6.630 ms；概览↔智能显隐交替 + 重绘 + `DoEvents` 19.725 ms/次；`RefreshStatus` 0.0082 ms/次；设置页滚动仅布局移动 1.361 ms/步，滚动一步 + 重绘 + `DoEvents` 18.587 ms/次；主题切换 23.44 ms/次（10 次均值）。1.0.3 的数值高于 1.0.2 最终版（如概览切页 4.539 → 6.393 ms），来自新增语言卡片、主题化控件与对话框改造以及测试时机器负载，可用 `--bench` 复现；相对 1.0.1 的整页重建（例如外观场景 1093.8 ms）仍低一至两个数量级。原始报告：`docs/性能基准-1.0.3.txt`，对照 `docs/性能基准-1.0.2.txt` 与 `docs/性能基准-1.0.1.txt`。
- **短时浸泡（本机，`--soak`）**：40 轮（40 次主题切换 + 200 次页面导航）前后 GDI 句柄 55 → 55（Δ0）；USER 句柄 191 → 190（Δ−1）；工作集 45.9 → 51.6 MB。报告见 `docs/浸泡测试-1.0.3.txt`。仅为 40 轮短时回归，不构成长期无泄漏保证；使用 `FakeBridge`。

### 工程化

- **单一版本源**：版本只在 `src/Version.cs` 的 `AppInfo.Version="1.0.3"` / `AppInfo.FileVersion="1.0.3.0"` 定义；`Program.cs` 的 `AssemblyVersion` / `AssemblyFileVersion` 引用 `AppInfo.FileVersion`，侧栏版本、`--diagnose` 首行、状态快照头等引用 `AppInfo.Version`，不再硬编码；自检断言单一版本源到达 Win32 文件版本与程序集版本。
- **构建流程**：不再使用预编译的 `Assets/TaskbarFlow.res`（已删除）；`build.rsp` 改为 `-win32icon:Assets/TaskbarFlow.ico` 与 `-win32manifest:Assets/TaskbarFlow.manifest`，由 `csc` 依据程序集版本属性生成 Win32 `VS_VERSION_INFO`。`Build.cmd` 先运行 `sync-version.ps1` 把 `TaskbarFlow.manifest` 的 `assemblyIdentity version` 同步为 `AppInfo.FileVersion`，再执行 `"%CSC%" -out:TaskbarFlow.exe @build.rsp`；实测最终 EXE 的程序集版本、`FileVersion`、`ProductVersion` 均为 `1.0.3.0`。
- **GitHub Actions**：`.github/workflows/build.yml` 在推送到 `main`、PR 与手动触发时于 `windows-latest` 执行 `src\Build.cmd`、`--self-test`、`--ui-self-test`，校验 `Version.cs` / EXE `FileVersion` / `ProductVersion` / manifest 身份一致，并上传测试报告 artifact；权限仅 `contents: read`。工作流是否通过以仓库 Actions 实际运行记录为准。
- **状态快照字段**：保存快照新增 `Language: <system|zh|en> (english=<True|False>)` 以及 `repair suggested: <True|False>`（与 `Explorer restart needed` 同一行）；字段名保持英文，状态值随当前界面语言。

### 验证

- **自检**：最终 `--self-test` 共 **66 项 PASS**；`--ui-self-test` 共 **95 项 PASS**（含 66 项核心断言，不重复相加）。新增覆盖包括主题 / 语言偏好默认值、往返与非法值拒绝；English ↔ 简体中文切换与导航 / 窗口标题 / 选项本地化；`Ui.S` 缩放换算；单一版本源到 Win32 文件版本与程序集版本；HSV↔RGB 主色与蓝色往返；开关默认无障碍动作可切换、SelectBox 角色与选中项、Slider / Stepper / ScrollBar 角色；看门狗在上游模态对话框宽限后触发与 15 秒静默启动超时；退出码 1 未识别冲突仍显示修复按钮；异步一键修复在 UI 线程之外重启 Explorer 边界并清除警告；主题切换就地复用缓存控件；English 应用并持久化、切回中文等。记录：`docs/测试记录.txt`（95 项）、`docs/测试记录-核心.txt`（66 项）。界面自检 / 基准使用模拟边界与 `FakeBridge`。
- **实机（Windows 11 专业版 build 26300 x64，真实 `explorer.exe`）**：1.0.3 最终构建以 `--tray` 启动后渲染组件常驻（`TranslucentTB.exe` 子进程约 74 MB 常驻内存），任务栏透明（`docs/screenshots/taskbar-transparent.png`），会话记录 `was_auto:false`。**1.0.3 未在实机再次触发旧 TAP 冲突**：旧组件残留复现、重启资源管理器后新版组件接管（TAP API v4）以及约 1 秒内自动重试的实机验证来自 1.0.2；1.0.3 的修复逻辑仅改为异步并新增看门狗 / 退出码兜底，重启 Explorer 的底层路径未改变，相关状态机由自检（模拟边界）覆盖。1.0.2 还实机验证过深色 / 浅色 / 跟随系统切换、DWM 深色标题栏与五页导航；1.0.3 界面截图由 `--shots` 离屏渲染（中文浅 / 深色、English 深色与对话框）。

### 已知问题

- **高 DPI 未实机验证**：物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换尚未验证；仅完成 100% 布局复核与 `Ui.S` 缩放自检。
- **可访问性边界**：未用屏幕阅读器 / Narrator 做端到端人工验收；UIA 高级模式（如滑杆 `RangeValue`）未逐一验证；自绘取色器仅支持滑杆 + Hex，无滴管。
- **可靠性验证边界**：1.0.3 的异步修复、看门狗（对话框阻塞 / 启动超时）与退出码 1 的修复按钮在自检的模拟边界中验证；未在真实 1.0.3 上重新注入旧组件或制造上游模态对话框做故障注入实机验证。已实机验证的是 1.0.2 的同一资源管理器重启修复路径与 1.0.3 的正常透明运行。
- **系统原生文件对话框**：打开 / 保存 / 导入 / 导出 / 快照使用的 `OpenFileDialog` / `SaveFileDialog` 跟随系统外观，不随应用主题强制变暗。
- **仍未实机验证**：Explorer 多屏实际显隐；注销再登录后的真实开机项与系统弹窗；Windows 10 x64 经典兼容路径；ExplorerPatcher、RoundedTB 组合；长期浸泡（本次仅 40 轮 / 200 次切换且使用 `FakeBridge`）。
- 性能与浸泡数字来自单台本机；1.0.3 切页 / 冷构建高于 1.0.2 最终版（新增语言卡片、控件改造与机器负载），界面基准使用 `FakeBridge`，不代表所有机器。不提供 ARM64 或 32 位原生构建。CI 工作流已配置，其通过情况以 Actions 实际运行结果为准。

## [1.0.2] — 2026-12-26

### 新增

- **深色模式**：新增「跟随系统 / 浅色 / 深色」三种主题（默认跟随系统）。在「设置与诊断 → 外观 → 主题」选择，或用侧栏底部的「切换深色 / 浅色」快捷按钮在明确的浅色与深色间切换。深色主题下主窗口、窗口规则对话框与高级配置 JSON 对话框使用 DWM 深色标题栏；跟随系统时按 Windows 的“应用”深浅色设置（`AppsUseLightTheme`）决定界面配色，并在运行期间自动跟随系统变化。主题只影响控制中心界面，不改变任务栏材质。
- **iOS 风格界面**：控制中心重新设计为圆角卡片、胶囊按钮、iOS 风格开关（开启为绿色）、侧栏蓝色选中胶囊与 iOS 风格下拉框、列表和浅色 / 深色两套配色；自绘控件仍保留可访问性名称与角色。
- **任务栏透明一键修复**：外观服务在启动外观组件前，按文件 SHA-256 比较资源管理器进程已加载的 `ExplorerTAP.dll`、`ExplorerHooks.dll` 与内置资源。发现旧版残留时显示「需要重启资源管理器」，并在「概览 → 外观服务」与「设置与诊断 → 运行诊断」提供「修复透明（重启资源管理器）」按钮；确认后由程序重启资源管理器并自动重新接管外观组件。用户手动重启资源管理器后，程序会在约 1 秒内自动重试接管，无需再次点击。
- **开发者性能基准**：新增 `src/Bench.cs`，编译进 EXE 后可通过 `TaskbarFlow.exe --bench [报告.txt]` 复现性能测量（真实 `WindowsBridge.Tick` / `Bar.Scan` 与 `FakeBridge` 界面基准）。**仅面向开发者，不属于用户功能，也不属于发布验证命令。**
- **配置兼容**：`settings.json` 与备份新增 `"theme": "system" | "light" | "dark"` 字段；1.0.1 旧备份或缺少 `theme` 的备份按 `system`（跟随系统）读取，无效主题值会被拒绝导入。

### 修复

- **修复旧外观组件残留导致任务栏不透明**：当资源管理器仍加载旧版 `ExplorerTAP.dll` / `ExplorerHooks.dll`（典型来源为旧版 TranslucentTB 或旧版 TaskbarFlow 的注入残留）时，1.0.1 会启动新组件后只得到退出码 1、任务栏保持不透明，需要用户自行重启资源管理器或电脑。1.0.2 改为启动前预检并给出明确状态与一键修复按钮；组件若已启动后以退出码 1 退出，也会重新检测并在存在残留时给出带退出码的「需要重启资源管理器」提示。
- **修正 `Build.cmd` 与手工 `csc` 命令的参数顺序**：`-out:TaskbarFlow.exe` 现在位于 `@build.rsp` 之前（1.0.2 为 `"%CSC%" -out:TaskbarFlow.exe @build.rsp`，手工为 `csc -out:TaskbarFlow.exe @build.rsp`），符合 `csc` 对输出选项位于源文件之前的要求。
- **版本资源同步**：`Program.cs` 程序集版本、`Assets/TaskbarFlow.manifest` 清单身份、`Assets/TaskbarFlow.res` 的版本资源与 `--diagnose` / 侧栏 / 状态快照中的版本文本统一为 1.0.2；发布 EXE 的 `FileVersion` / `ProductVersion` 为 `1.0.2.0`。

### 优化与性能

- **页面缓存**：五个页面首次访问时构建一次，之后通过显示 / 隐藏切换，不再每次切页销毁并重建整页控件树（`--ui-self-test` 验证切页复用已缓存控件）。
- **轻量自绘布局**：以自绘的 `StackPanel` / `WrapPanel` 取代嵌套的自动布局面板；圆角卡片、胶囊按钮、iOS 开关与导航项自绘并启用双缓冲；字体按字号 / 字重复用，颜色统一取自主题调色板。
- **滑杆节流**：拖动不透明度滑杆时，将写配置与通知渲染器合并到约 14 次/秒（70ms 合并窗口），松开滑杆时立即提交最终值。
- **状态标签差量更新**：状态标签使用固定高度，`RefreshStatus` 只更新文本发生变化的标签；修复透明按钮只在可见性变化时切换，避免每次刷新触发整页布局。
- **本机基准结果**（Windows 11 专业版 build 26300、12 逻辑核；仅代表本机，界面部分使用 `FakeBridge`）：
  - 切页耗时（1.0.1 每次重建整页 → 1.0.2 命中页面缓存后切换，毫秒/次；1.0.2 为 10 次真实切换均值）：概览 349.7 → 4.539；智能显隐 216.1 → 3.734；外观场景 1093.8 → 5.202；窗口规则 176.4 → 3.233；设置与诊断 932.4 → 5.341。
  - 概览 ↔ 智能显隐交替切换（含重绘与 `DoEvents`）：15.375 ms/次；`RefreshStatus`：0.0074 ms/次。
  - 冷构建一页（基准进程禁用后台预热，`Navigate + DoEvents`）：智能显隐 44.85 ms、外观场景 82.47 ms、窗口规则 56.03 ms、设置与诊断 84.50 ms（1.0.1 对应约 235.6 / 1017.4 / 208.0 / 900.9 ms）；正常运行时窗口显示后即后台预热其余页面。
  - 后台轮询与 1.0.1 基本持平：`WindowsBridge.Tick`（智能模式、外观关闭）0.211 ms/次，`Bar.Scan` 0.534 ms/次（1.0.1 基线 0.247 / 0.529 ms/次）。
  - 原始报告：`docs/性能基准-1.0.2.txt` 与对照基线 `docs/性能基准-1.0.1.txt`。

### 验证

- **自检**：`--self-test` 共 **48 项核心断言** PASS；`--ui-self-test` 共 **72 项 PASS**（含 48 项核心断言，不重复相加）。新增断言覆盖默认系统主题、主题偏好往返、无效主题拒绝、深色 / 浅色 / 跟随系统应用与持久化、侧栏快捷切换、页面缓存复用、旧 `ExplorerTAP.dll` 摘要判定（陈旧、匹配、文件缺失、无关模块）以及修复按钮的出现与一键修复边界。原始记录：`docs/测试记录.txt`（72 项）、`docs/测试记录-核心.txt`（48 项）。
- **实机验证（Windows 11 专业版 build 26300 x64，真实 `explorer.exe`）**：
  - 复现了旧版 `ExplorerTAP.dll` 残留（`%TEMP%\TranslucentTB\ExplorerTAP.dll`，2025-04-23，550256 字节）时内置 `TranslucentTB.exe` 弹出模态“需要重启资源管理器”框并以退出码 1 退出、任务栏保持不透明的现象；
  - 重启资源管理器后，渲染组件成功运行（资源管理器加载新版 `ExplorerTAP.dll`，TAP API v4），任务栏恢复透明（`docs/screenshots/taskbar-transparent.png`）；1.0.2 的启动前检测、一键修复（重启资源管理器并自动重连）与手动重启后约 1 秒内自动重试接管均通过实机验证；
  - 验证深色 / 浅色 / 跟随系统切换（本机系统为深色，`AppsUseLightTheme=0`）、DWM 深色标题栏、五页导航与滚动，并截取 `docs/screenshots/` 中的实机界面图。

### 已知问题

- 尚未实机验证：Windows 10 x64 经典任务栏兼容路径（以及与 ExplorerPatcher、RoundedTB 的组合）；Explorer 多屏实际显隐；注销后重新登录的真实开机启动项与系统弹窗；物理屏幕高 DPI；以及本次未逐一覆盖的其余外观材质细节。
- 性能数字来自单台本机基准，不代表所有机器；`--bench` 的界面部分使用 `FakeBridge` 测试替身，且该命令会真实驱动本机任务栏逻辑，仅供开发者使用。
- 不提供 ARM64 或 32 位原生构建。
- 旧外观组件残留导致的不透明在 1.0.2 中已可程序内检测并一键修复；若修复失败或未出现按钮，请按 `docs/故障排查.md` 手动重启资源管理器 / 电脑或检查运行库、原版冲突与安全软件后反馈。

## [1.0.1] — 开源基线（历史）

> 以下为 1.0.1 当时交付的内容，保留作历史记录；其中所述问题与限制以 1.0.1 为准，部分已在 1.0.2 中改进。

首次开源基线版本（1.0.0 未单独公开发布；从旧版升级请先完全退出旧版）。发布日期以 Release 上的正式说明为准。

### 新增

- **统一入口**：单一 `TaskbarFlow.exe` 同时提供智能显隐与任务栏外观；单实例运行，再次启动只唤出已有的控制中心；关闭窗口仅收起到后台。
- **控制中心**：简体中文 WinForms 界面，包含概览、智能显隐、外观场景、窗口规则、设置与诊断五个页面；托盘图标单击打开、双击在「始终显示」与「系统自动隐藏」之间切换，右键菜单可打开、切换或退出。
- **智能显隐**：参考 SmartTaskbar 1.4.5 的设计，以独立实现提供「跟随 Windows / 智能避让 / 始终显示 / 系统自动隐藏」四种方式；支持主次任务栏、四边停靠与负坐标多屏；鼠标悬停不收起、系统面板优先显示；「减少反复弹出」保留遮挡任务栏的大窗口；退出策略可选恢复启动前设置、退出时显示或保留当前状态。
- **自适应兼容模式**：当 Explorer 拒绝或超时未响应私有显隐消息时，自动回退为直接切换 Windows 自动隐藏开关，也可手动启用。
- **7 个场景的任务栏外观**：桌面、普通窗口、最大化窗口、开始菜单、搜索面板、任务视图、节电模式；五种材质（系统默认、不透明、透明、模糊、亚克力）、RGBA 颜色与不透明度、模糊半径、任务栏上缘细线、显示桌面按钮；支持「预览 5 秒」而不改写已保存场景。
- **窗口规则**：普通窗口规则与最大化窗口规则支持按进程文件名、窗口类名、窗口标题匹配，可为激活与未激活状态分别设置外观；另提供只影响外观的忽略窗口列表。
- **设置迁移与高级工具**：导出 / 导入 TaskbarFlow 备份；导入原版 TranslucentTB 的 `settings.json`（支持 JSONC 注释与尾随逗号，只迁移外观）；高级 JSON 编辑与校验；临时会话不写入配置；恢复默认设置；组件日志级别、打开最新日志、保存状态快照、重置动态状态、重建组件与缓存。
- **内置原生渲染组件**：面向 Windows 11（build ≥ 22000）内置 TranslucentTB 2026.4 官方 portable-x64 的 8 个未修改资源，以嵌入资源随 EXE 分发，按 SHA-256 校验释放到 `%LOCALAPPDATA%\TaskbarFlow\renderer-2026.4-x64` 并以受 Job Object 约束的受控子进程运行；损坏的缓存会自动修复。
- **Windows 10 兼容路径**：build 低于 22000 时使用主进程内的经典任务栏渲染（`Classic.cs`），不依赖 Win11 专用渲染资源与 WinUI 2 运行库。
- **离线运行库入口**：随包附带三个未经修改的微软 x64 框架包（`Runtime/`），缺失时给出明确提示，由用户按说明自行安装，程序不自动安装任何包。
- **可复现的离线构建与自检**：`Build.cmd` + `build.rsp` 调用系统自带的 64 位 .NET Framework 4.x `csc.exe`（C# 5、x64）离线编译；提供 `--self-test`（当时为 41 项核心断言）、`--ui-self-test`（当时为 59 项界面自检断言，含核心断言）与只读的 `--diagnose`。
- **开源材料**：以 GPL-3.0 发布主程序及源代码，随附完整许可与第三方归属、TranslucentTB 2026.4 上游完整源码包、主程序源码包、验证边界说明与自检记录。界面预览（1.0.1 旧界面）留存为 `docs/screenshots/legacy-1.0.1.png`。

### 已知问题（1.0.1 当时）

- 若资源管理器中已注入旧版 `ExplorerTAP.dll` / `ExplorerHooks.dll`（旧版 TranslucentTB 或旧版 TaskbarFlow 的残留），内置外观组件启动后会以退出码 1 退出，任务栏保持不透明。1.0.1 没有程序内检测与一键修复，需手动重启 Windows 资源管理器或重启电脑清除（该问题已在 1.0.2 中提供程序内检测与「修复透明（重启资源管理器）」一键修复，详见本文件上方 1.0.2 条目）。
- 1.0.1 的界面自检在隔离图形会话中以模拟系统边界完成（当时为 41 项核心断言 / 59 项界面断言）；真实 Windows 11 实机上的原生任务栏材质、多屏显隐、登录后开机项与系统弹窗、物理屏幕高 DPI 尚未验证。
