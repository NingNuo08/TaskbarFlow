# TaskbarFlow

**Windows 11 x64 任务栏控制中心**：把智能显隐与任务栏外观收进同一个托盘程序。

当前版本：**1.0.3**（2026-12-26） ｜ 平台：**Windows 11 x64** ｜ 许可证：**GPL-3.0**

简体中文 ｜ [English](README.en.md)

TaskbarFlow 让任务栏在挡住窗口时让出空间、在需要时保持克制，并可针对桌面、普通窗口、最大化窗口和系统面板分别指定材质、颜色与透明度。整个工具只有一个 `TaskbarFlow.exe`、一个控制中心、一个托盘图标和一套用户偏好。

**1.0.3 更新要点**：新增可随时切换的简体中文 / English 界面与 `language` 偏好；透明修复改为后台异步执行，并加入启动看门狗与退出码 1 的修复按钮兜底；完成深色模式收尾（主题化托盘菜单、自绘消息对话框、自绘 HSV 取色器与主题就地换肤）；把 150 ms 显隐轮询移出 UI 线程；新增键盘滚动、按系统 DPI 缩放的自绘度量与 MSAA 可访问性角色；引入单一版本源、GitHub Actions 构建工作流以及 `--shots` / `--soak` 开发命令。

## 界面预览

![TaskbarFlow 1.0.3 控制中心「概览」页（简体中文 · 浅色主题）](docs/screenshots/overview-light.png)

> 1.0.3 的控制中心：iOS 风格圆角卡片、胶囊按钮与开关，浅色 / 深色两套配色，简体中文 / English 两种界面语言。除特别说明外，界面截图由程序自身的 `--shots` 离屏渲染导出（100% DPI）；[taskbar-transparent.png](docs/screenshots/taskbar-transparent.png) 为 1.0.3 实机运行时的透明任务栏截图。

**简体中文界面（浅色 / 深色）**

| 概览 · 深色 | 外观场景 · 浅色 |
| --- | --- |
| <img src="docs/screenshots/overview-dark.png" alt="控制中心概览页（深色主题）" width="440"> | <img src="docs/screenshots/appearance-light.png" alt="控制中心外观场景页（浅色主题）" width="440"> |
| **外观场景 · 深色** | **窗口规则 · 浅色** |
| <img src="docs/screenshots/appearance-dark.png" alt="控制中心外观场景页（深色主题）" width="440"> | <img src="docs/screenshots/rules-light.png" alt="控制中心窗口规则页（浅色主题）" width="440"> |
| **窗口规则 · 深色** | **设置与诊断 · 浅色（语言与外观卡片）** |
| <img src="docs/screenshots/rules-dark.png" alt="控制中心窗口规则页（深色主题）" width="440"> | <img src="docs/screenshots/settings-light.png" alt="控制中心设置与诊断页（浅色主题）" width="440"> |
| **设置与诊断 · 深色** | **恢复透明后的 Windows 11 任务栏（实机）** |
| <img src="docs/screenshots/settings-dark.png" alt="控制中心设置与诊断页（深色主题）" width="440"> | <img src="docs/screenshots/taskbar-transparent.png" alt="恢复透明后的 Windows 11 任务栏，壁纸透出任务栏" width="440"> |

**English 界面（深色主题）**

| Overview | Settings |
| --- | --- |
| <img src="docs/screenshots/overview-en-dark.png" alt="TaskbarFlow control center Overview page in English, dark theme" width="440"> | <img src="docs/screenshots/settings-en-dark.png" alt="TaskbarFlow control center Settings page in English, dark theme" width="440"> |
| **Appearance** | **Rules** |
| <img src="docs/screenshots/appearance-en-dark.png" alt="TaskbarFlow Appearance page in English, dark theme" width="440"> | <img src="docs/screenshots/rules-en-dark.png" alt="TaskbarFlow Rules page in English, dark theme" width="440"> |

**自绘对话框与控件（深色主题）**

| 规则编辑器（简体中文） | Rule editor (English) |
| --- | --- |
| <img src="docs/screenshots/ruledialog-dark.png" alt="窗口外观规则编辑器（深色主题）" width="360"> | <img src="docs/screenshots/ruledialog-en-dark.png" alt="Window appearance rule editor in English, dark theme" width="360"> |
| **自绘 HSV 取色器** | **自绘消息对话框（English）** |
| <img src="docs/screenshots/colorpicker-dark.png" alt="自绘 HSV 取色器，色相/饱和度/明度滑杆与 Hex 输入" width="340"> | <img src="docs/screenshots/messagedialog-en-dark.png" alt="自绘消息对话框，带 OK / Cancel 胶囊按钮" width="360"> |

> 1.0.1 的旧界面保留为历史截图：[docs/screenshots/legacy-1.0.1.png](docs/screenshots/legacy-1.0.1.png)。

## 目录

- [功能特性](#功能特性)
- [性能与流畅度](#性能与流畅度)
- [系统要求](#系统要求)
- [快速开始](#快速开始)
- [从源码构建](#从源码构建)
- [目录结构](#目录结构)
- [工作原理与架构](#工作原理与架构)
- [故障排查（摘要）](#故障排查摘要)
- [隐私与安全](#隐私与安全)
- [已知限制与验证边界](#已知限制与验证边界)
- [许可证与第三方归属](#许可证与第三方归属)
- [参与贡献](#参与贡献)

## 功能特性

### 智能显隐

显隐逻辑参考 SmartTaskbar 1.4.5 的设计，由 TaskbarFlow 用自己的 C# 代码重写；**没有捆绑，也不会启动原 `SmartTaskbar.exe`**。

- **四种显隐方式**（界面中文 / English）：跟随 Windows（Follow Windows）、智能避让（Smart auto-hide，默认）、始终显示（Always show）、系统自动隐藏（System auto-hide）。
  - **跟随 Windows**：完全交还 Windows 管理，不接管。
  - **智能避让**：前台窗口与任务栏区域相交时收起任务栏，桌面露出或遮挡解除时展开。
  - **始终显示**：保持任务栏显示。
  - **系统自动隐藏**：保持任务栏收起。
- **判断细节**
  - 鼠标指针停在任务栏上时不强制收起。
  - 桌面、开始菜单、搜索、任务视图、通知区域与缩略图等系统界面优先显示，不会被相交的窗口压下去。
  - 支持主任务栏与次任务栏、四边停靠（上/下/左/右）以及带负坐标的多屏布局；每块屏幕默认根据自己屏幕上的前景窗口独立判断，其他屏幕的窗口不会让本条任务栏收起。
  - 只有边缘相接不算重叠；没有有效前景窗口时保持现状，不来回抖动。
- **减少反复弹出（Reduce pop-up flicker，默认开启）**：记住最近遮挡任务栏的大窗口；切到不遮挡的小窗口时不急着弹出，直到大窗口关闭、最小化或移开。
- **兼容模式（Compatibility mode）**：直接切换 Windows 自己的自动隐藏开关，由系统统一联动所有屏幕，切换时窗口工作区可能重排。Explorer 拒绝或未及时响应私有显隐消息（约 2.3 秒超时）时，程序会自动回退到该模式；也可在「智能显隐 / Visibility」页手动启用。
- **退出策略（Exit policy）**：恢复启动前设置（默认，Restore previous setting）、退出时显示任务栏（Show taskbar on exit）、保留当前显隐方式（Keep current state）。接管前的自动隐藏状态会记在本地 `visibility-session.json`，异常退出后重新打开可尝试恢复。
- **Windows 菜单动画开关**：对应原项目的系统菜单动画开关。它是系统全局设置，会影响所有系统菜单；程序启动时不会主动改动，只有你手动切换时才写入。
- **后台轮询（1.0.3）**：约 150 ms 的显隐轮询在独立后台线程 `TaskbarFlow visibility poll` 中执行，不再占用 UI 线程；`Bar.Scan` 约 1.2 秒一次，任务栏句柄失效或找不到任务栏时会让下一次 tick 立即重扫。详见[工作原理](#工作原理与架构)。

### 7 个场景的任务栏外观

外观按场景分别配置，优先级为：

**节电模式 ＞ 任务视图 ＞ 开始菜单 ＞ 搜索面板 ＞ 最大化窗口 ＞ 普通窗口 ＞ 桌面**

（界面中文 / English：节电模式 Battery saver、任务视图 Task view、开始菜单 Start menu、搜索面板 Search、最大化窗口 Maximized window、普通窗口 Normal window、桌面 Desktop。）

- **七个场景**：桌面、普通窗口、最大化窗口、开始菜单、搜索面板、任务视图、节电模式。每个场景可单独启用或停用（桌面作为兜底场景）；普通窗口与最大化窗口还可以叠加窗口规则。
- **五种材质**：系统默认、不透明、透明、模糊、亚克力（System default / Opaque / Clear / Blur / Acrylic）。不同 Windows 版本与任务栏上的实际表现可能不同；“系统默认”不着色。
- **颜色与不透明度**：颜色格式为 `#RRGGBBAA`，最后两位是不透明度（`00` 全透明、`FF` 实色）。可用 1.0.3 的自绘取色器选色、直接输入色值，或用滑条拖动不透明度。
- **自绘 HSV 取色器（1.0.3）**：替代系统原生取色对话框，随浅色 / 深色主题绘制。提供色相、饱和度、明度三组滑杆与数值步进器、实时颜色预览、Hex 输入与「应用色值」；只支持滑杆 + Hex，不包含滴管取色。
- **模糊半径**：模糊、亚克力材质可调，范围 0–750；其余材质下禁用。
- **分场景开关**：任务栏上缘细线（Windows 11）、显示桌面按钮（经典任务栏）。
- **预览 5 秒**：把选中场景的样式临时套到任务栏上，5 秒后自动回到实际场景，或点「结束预览」提前结束；预览不会改写已保存的场景与优先级。
- **配置与迁移**
  - 导出 / 导入 TaskbarFlow 备份（含显隐、界面主题、界面语言、场景与规则；不迁移 Windows 开机启动项）。
  - 导入原版 TranslucentTB 的 `settings.json`：支持 JSONC 注释与尾随逗号，只迁移外观，已保存的显隐设置、界面主题与语言保持不变。
  - 高级 JSON 编辑与校验：无效配置不会覆盖现有设置。
  - 「本次会话临时修改，不写入个人配置」：适合临时试效果；关闭该选项时会提交当前修改。
  - 恢复默认设置。
- **日志与诊断**：组件日志级别（跟踪 / 调试 / 信息 / 警告 / 错误 / 严重 / 关闭）、打开最新日志、保存状态快照、重置动态状态、重建组件与缓存、打开本地数据目录。

### 任务栏透明修复、异步执行与启动看门狗（1.0.2 起，1.0.3 增强）

- **问题原因**：如果资源管理器里已经驻留了旧版 `ExplorerTAP.dll` / `ExplorerHooks.dll`（常见来源是旧版 TranslucentTB 或旧版 TaskbarFlow 的残留注入），新版内置外观组件无法接管任务栏，任务栏保持不透明。
- **启动前检测（1.0.2 起）**：启动外观组件前，按文件 SHA-256 比较资源管理器进程已加载的 `ExplorerTAP.dll`、`ExplorerHooks.dll` 与程序内置资源。发现旧版残留时不启动组件，直接显示「**需要重启资源管理器**」，并在「概览 → 外观服务」与「设置与诊断 → 运行诊断」显示「**修复透明（重启资源管理器）**」按钮（English：`Explorer restart required` / `Fix transparency (restart Explorer)`）。
- **异步一键修复（1.0.3）**：点击按钮并在自绘确认对话框中选择确认后，程序在后台线程 `TaskbarFlow repair` 中重启 Windows 资源管理器并自动重连外观组件，**不再阻塞 UI 线程**（1.0.2 的同步修复最长可让窗口无响应约 12 秒）。修复期间面板暂时禁用并显示等待光标与「正在重启 Windows 资源管理器，请稍候…」提示，避免重复点击或其他操作干扰；完成后恢复并提示结果。任务栏与桌面会短暂消失后恢复，**已打开的文件资源管理器窗口会关闭**，其他程序不受影响。成功后外观服务应显示「原生外观运行中」，任务栏恢复透明或所选材质。
- **启动看门狗（1.0.3）**：外观组件启动后，如果 2.5 秒内出现上游模态对话框（`#32770`），或 15 秒内仍未出现 `TrayWindow`，程序会结束该子进程，分别显示「**外观组件被对话框阻塞**」或「**外观组件启动超时**」，并显示修复按钮，不再一直停在「组件启动中」。
- **退出码 1 的按钮兜底（1.0.3）**：即使没有预检到旧 `ExplorerTAP.dll` / `ExplorerHooks.dll`，只要外观组件以退出码 1 退出，程序也会标记需要修复（`RepairSuggested`）并显示「修复透明（重启资源管理器）」按钮，同时提示检查旧组件残留或运行库。
- **手动重启也能自动恢复**：当状态为「需要重启资源管理器」时，如果你自行在任务管理器重启了 Windows 资源管理器（或重启电脑），程序会在约 1 秒内自动检测并重试接管，无需再点按钮。
- **实机验证范围**：旧组件残留导致的不透明与一行修复路径已在 Windows 11 专业版 build 26300 x64、真实 `explorer.exe` 上于 1.0.2 复现并验证；1.0.3 实机运行验证了最终构建渲染组件常驻与任务栏透明。1.0.3 **没有**在实机上重新触发旧 TAP 冲突；其修复逻辑只是改为异步执行并新增看门狗 / 按钮兜底，相关状态机由自检（模拟边界）覆盖。详见[已知限制与验证边界](#已知限制与验证边界)与 [docs/故障排查.md](docs/故障排查.md)。

### 窗口规则

- 三张规则表：**普通窗口规则**、**最大化窗口规则**、**忽略的窗口**（Normal window rules / Maximized window rules / Ignored windows）。
- **匹配方式**
  - 进程文件名（Process name）：填写带 `.exe` 的文件名，忽略大小写。
  - 窗口类名（Window class）：精确匹配。
  - 窗口标题（Window title）：包含指定片段即匹配。
- 同一个窗口命中多条时，按 **窗口类名 → 进程文件名 → 窗口标题** 的顺序取第一条。
- 每条外观规则可单独设置材质、颜色、不透明度、模糊半径、上缘线、显示桌面按钮，并可在「窗口未激活时 / Inactive」页签启用另一套样式。
- 忽略的窗口只影响外观场景，不会让智能显隐失效。
- 规则需要开启对应的外观场景才会生效。

### 控制中心与系统托盘

- **单实例**：再次双击 `TaskbarFlow.exe` 只会打开已有控制中心，不会启动第二份，即使托盘图标已隐藏。
- **关闭不等于退出**：关闭窗口只是收起；请用「概览 → 退出应用」（Overview → Quit）或托盘右键菜单「退出 TaskbarFlow」完全退出。
- **托盘图标**
  - 单击：打开控制中心。
  - 双击：在「始终显示」与「系统自动隐藏」之间切换。
  - 右键菜单（1.0.3 起随主题与语言）：打开控制中心 / Open control center、切换显示 / 自动隐藏 / Toggle show / auto-hide、退出 TaskbarFlow / Quit TaskbarFlow。
  - 可在「设置与诊断」中隐藏托盘图标；隐藏后再次双击 `TaskbarFlow.exe` 即可找回控制中心。
- **五个页面**：概览、智能显隐、外观场景、窗口规则、设置与诊断（Overview / Visibility / Appearance / Rules / Settings）。界面语言可选，见下。
- **登录自启动（可选，默认关闭）**：勾选「登录 Windows 时自动启动（后台）」后，仅写入当前用户的启动项，不需要管理员权限；取消勾选即关闭。以 `--tray` 登录启动时不会预热尚未打开的隐藏页面，首次打开控制中心才开始预热。

### 语言与 English 界面（1.0.3 新增）

- **三种界面语言**：跟随系统（默认，Follow system）、简体中文、English。位置在「设置与诊断 → 语言（Language）」——页面第一张卡片。
- **跟随系统的规则**：按当前 Windows 用户界面语言判断——界面语言为中文时使用简体中文，否则使用 English；这是启动或切换选项时的判断。旧版配置或备份没有 `language` 字段时也按「跟随系统」读取。无论系统语言如何，都可在界面中随时固定为「简体中文」或「English」。
- **即时生效并保存**：切换后导航、页面标题与全部卡片 / 按钮 / 说明、状态下发现、外观组件状态与详情、缺少运行库 / 修复提示、托盘菜单与提示、消息对话框、取色器、规则编辑器、高级 JSON 对话框、错误 / 确认通知、各选项名称（场景、材质、显隐方式、退出策略、过滤方式、日志级别、主题、语言）立即切换，并写入 `settings.json`；不需要重启程序。
- **English 界面**：主窗口标题为 `TaskbarFlow · Taskbar Control Center`，导航为 Overview / Visibility / Appearance / Rules / Settings；上方的 English 截图展示了该界面。英文说明见 [README.en.md](README.en.md)。
- **保存与兼容**：`language` 保存在 `settings.json` 顶层，取值 `"system"`、`"zh"` 或 `"en"`；无效值会被拒绝导入。命令 `--diagnose` 的报告保持英文技术格式（不随界面语言变化），状态快照的字段名也保持英文，但其中运行状态等文本随当前界面语言显示。
- **开发者接口**：界面文本通过 `L.S("中文","English")` / `L.F(...)` 提供；新增用户可见文本必须同时给出中英文（见 [CONTRIBUTING.md](CONTRIBUTING.md)）。

### 深色模式、自绘对话框与 iOS 风格界面（1.0.2 起，1.0.3 收尾）

- **iOS 风格界面**：圆角卡片、胶囊按钮、iOS 风格开关（开启为绿色），侧栏当前页面为蓝色选中胶囊；下拉选择框、不透明度滑杆、数字步进器、滚动条、列表表头与侧栏导航项全部自绘并启用双缓冲，避免深色模式下出现原生白边、白色滚动条或白色列表表头；字体按字号 / 字重复用（字体缓存），颜色统一取自主题调色板。
- **三种主题**：跟随系统（默认，Follow system）、浅色（Light）、深色（Dark）。在「设置与诊断 → 外观 → 主题」选择，或用侧栏底部「切换深色 / 浅色 / Toggle dark / light」快捷按钮在明确的浅色与深色间切换。
- **跟随系统**：按 Windows 的“应用”深浅色设置（当前用户 `AppsUseLightTheme`）决定界面配色；运行期间系统切换深浅色时，程序会自动跟随（约每 2 秒检查一次）。
- **深色标题栏**：深色主题下，控制中心主窗口、窗口规则对话框与高级配置 JSON 对话框的标题栏使用 DWM 深色标题栏。
- **1.0.3 深色收尾**
  - **托盘右键菜单主题化**：用自定义 `ThemeMenuColors` 随浅色 / 深色主题绘制，不再弹出亮色系统菜单。
  - **自绘消息对话框**：所有确认 / 提示对话框由 `MessageDialog` 以当前主题绘制（胶囊 OK / Cancel 按钮）；启动阶段的致命错误提示也使用它（仅当主题对话框自身无法创建时才退回系统 MessageBox）。
  - **自绘 HSV 取色器**：`ColorPickerDialog` 取代原生 `ColorDialog`，随主题显示色相 / 饱和度 / 明度、实时预览与 Hex 输入。
  - **主题就地换肤**：主题切换不再销毁并重建页面，而是遍历已缓存页面更新背景与语义颜色（`Tag` 角色）并重绘，控件引用不变（自检有断言）。基准中主题切换由 164.68 ms/次降至 23.44 ms/次。
  - **隐藏时延迟应用**：窗口隐藏时切换主题只标记为待应用，下次打开再换肤；`--tray` 登录启动不预热隐藏页面。
- **只影响控制中心**：主题改变的是控制中心界面；任务栏本身的材质与颜色仍在「外观场景」中设置。
- **保存与兼容**：主题保存在 `settings.json` 的 `"theme": "system" | "light" | "dark"` 字段；1.0.1 的旧备份或缺少 `theme` 的字段按「跟随系统」读取；无效主题值会被拒绝导入。
- **已知外观边界**：Windows 原生的打开 / 保存 / 导入 / 导出 / 快照文件选择框来自系统对话框（`OpenFileDialog` / `SaveFileDialog`），跟随**系统**的深浅色外观，不会被本程序强制变暗或主题化；这是有意保留的系统原生行为，也是已知的界面不一致点。

### 键盘滚动、DPI 缩放与可访问性（1.0.3 新增）

- **键盘滚动**
  - 焦点在主视图时，`PageUp` / `PageDown` / `Home` / `End` 滚动页面；当焦点在 `TextBox` 等文本输入框时不拦截这些按键。
  - 滚轮与自绘滚动条拖动可正常使用；自定义下拉框（`SelectBox`）支持方向键、空格、回车与首字母跳转；下拉框与步进器会处理滚轮事件，避免同时滚动页面。
- **按系统 DPI 缩放**
  - 主窗口与全部对话框改为 `AutoScaleMode.None`；启动时 `Ui.InitDpi()` 按系统 DPI 计算 `Ui.Scale`，所有自绘度量、卡片 / 按钮 / 开关 / 下拉 / 滑杆 / 步进器 / 滚动条 / 列表列宽 / 内边距 / 图标等通过 `Ui.S()` / `Ui.SF()` 缩放；字体保持 point 字号，随 DPI 渲染。
  - 自检验证 `Ui.S` 的缩放换算（如 `Scale=2` 时 10→20）；**100% 布局已复核**。**物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换尚未实机验证**，请勿理解为已经过实机高 DPI 认证。
- **可访问性（MSAA）**
  - 自绘控件提供无障碍对象与角色：`PillButton` / `NavButton` → `ButtonAccessible`（PushButton、DefaultAction、`DoDefaultAction` 执行点击）；`SwitchBox` → `SwitchAccessible`（CheckButton、Checked 状态、默认动作切换）；下拉框 → ComboBox；滑杆 → Slider；步进器 → SpinButton；滚动条 → ScrollBar；`IosListView` 使用原生 List。
  - 焦点视觉：胶囊按钮、导航按钮、开关、下拉框、滑杆、步进器获得焦点时绘制高亮描边。
  - 自检覆盖：模拟开关的默认无障碍动作可切换、下拉框角色与选中项、Slider / Stepper / ScrollBar 的角色。
  - **边界**：未使用屏幕阅读器 / Narrator 做端到端人工验收；UIA 高级模式（例如滑杆的 RangeValue）未逐一验证；自绘取色器只支持滑杆 + Hex，不含滴管。

## 性能与流畅度

1.0.2 通过页面缓存、后台预热、轻量自绘布局、状态差量更新与滑杆节流，把切页从“每次重建整页”降到个位数毫秒。1.0.3 进一步把 150 ms 显隐轮询移出 UI 线程、把主题切换改为就地换肤，并新增滚动 / 主题切换基准和短时浸泡检查。以下数字均为开发者在单台本机测得的均值，仅用于说明量级与回归对比，**不代表所有机器**；复现方式见 [CONTRIBUTING.md](CONTRIBUTING.md) 的 `--bench`。

### 1.0.3 做了什么

- **轮询移出 UI 线程**：约 150 ms 的 `WindowsBridge.Tick` 在独立后台线程 `TaskbarFlow visibility poll` 中执行；`Host` 以 `lock(sync)` 保护 `Tick` / `Configure` / `Preview` / `Stop` / 异步修复等共享状态。UI 定时器只处理激活事件、预览超时、系统主题检查、状态刷新与错误提示，用户拖动、滚动、点按不再和显隐轮询争用 UI 线程。`Bar.Scan` 保持约 1.2 秒一次，任务栏句柄失效或找不到任务栏时 `forceScan` 让下一 tick 立即重扫。
- **主题就地换肤**：浅色 / 深色切换时遍历所有已缓存页面，更新 `StackPanel` 背景与 `Label` 语义颜色后重绘，不再销毁并重建整页控件（自检断言主题切换复用缓存控件）。同一 1.0.3 代码下，主题切换基准由 164.68 ms/次降至 23.44 ms/次。
- **页面缓存与后台预热（延续 1.0.2）**：五个页面首次访问时构建一次，之后通过显示 / 隐藏切换；主窗口显示后按约 140 ms 间隔在后台预热其余页面，首次打开页面通常已命中缓存。`--tray` 登录启动不预热隐藏页面，首次打开控制中心才开始预热。
- **自绘控件与主题化对话框**：圆角卡片、胶囊按钮、开关、下拉、滑杆、步进器、滚动条、列表与托盘菜单自绘并双缓冲；消息对话框、取色器、规则编辑器随主题 / 语言绘制并保留可访问性角色；字体按字号 / 字重复用，颜色统一取自主题调色板。
- **滑杆节流与状态差量更新（延续 1.0.2）**：拖动不透明度滑杆时合并写配置与通知渲染器到约 14 次/秒（70 ms 窗口），松手提交最终值；`RefreshStatus` 只更新文本发生变化的标签，状态标签固定高度，修复按钮仅在可见性变化时切换。
- **滚动**：设置页 200 步滚动基准中，纯布局移动 1.361 ms/步；一步滚动 + 重绘 + `DoEvents` 18.587 ms/次；支持键盘、滚轮与自绘滚动条拖动。

### 切页耗时（毫秒 / 次）

| 页面 | 1.0.1：每次切页销毁并重建整页 | 1.0.2：命中页面缓存后切换 | 1.0.3：命中页面缓存后切换 |
| --- | ---: | ---: | ---: |
| 概览 Overview | 349.7 | 4.539 | 6.393 |
| 智能显隐 Visibility | 216.1 | 3.734 | 6.797 |
| 外观场景 Appearance | 1093.8 | 5.202 | 6.645 |
| 窗口规则 Rules | 176.4 | 3.233 | 4.353 |
| 设置与诊断 Settings | 932.4 | 5.341 | 6.630 |

- 1.0.2 / 1.0.3 为 5 次预热后 10 次真实切换的均值（每次从别的页面切过来）；1.0.1 为其“每次重建整页”模式下的均值。1.0.3 的对应数据来自 `docs/性能基准-1.0.3.txt`，1.0.2 的最终数据来自 `docs/性能基准-1.0.2.txt`，1.0.1 基线来自 `docs/性能基准-1.0.1.txt`。
- 冷构建一页（基准进程禁用后台预热，`Navigate + DoEvents`，毫秒）：

  | 页面 | 1.0.1（约） | 1.0.2 | 1.0.3 |
  | --- | ---: | ---: | ---: |
  | 智能显隐 Visibility | 235.6 | 44.85 | 84.62 |
  | 外观场景 Appearance | 1017.4 | 82.47 | 129.40 |
  | 窗口规则 Rules | 208.0 | 56.03 | 78.56 |
  | 设置与诊断 Settings | 900.9 | 84.50 | 167.28 |

  正常运行时窗口显示后即后台预热各页，首次点击通常已命中缓存；冷构建数字主要说明构建成本，但仍远低于 1.0.1 的整页重建耗时。
- 其他交互指标：

  | 指标 | 1.0.2 | 1.0.3 |
  | --- | ---: | ---: |
  | 概览 ↔ 智能显隐交替 + 重绘 + `DoEvents` | 15.375 ms/次 | 19.725 ms/次 |
  | `RefreshStatus` 状态刷新 | 0.0074 ms/次 | 0.0082 ms/次 |
  | `WindowsBridge.Tick`（智能模式、外观关闭） | 0.211 ms/次 | 0.365 ms/次 |
  | `Bar.Scan` | 0.534 ms/次 | 0.866 ms/次 |

  （1.0.1 的 `WindowsBridge.Tick` / `Bar.Scan` 基线为 0.247 / 0.529 ms/次。）1.0.3 另测得：设置页滚动仅布局移动 1.361 ms/步；滚动一步 + 重绘 + `DoEvents` 18.587 ms/次；主题切换（`SetTheme` + 重绘）23.44 ms/次（10 次均值）。

- **如何解读**：1.0.3 的切页 / 冷构建数值比 1.0.2 最终版高（例如概览 4.539→6.393 ms），来自 1.0.3 新增语言卡片、主题化控件与对话框等改造以及测试时的机器负载；它们仍比 1.0.1 的整页重建低一到两个数量级，并可在同一机器上用 `--bench` 复现。跨版本比较请以同一份基准报告与同一环境为准，不要把这些数字当成所有设备的承诺。
- **测试环境**：本机 Windows 11 专业版 build 26300、12 逻辑核、CLR 4.0.30319.42000。界面基准使用 `FakeBridge` 测试替身；`WindowsBridge.Tick` 与 `Bar.Scan` 为真实桥接测量。完整原始输出见 [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt)、[docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) 与 [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt)。

### 短时浸泡（1.0.3）

- 开发者命令 `TaskbarFlow.exe --soak <报告.txt>` 使用 `FakeBridge` 在测试宿主中连续执行 **40 轮**：每轮切换一次主题（共 40 次主题切换）并遍历五个页面（共 200 次页面导航），前后比较句柄与内存。
- 本机结果（[docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt)）：GDI 句柄 **55 → 55（Δ 0）**；USER 句柄 **191 → 190（Δ −1）**；工作集 **45.9 → 51.6 MB**。
- 这是短时回归检查：未见 GDI / USER 句柄增长，工作集上升约 5.7 MB；**40 轮 / 200 次切换不构成长期无泄漏保证**，也没有覆盖真实渲染器、高 DPI 或长时间运行。

## 系统要求

| 项目 | 要求 |
| --- | --- |
| 操作系统 | Windows 11 x64（本版本的目标平台）。Windows 10 x64 另有内置的经典任务栏兼容路径，但未列入已验证范围，见[已知限制](#已知限制与验证边界)。 |
| 运行时 | Windows 11 自带的 .NET Framework 4.8（4.8 / 4.8.1 均可）。无需另装 .NET 8、Python 或 Node。 |
| 处理器架构 | x64。不提供 ARM64 或 32 位原生构建。 |
| 权限 | 普通用户即可。程序清单为 `asInvoker`，不需要管理员权限。 |
| 网络 | 运行、构建都不需要联网（下载发布包本身除外）。 |
| 外观组件依赖（Windows 11） | Microsoft.VCLibs.140.00（≥ 14.0.33519.0，x64）、Microsoft.UI.Xaml.2.8（≥ 8.2501.31001.0，x64），以及 Microsoft.VCLibs.140.00.UWPDesktop（≥ 14.0.33728.0，x64）或系统里已有的 Microsoft x64 C++ 桌面运行库。很多电脑已装有其全部或部分；缺失时程序会明确指出，可按 `runtime/` 或发布包 `Runtime/` 内的说明离线安装。**只用智能显隐不需要这些框架。** |
| 源码构建（可选） | 64 位 .NET Framework 4.x 的 `csc.exe`（Windows 自带于 `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），Windows PowerShell（`Build.cmd` 用它运行 `sync-version.ps1`），或 Visual Studio / .NET Framework 4.x SDK 的 `csc`。 |
| 显示缩放 | 自绘度量已按系统 DPI 缩放，100% 布局已复核；物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换**尚未实机验证**。 |

## 快速开始

1. 将发布 ZIP 完整解压到一个准备长期保留的可写文件夹。不要从压缩包预览里直接运行。
2. 如果电脑上正在使用独立版 TranslucentTB 或 SmartTaskbar：先从它们各自的托盘菜单退出，并自行取消它们的开机自启动，避免两个程序同时接管。TaskbarFlow 不会卸载、结束或搬走其他程序。
3. 双击 `TaskbarFlow.exe`。首次运行会在 `%LOCALAPPDATA%\TaskbarFlow` 准备个人设置和私有外观组件。默认开启「智能避让」，登录自启动默认关闭，界面语言与主题默认「跟随系统」。
4. 在「概览 / Overview」分别确认显隐与外观服务状态，再按需进入各页调整。若首次没有透明效果，请看[故障排查（摘要）](#故障排查摘要)。
5. 界面语言可在「设置与诊断 → 语言」中切换；深浅色主题可在「设置与诊断 → 外观」或侧栏底部「切换深色 / 浅色」调整。
6. 不用时从「概览 → 退出应用」退出：程序会按退出策略恢复任务栏状态并回收外观子进程。

### 从旧版本（1.0.2 及更早）更新

1. 先在旧版控制中心点「概览 → 退出应用」，等待旧的 TaskbarFlow 及其私有外观组件退出。**不要同时运行两个版本。**
2. 把新 ZIP 解压到新文件夹，或在退出旧版后覆盖原文件夹中的对应文件（不要在程序运行时覆盖 EXE）。直接双击新版 `TaskbarFlow.exe`；标题与侧栏版本应显示 **1.0.3**。如果看到的仍是旧界面，说明旧版还在运行，请完全退出旧版后重试。
3. 本地配置无需清空：1.0.3 沿用旧版的显隐、材质、规则、界面主题与渲染组件缓存。新增的界面语言在旧配置没有 `language` 字段时默认「跟随系统」：中文 Windows 显示简体中文，其它语言 Windows 显示英文，可随时在设置中改回；1.0.1 旧配置缺少 `theme` 时按「跟随系统」读取。
4. 若资源管理器中仍驻留旧版外观组件，程序会显示「需要重启资源管理器」；点击「修复透明（重启资源管理器）」并确认即可。1.0.3 的修复在后台执行，面板修复期间暂时不可操作，属正常现象；详见 [docs/故障排查.md](docs/故障排查.md)。
5. 如果你移动了整个文件夹，请在新位置重新勾选登录启动；放回原路径则原自启状态保持不变。

## 从源码构建

1.0.3 的源码位于仓库 `src/`；发布包内对应 `Source/TaskbarFlow-source.zip`（内容一致）。把源码解压到任意可写目录，在源码目录执行：

```bat
Build.cmd
```

`Build.cmd` 会先同步清单版本、再调用 Windows 自带的 64 位 C# 编译器。关键步骤等价于：

```bat
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0sync-version.ps1"
"%CSC%" -out:TaskbarFlow.exe @build.rsp
```

- **单一版本源（1.0.3）**：产品版本只在 `src/Version.cs` 中定义：

  ```csharp
  internal static class AppInfo {
      public const string Version="1.0.3";
      public const string FileVersion="1.0.3.0";
  }
  ```

  `Program.cs` 的 `[assembly:AssemblyVersion(...)]` / `[assembly:AssemblyFileVersion(...)]` 引用 `AppInfo.FileVersion`；侧栏版本、`--diagnose` 首行、状态快照头等均引用 `AppInfo.Version`。新增代码不要再硬编码版本号。
- **构建时自动同步清单并生成版本资源**：`sync-version.ps1` 从 `Version.cs` 读取 `AppInfo.FileVersion`，把 `Assets/TaskbarFlow.manifest` 的 `assemblyIdentity version` 改写为同一值；失败会中止构建。随后 `build.rsp` 使用 `-win32icon:Assets/TaskbarFlow.ico` 与 `-win32manifest:Assets/TaskbarFlow.manifest`，**不再使用预编译的 `TaskbarFlow.res`**（该文件自 1.0.3 起已删除）；程序集版本属性由 `csc` 生成 Win32 `VS_VERSION_INFO`，最终 EXE 的 `FileVersion` / `ProductVersion` 为 `1.0.3.0`。
- **`-out:TaskbarFlow.exe` 必须位于 `@build.rsp` 之前**：`build.rsp` 已列出源文件，`csc` 要求输出选项在源文件之前（1.0.2 修正，1.0.3 沿用）。
- 若系统精简掉了 .NET Framework 编译器，可改用 Visual Studio 或 .NET Framework 4.x SDK 的 `csc`，但在编译前必须先运行版本同步脚本，再执行 `csc -out:TaskbarFlow.exe @build.rsp`：

  ```bat
  powershell -NoProfile -ExecutionPolicy Bypass -File .\sync-version.ps1
  csc -out:TaskbarFlow.exe @build.rsp
  ```

- 构建全程本地离线：不联网、不调用包管理器、不需要还原依赖、不需要 Visual Studio、不改注册表、不安装任何软件；`sync-version.ps1` 只依赖 Windows 自带的 PowerShell。
- `build.rsp` 固定了 `-nologo`、`-target:winexe`、`-platform:x64`、`-optimize+`、**`-langversion:5`**（C# 5，不能使用字符串内插、`?.`、`nameof`、表达式体成员等更新语法）、Win32 图标与清单、图标资源、8 个嵌入的渲染资源，以及显式列出的全部源文件（含 `Version.cs`、`Bench.cs`）。**新增或删除 `.cs` 文件时必须同步修改 `build.rsp`。**
- 主程序已把 8 个原生外观资源嵌入 EXE，并在 `Assets.cs` 中内置 SHA-256 校验，所以**不必先编译原生后端**。只有需要重建上游原生渲染器时，才需要 `third_party/TranslucentTB-2026.4-source.zip`（发布包中为 `Source/TranslucentTB-2026.4-source.zip`）及相应的 Visual Studio、Windows SDK、vcpkg/NuGet 环境，按其上游开发流程操作。
- 重新编译出的 EXE 放在发布包的 `Runtime/` 旁，即可继续使用「打开离线运行库」入口。
- 构建后请检查 `VersionInfo.FileVersion` / `ProductVersion`、程序集版本与 manifest 身份都为 `1.0.3.0`；自检中也有对应断言，CI 会再次校验。

### 开发命令（不是用户功能）

以下命令由 `Bench.cs` 提供，编译进 EXE 供维护者复现文档数据，**不属于用户功能，也不属于发布验证命令**；详见 [CONTRIBUTING.md](CONTRIBUTING.md)。

- `TaskbarFlow.exe --bench [报告.txt]`：微基准（`WindowsBridge.Tick`、`Bar.Scan` 真实桥接；`FakeBridge` 界面基准，含冷构建、缓存切换、滚动、主题切换、状态刷新等）。其中真实桥接部分会驱动本机任务栏逻辑，测量期间可能临时接管自动隐藏并发送显隐消息，结束恢复；不要在演示或正在使用任务栏时运行。
- `TaskbarFlow.exe --shots [输出目录]`：离屏渲染文档截图（简体中文浅色 / 深色各页、English 深色各页、规则编辑器、HSV 取色器与示例消息框），使用测试替身，不触碰真实系统；默认输出到 `%TEMP%\TaskbarFlow-shots`。
- `TaskbarFlow.exe --soak [报告.txt]`：使用 `FakeBridge` 的短时句柄 / 工作集浸泡（40 轮主题切换与 200 次页面导航），默认报告为 `%TEMP%\TaskbarFlow-soak.txt`。

### 持续集成

仓库包含 GitHub Actions 工作流 [`.github/workflows/build.yml`](.github/workflows/build.yml)：

- 触发：推送到 `main`、`pull_request`、`workflow_dispatch`；权限仅 `contents: read`。
- 运行环境：`windows-latest`。步骤：检出 → `src\Build.cmd` 离线构建 → `--self-test`（66 项）→ `--ui-self-test`（95 项）→ 校验 `Version.cs` 中的 `FileVersion` 与 EXE 的 `FileVersion` / `ProductVersion`、清单 `assemblyIdentity version` 一致 → 无论成败上传测试报告 artifact（`TaskbarFlow-*.txt`）。
- 工作流是否通过以仓库 GitHub Actions 的实际运行记录为准；本地仍建议按 [CONTRIBUTING.md](CONTRIBUTING.md) 运行自检，涉及实机行为的改动需在真实 Windows 11 上验证。

## 目录结构

```text
TaskbarFlow/
├─ README.md                     # 简体中文说明
├─ README.en.md                  # English README
├─ LICENSE                       # GNU GPL v3.0 全文
├─ CONTRIBUTING.md
├─ CHANGELOG.md
├─ SECURITY.md                   # 安全问题私下报告方式与范围
├─ .gitignore
├─ .gitattributes
├─ .github/
│  ├─ workflows/build.yml        # GitHub Actions：构建、双自检、版本一致性、报告 artifact
│  ├─ ISSUE_TEMPLATE/            # bug_report.yml、feature_request.yml、config.yml
│  └─ PULL_REQUEST_TEMPLATE.md
├─ src/                          # 主程序源码（即发布包 Source/TaskbarFlow-source.zip 的内容）
│  ├─ Build.cmd                  # 调用 sync-version.ps1，再 csc -out:TaskbarFlow.exe @build.rsp
│  ├─ sync-version.ps1           # 把 manifest 的 assemblyIdentity version 同步为 AppInfo.FileVersion
│  ├─ build.rsp
│  ├─ Program.cs                 # 入口、--diagnose/--self-test/--ui-self-test/--bench/--shots/--soak 分发、
│  │                             #   单实例、Host 与托盘、主题化托盘菜单、后台轮询线程、异步修复
│  ├─ Panel.cs                   # 控制中心主窗口、五页缓存与预热、就地换肤、语言切换、键盘滚动、快照
│  ├─ Controls.cs                # 主题调色板、DPI 缩放、轻量 StackPanel/WrapPanel、自绘 iOS 风格控件、
│  │                             #   外观编辑器、可访问性对象与焦点视觉
│  ├─ Dialogs.cs                 # 自绘 MessageDialog、ColorPickerDialog（HSV）、规则编辑器、高级 JSON 对话框
│  ├─ Core.cs                    # 配置模型 / 校验（含 theme、language）、JSON 读写、颜色解析、显隐决策
│  ├─ Shell.cs                   # Win32 桥、任务栏发现 Bar.Scan、WindowsBridge 显隐 / 强制重扫 / 兼容回退、
│  │                             #   重启资源管理器
│  ├─ Renderer.cs                # Windows 11 AppearanceService：残留预检、释放 / 启动、看门狗、修复建议
│  ├─ Classic.cs                 # Windows 10 经典任务栏兼容路径 ClassicRenderer
│  ├─ Checks.cs                  # --self-test / --ui-self-test
│  ├─ Bench.cs                   # 开发用 --bench / --shots / --soak（不是用户功能）
│  ├─ Version.cs                 # 目标框架特性、AppInfo 单一版本源、L 本地化（Apply / S / F）
│  ├─ Assets.cs                  # 嵌入资源清单与 SHA-256
│  ├─ Assets/                    # TaskbarFlow.ico、TaskbarFlow.manifest、render/（8 个上游原生资源）
│  │                             #   不再包含 TaskbarFlow.res
│  ├─ TranslucentTB.schema.json  # 上游外观配置架构（高级 JSON 参考）
│  ├─ 如何构建.txt
│  ├─ GPL-3.0.md
│  ├─ SmartTaskbar-MIT.txt
│  └─ 组件归属.txt
├─ docs/
│  ├─ 构建与发布.md
│  ├─ 故障排查.md
│  ├─ 功能与验证.txt
│  ├─ 测试记录.txt                # 1.0.3 --ui-self-test：95 项 PASS
│  ├─ 测试记录-核心.txt           # 1.0.3 --self-test：66 项 PASS
│  ├─ 性能基准-1.0.3.txt
│  ├─ 性能基准-1.0.2.txt          # 对照
│  ├─ 性能基准-1.0.1.txt          # 基线
│  ├─ 浸泡测试-1.0.3.txt
│  └─ screenshots/                # 中文浅 / 深色、English 深色各页，规则编辑器、取色器、消息框、
│                                 #   taskbar-transparent.png、legacy-1.0.1.png
├─ third_party/
│  └─ TranslucentTB-2026.4-source.zip   # 上游完整源码（未修改），GPLv3 对应源码
├─ licenses/
│  ├─ GPL-3.0.md
│  ├─ SmartTaskbar-MIT.txt
│  └─ 组件归属.txt
└─ runtime/
   ├─ vclibs-desktop-x64.appx
   ├─ vclibs-uwp-x64.appx
   ├─ winui-x64.appx
   └─ 运行库说明.txt
```

**发布 ZIP 结构（1.0.3）**

```text
TaskbarFlow.exe             # 主程序（内嵌外观资源、图标与清单；1.0.3.0 版本资源由 csc 生成）
先读我.txt                  # 面向使用者的 1.0.3 更新与使用说明
SHA256.txt                  # 发布包校验清单（15 个文件，不含自身）
Runtime/                    # 可选离线依赖：vclibs-desktop-x64.appx、vclibs-uwp-x64.appx、
                            # winui-x64.appx、运行库说明.txt
Licenses/                   # GPL-3.0.md、SmartTaskbar-MIT.txt、组件归属.txt
Source/                     # TaskbarFlow-source.zip（1.0.3）、TranslucentTB-2026.4-source.zip、如何构建.txt
指南/                       # 功能与验证.txt、测试记录.txt、控制中心预览.png
```

发布包采用可直接运行的扁平布局；GitHub Release 附件为 `TaskbarFlow-1.0.3-win11-x64.zip`。仓库中的 `docs/screenshots/`、`docs/构建与发布.md`、`docs/故障排查.md`、`README.en.md`、`.github/` 等面向开发者与贡献者，不随发布 ZIP 分发（如实际发布包调整以发布说明为准）。

## 工作原理与架构

```text
TaskbarFlow.exe（单实例：Local\TaskbarFlow.Desktop.1）
│
├─ Host（Program.cs）
│   ├─ L.Apply(P.Language) → Ui.InitDpi() → Theme.Set(ResolveTheme(P.Theme))
│   ├─ 托盘 NotifyIcon + 主题化 ContextMenuStrip（ThemeMenuColors）；菜单文本随语言 / 主题更新
│   ├─ 共享状态 lock(sync)；后台线程 TaskbarFlow visibility poll：约每 150 ms 调 B.Tick
│   │   UI 定时器：激活事件、预览超时、系统主题检查（约 2 秒）、状态刷新（约 850 ms）、错误提示
│   ├─ 异步修复：AskRepair → MessageDialog.Ask → 后台线程 TaskbarFlow repair
│   │   → WindowsBridge.RestartExplorerAndRetry → FinishRepair（BeginInvoke 回 UI）
│   ├─ Preferences（Core.cs）→ %LOCALAPPDATA%\TaskbarFlow\settings.json（原子写入，含 theme、language）
│   └─ MainPanel（Panel.cs）：五页缓存 + 后台预热 + 就地换肤 / 语言切换 + 自绘控件 + 状态差量刷新
│
├─ WindowsBridge（Shell.cs，实现 ISystemBridge）
│   ├─ 后台 Tick → Bar.Scan 发现 / 校验任务栏（约 1.2 秒一次；必要时 forceScan 立即重扫）
│   ├─ 显隐决策 Model.Decide（Core.cs）→ 向真实任务栏窗口投递私有显隐消息
│   ├─ 需要时回退兼容模式 → 读写 Windows 自动隐藏开关
│   ├─ build ≥ 22000：AppearanceService（Renderer.cs）
│   │   ├─ ExplorerConflict：比对 Explorer 已加载的 TAP/Hooks 与内置摘要 → Blocked / RepairSuggested
│   │   ├─ 按哈希释放 8 个资源 → Job Object → 受控 TranslucentTB.exe 子进程
│   │   ├─ 启动看门狗：模态对话框 2.5 秒或 15 秒无 TrayWindow → 结束子进程并给出修复建议
│   │   └─ 手动重启 Explorer 后约 1 秒内自动重试；或在确认后异步重启 Explorer 并重连
│   └─ build < 22000：ClassicRenderer（Classic.cs）→ 在主进程内设置经典任务栏材质
│
└─ %LOCALAPPDATA%\TaskbarFlow\
    ├─ settings.json                # 显隐偏好、退出策略、界面主题、界面语言、外观场景、规则
    ├─ visibility-session.json      # 接管前的 Windows 自动隐藏状态
    ├─ renderer-2026.4-x64\         # 8 个释放后的原生资源 + 渲染器 settings.json
    └─ renderer-temp\               # 子进程的 TEMP/TMP 与渲染器日志
```

### 单实例与后台驻留

启动时先创建命名互斥量 `Local\TaskbarFlow.Desktop.1` 与激活事件 `Local\TaskbarFlow.Activate.1`。已有实例在运行时，新进程只触发激活事件并退出；已有实例收到事件后打开并置前控制中心。关闭窗口只隐藏窗体；托盘「退出 TaskbarFlow」或「概览 → 退出应用」才真正停止显隐、回收子进程并按退出策略恢复任务栏。

### 智能显隐与后台轮询（Shell.cs / Core.cs / Program.cs）

- `Bar.Scan` 综合 `SHAppBarMessage(ABM_GETTASKBARPOS)` 的官方位置、主/次任务栏窗口（`Shell_TrayWnd`、`Shell_SecondaryTrayWnd`）与 `EnumWindows` 候选，并按 Explorer/Shell 的进程属主关系校验句柄；只有经确认的真实任务栏窗口才会收到私有显隐消息，可疑句柄被拒绝并记录原因。
- 每块屏幕的任务栏按停靠边归一化出“任务栏槽位”，再用 `Model.Decide` 结合鼠标位置、系统弹出界面、桌面状态、前景窗口是否有效、是否与槽位相交、是否处于“减少反复弹出”的保留状态，得出「显示 / 收起 / 保持」。
- 若 Explorer 拒绝消息，或在约 2.3 秒内持续不响应，程序切换到系统兼容模式：直接调用系统自动隐藏开关并等待其生效，不再依赖私有消息。
- 检测到独立版 SmartTaskbar 正在运行时，显隐部分主动让出并在状态栏说明，不结束对方进程。
- 1.0.3 中，约 150 ms 一次的 `B.Tick` 由后台线程 `TaskbarFlow visibility poll` 执行，UI 线程不再直接轮询；Host 用 `lock(sync)` 保护 `Tick`、`Configure`、预览、停止、异步修复等共享状态。`Bar.Scan` 仍约每 1.2 秒执行一次，若某块任务栏句柄失效或找不到任务栏，`forceScan` 使下一 tick 立即重扫；修复期间后台线程跳过 `Tick`。

### 任务栏外观（Windows 11，Renderer.cs）

1. **配置模型**：外观设置沿用 TranslucentTB 的原生配置结构（`desktop_appearance`、`visible_window_appearance`、…、`battery_saver_appearance`、`rules`、`ignored_windows`、`verbosity` 等），由主程序校验并规范化后交给渲染器；`hide_tray` 与 `disable_saving` 由宿主强制为 `true`，避免出现第二个托盘或竞争写入配置。
2. **内置资源**：官方 TranslucentTB 2026.4 portable-x64 的 8 个文件未做任何修改，以嵌入资源 `tf.render.0`–`tf.render.7` 编译进 `TaskbarFlow.exe`，期望的 SHA-256 记录在 `Assets.cs`：

   | 嵌入名 | 源文件（`Assets/render/` 下） |
   | --- | --- |
   | `tf.render.0` | `Assets/SplashScreen.jpeg` |
   | `tf.render.1` | `Assets/SplashScreen.scale-400.jpeg` |
   | `tf.render.2` | `ExplorerHooks.dll` |
   | `tf.render.3` | `ExplorerTAP.dll` |
   | `tf.render.4` | `ProgramLog.dll` |
   | `tf.render.5` | `resources.pri` |
   | `tf.render.6` | `TranslucentTB.exe` |
   | `tf.render.7` | `Xaml.dll` |

3. **按哈希释放**：首次启用外观或缓存缺失、损坏时，按清单释放到 `%LOCALAPPDATA%\TaskbarFlow\renderer-2026.4-x64\`。每个文件先写临时文件、校验 SHA-256 通过后再原子替换；缓存里的文件被损坏会在下次释放时自动修复。
4. **旧组件残留预检**：`AppearanceService.ExplorerConflict()` 检查 Shell 任务栏所属的 `explorer.exe` 已加载模块，只关注 `ExplorerTAP.dll` 与 `ExplorerHooks.dll`：读取模块对应文件并计算 SHA-256，与内置摘要比较；文件缺失或摘要不一致即视为旧版残留，其他模块忽略。资源管理器无法检查时不猜测，继续正常流程。发现残留时进入 `blocked` 状态并置 `RepairSuggested`：状态显示「需要重启资源管理器」、不启动子进程，界面显示修复按钮。
5. **受控启动**：顺序为 原版 TranslucentTB 互斥量检查（`344635E9-9AE4-4E60-B128-D53E25AB70A7`）→ 运行库检查 → 旧组件残留预检 → 释放并写入组件 `settings.json` → 创建 Job Object（`KILL_ON_JOB_CLOSE`，关闭即回收）→ 以 `renderer-2026.4-x64` 为工作目录、`TEMP`/`TMP` 指向 `renderer-temp` 启动 `TranslucentTB.exe`。原版正在运行时程序只提示，不启动私有组件、不结束对方。任务管理器中能看到 `TranslucentTB.exe` 是正常现象，它没有独立托盘或第二套操作入口。
6. **运行期更新**：场景或规则变化时只重写组件目录中的 `settings.json`；「预览 5 秒」使用独立的临时配置，不改写已保存的场景；「重置动态状态」向渲染器发送其原生刷新消息。
7. **异步修复透明（1.0.3）**：当 `NeedsExplorerRestart`（`blocked`）或 `RepairSuggested` 为真时，主界面在「概览 → 外观服务」与「设置与诊断 → 运行诊断」显示「修复透明（重启资源管理器）」按钮。点击后以自绘 `MessageDialog.Ask` 确认（说明文件资源管理器窗口会关闭等影响），确认后 `BeginRepair` 在后台线程执行：标记 `repairing`、设置等待光标与提示并禁用面板；后台 `RestartExplorerAndRetry` 在 `lock(sync)` 下先停止外观服务，结束持有 `Shell_TrayWnd` 的旧 `explorer.exe`，等待新的可见任务栏窗口出现（最长约 12 秒，约 2.5 秒后仍未出现则主动启动 `%WINDIR%\explorer.exe`），成功则重新配置并接管；完成后通过 `BeginInvoke` 调用 `FinishRepair`，恢复面板并显示成功 / 失败提示。`repairing` 期间配置、保存、编辑与预览入口均被拦截并提示「正在修复任务栏外观，请稍候…」，避免重复操作。修复期间 UI 线程不阻塞。
8. **启动看门狗与退出码兜底（1.0.3）**：外观组件启动后，`AppearanceService.Check` 监视子进程：若子进程拥有 `#32770` 模态对话框且已持续 ≥2.5 秒，或启动后 15 秒内仍未找到其 `TrayWindow`，则结束子进程并关闭资源，状态设为「外观组件被对话框阻塞」或「外观组件启动超时」，同时置 `blocked`（若再次检测到旧模块）与 `RepairSuggested=true`，界面显示修复按钮；详情按是否仍有旧组件残留给出执行「修复透明」或检查运行库的提示。子进程以退出码 1 退出且预检无残留时，状态为「外观组件已退出」，`RepairSuggested=true`，修复按钮仍显示；其他退出码给出对应退出码并建议检查运行库、原版冲突或 Windows 安全通知。
9. **手动重启资源管理器自动重试**：`blocked` 且无子进程时，`Check` 以约 1 秒间隔探测 `ExplorerConflict()`；残留消失即清除 `tried` 并重新 `Configure` 接管，无需再点按钮。
10. **停止与退出码**：正常停止时先向渲染器发关闭消息，等待子进程退出由 1800 ms 缩短为 **900 ms**，超时再结束进程并关闭 Job Object（1.0.3）。如果渲染器提前退出，状态区会显示「外观组件已退出」及真实**退出码**，按第 8 步提示处理。
11. **运行库检查**：启动前按 Microsoft 包系列名、版本与 x64/neutral 架构核对 `Microsoft.VCLibs.140.00`、`Microsoft.UI.Xaml.2.8`，以及 Desktop 运行库（已安装的 UWPDesktop 包或系统目录中的 `msvcp140.dll`、`msvcp140_atomic_wait.dll`、`vcruntime140.dll`、`vcruntime140_1.dll`）。缺失项会列在「外观服务」与「设置与诊断」里，程序本身不会自动安装任何包。

### 控制中心界面层（1.0.2 起，1.0.3 演进）

- **页面缓存与预热**：`MainPanel` 保存五个 `pageViews`。`Navigate` → `ShowPage` 只在某页首次访问时构建，之后隐藏其他页、显示目标页；主窗口显示后 Host 以约 140 ms 间隔调用 `PrewarmNext` 逐页构建其余页面；`--tray` 登录启动在首次 `Open()` 前不预热。设置、导入、恢复默认等整体替换配置时才使缓存失效并重建。
- **就地换肤，不重建**：`ApplyTheme` 不销毁页面，而是遍历已缓存页面及其子控件：按 `Tag` 语义角色更新 `Label` 的前景 / 背景色，更新 `StackPanel`、输入框、ListView、按钮等控件的主题色，并重绘；控件引用保持不变（自检有“主题切换复用缓存控件”断言）。窗口隐藏时切换主题只置 `visualDirty`，下次 `Open()` 时再应用。
- **语言切换**：`L.Apply(mode)` 决定 `L.English`（`en` 为真、`zh` 为假、`system` 按当前 UI 语言是否为中文）；`Model.Localize()` 更新场景、材质、显隐方式、退出策略、过滤方式等选项名称。`ApplyLanguage` / `ApplySettingsFromPreferences` 即时刷新标题、导航、卡片、状态与托盘菜单；`Save` 立即持久化。所有界面文本经 `L.S("中文","English")` / `L.F(...)` 获取。
- **主题与标题栏**：`Theme` 静态类保存浅色 / 深色调色板；`Theme.Set(ResolveTheme(P.Theme))` 在启动与切换时设置。跟随系统时读取当前用户 `AppsUseLightTheme` 并约每 2 秒检查一次。`Ui.DarkTitle` 通过 `DwmSetWindowAttribute` 为主窗口、规则 / JSON 对话框设置深色标题栏；自绘对话框本身使用主题背景。
- **自绘控件与字体缓存**：`Controls.cs` 定义 `StackPanel`、`WrapPanel`、`PillButton`、`SwitchBox`、`SelectBox`、`IosSlider`、`IosStepper`、`IosScrollBar`、`IosListView`、`NavButton` 等；`Ui.F` 按字号 / 字重缓存字体；`LookEditor` 对拖动中的不透明度滑杆做 70 ms 合并节流，松手提交最终值。
- **DPI**：主窗口与所有对话框 `AutoScaleMode.None`；启动 `Ui.InitDpi()` 依系统 DPI 计算 `Ui.Scale`，自绘度量、间距、圆角、滚动条、开关、图标、列表列宽等读取 `Ui.S()` / `Ui.SF()`；字体以 point 指定，由 GDI+ 随 DPI 渲染。
- **可访问性与键盘**：自绘按钮 / 导航用 `ButtonAccessible`（PushButton、DefaultAction、`DoDefaultAction` 触发点击）；`SwitchBox` 用 `SwitchAccessible`（CheckButton、Checked 状态、默认动作切换）；`SelectBox`、`IosSlider`、`IosStepper`、`IosScrollBar` 分别暴露 ComboBox、Slider、SpinButton、ScrollBar 角色；焦点时绘制高亮描边。`MainPanel` 处理 `PageUp` / `PageDown` / `Home` / `End`（文本框获得焦点时不拦截）；下拉框支持方向键、空格、回车与首字母跳转；下拉框与步进器标记滚轮事件已处理，避免页面随之滚动。
- **状态刷新**：`RefreshStatus` 通过标签集合只更新文本变化的控件；状态标签固定高度；修复按钮按 `NeedsExplorerRestart || RepairSuggested` 的布尔值只在可见性变化时切换。

### Windows 10 经典路径（Classic.cs）

当 Windows build 低于 22000 时，不启动只适用于 Windows 11 的便携渲染组件，而由主进程内的 `ClassicRenderer` 处理：以相同的外观场景优先级与窗口规则为各块任务栏挑选样式，通过 `SetWindowCompositionAttribute` 应用强调色/材质，并接管经典任务栏的“显示桌面”按钮状态；若检测到另一个外观工具正在运行则让出。此路径不需要 WinUI 2 运行库，相关状态文本同样随界面语言切换。

> 经典兼容、ExplorerPatcher 与 RoundedTB 的组合未做实机兼容性验证，不列为已验证环境。

## 故障排查（摘要）

更完整的原因分析与步骤见 [docs/故障排查.md](docs/故障排查.md)（简体中文）。界面为 English 时按钮与状态显示对应英文，文档中同时标注了关键英文文本。

- **外观服务显示「需要重启资源管理器」/ Explorer restart required（旧外观组件残留）**
  旧版 TranslucentTB / 旧版 TaskbarFlow 注入到资源管理器中的 `ExplorerTAP.dll` 或 `ExplorerHooks.dll` 仍被加载时，新版组件无法接管。程序会提前检测并在「概览 → 外观服务」和「设置与诊断 → 运行诊断」显示「**修复透明（重启资源管理器）**」/ Fix transparency (restart Explorer) 按钮：点击并在确认框选择确认后，程序在**后台异步**重启资源管理器并自动重连（已打开的文件资源管理器窗口会关闭，其他程序不受影响）；修复期间面板暂时禁用是正常现象。也可以手动在任务管理器重启「Windows 资源管理器」或重启电脑，处于该阻塞状态时程序会在约 1 秒内自动重试接管。详见 [docs/故障排查.md](docs/故障排查.md)。
- **外观服务显示「外观组件被对话框阻塞」/ Appearance engine blocked by a dialog，或「外观组件启动超时」/ Appearance engine startup timed out**
  启动看门狗已结束未能正常连接的外观子进程（上游模态对话框持续约 2.5 秒，或 15 秒仍无 `TrayWindow`），并显示修复按钮。点击「修复透明（重启资源管理器）」并确认；若反复出现，检查运行库、原版程序冲突与 Windows 安全通知后反馈，并附上状态快照与日志。
- **外观服务显示「外观组件已退出，组件退出码：1」**
  即使预检未发现旧 `ExplorerTAP.dll` / `ExplorerHooks.dll`，1.0.3 也会显示「修复透明」按钮。可先按提示点击修复；若仍失败，依次检查旧版 TranslucentTB 是否在运行、运行库是否缺失、Windows 安全通知或安全软件是否拦截，然后点「重试外观」。其他退出码会显示对应代码。
- **提示「缺少 Windows 运行库」/ Missing Windows runtime**
  在「设置与诊断」查看列出的缺失项，点「打开离线运行库」打开发布包的 `Runtime/`，用 Windows 的「应用安装程序」依次安装所缺的微软 x64 包（顺序与版本见其中的 `运行库说明.txt`），完成后点「重试外观」。如果已有更高版本无需覆盖；如果组织策略不允许，请联系管理员，不要绕过签名或安全功能。
- **提示「原 TranslucentTB 正在运行」/ Original TranslucentTB is running 或显隐让出**
  独立版 TranslucentTB 或 SmartTaskbar 仍在运行。TaskbarFlow 不会结束其他程序：请从它们各自的托盘菜单退出（并取消其自启动），再点「重试外观」。不要同时运行两款 TaskbarFlow 版本。
- **想切换语言或浅色 / 深色界面**
  「设置与诊断 → 语言 / Language」可选跟随系统、简体中文、English，立即生效并保存；「设置与诊断 → 外观 → 主题 / Theme」可选跟随系统、浅色、深色，侧栏底部「切换深色 / 浅色 / Toggle dark / light」可快速切换。主题只影响控制中心，不改变任务栏材质；「跟随系统」语言按 Windows 界面语言判断（中文系统→简体中文，其他→English），主题读取 Windows 的“应用”深浅色设置（`AppsUseLightTheme`）。系统原生的打开 / 保存 / 导入 / 导出 / 快照文件选择框仍跟随系统外观，不会被应用主题强制变暗。
- **移动文件夹后开机没有自启动**
  登录启动项记录的是勾选时的 EXE 完整路径。移动后请在「设置与诊断」中重新勾选「登录 Windows 时自动启动（后台）」。
- **只读诊断命令**（不修改系统，只写报告；输出保持英文技术格式）：

  ```text
  TaskbarFlow.exe --diagnose "%TEMP%\TaskbarFlow-system.txt"
  ```

  报告含 Windows build、任务栏发现数量与诊断详情、系统自动隐藏状态、当前文件是否登记为登录启动项、运行库检查结果，以及资源管理器中是否仍驻留旧外观组件（该行会给出旧 DLL 的路径，公开分享前请自行检查）。

## 隐私与安全

- **不联网**：主程序源码不含网络请求、遥测或自动更新逻辑；运行与构建都不需要联网。程序不下载任何内容。
- **不需要管理员权限**：清单声明 `asInvoker`，不注册服务、驱动或系统级安装，不写 `Program Files` 或系统目录。
- **本地数据只写入当前用户目录** `%LOCALAPPDATA%\TaskbarFlow\`：
  - `settings.json`：你的显隐偏好、退出策略、界面主题（`theme`）、界面语言（`language`）、外观场景与窗口规则；
  - `visibility-session.json`：接管前的系统自动隐藏状态，用于退出时恢复；
  - `renderer-2026.4-x64\`：释放出的 8 个原生组件文件与渲染器配置；
  - `renderer-temp\`：外观子进程的临时目录与渲染器日志；
  - 状态快照、诊断报告、导出的备份只写入你通过对话框指定的位置。
- **只读的系统信息访问**：界面主题为「跟随系统」时，程序读取 `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` 的 `AppsUseLightTheme` 来判断系统深浅色，不会修改系统主题；「跟随系统」语言读取进程的 UI 区域性设置。检查资源管理器已加载的组件时，只读取 `explorer.exe` 的模块列表与对应 DLL 文件的哈希。
- **唯一可选写入的注册表位置**：勾选「登录 Windows 时自动启动（后台）」时，写入
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下名为 `TaskbarFlow` 的值，数据为 `"<当前 TaskbarFlow.exe 完整路径>" --tray`；取消勾选即删除。仅当前用户生效。
- **会按你的选择修改的系统设置**：显隐接管期间会读写任务栏自动隐藏状态（退出时按策略恢复）；只有你手动切换时才修改系统菜单动画；**只有你点击「修复透明（重启资源管理器）」并在确认框选择确认后，程序才会重启 Windows 资源管理器**（这在后台线程执行，将关闭已打开的文件资源管理器窗口，其他程序不受影响）。程序不会自动重启资源管理器，也不会未经确认结束外观组件以外的进程；启动看门狗只结束它自己启动的外观子进程。
- **不代管其他程序**：不卸载、不结束、不搬移独立版 TranslucentTB 或 SmartTaskbar（在上述经确认的资源管理器修复流程之外），不自动安装运行库，不修改其他程序的文件或设置。
- **诊断信息**：`--diagnose` 报告与程序内保存的状态快照不包含窗口标题；`--diagnose` 中“是否仍驻留旧外观组件”一行会包含旧 DLL 的文件路径（可能带有用户目录），状态快照也含 `Language`、`RepairSuggested` 等运行诊断字段。公开分享前请检查并遮盖个人信息。状态快照的运行状态文本随当前界面语言显示，字段名保持英文；`--diagnose` 报告始终为英文技术格式。渲染器日志默认只保存在本机私有目录，级别可在界面调整。
- **安全提示**：不要为了安装运行库或让程序运行而关闭 Defender、SmartScreen 或组织安全策略。安全漏洞请不要开公开 Issue，按 [SECURITY.md](SECURITY.md) 私下报告。

## 已知限制与验证边界

### 1.0.3 已完成的验证

- **自检**：`--self-test` 执行 **66 项核心断言**；`--ui-self-test` 共 **95 项 PASS**（含 66 项核心断言，不重复相加）。在模拟系统边界（界面部分为 `FakeBridge`）下覆盖：配置 / 主题 / 语言偏好的默认、往返与非法值拒绝；English 与简体中文切换及模型选项本地化；DPI 缩放辅助；单一版本源到 Win32 文件版本与程序集版本；HSV↔RGB 转换；开关 / 下拉 / 滑杆 / 步进器 / 滚动条的无障碍角色与默认动作；看门狗的上游模态对话框宽限与 15 秒静默启动超时；异步一键修复在 UI 线程之外运行并在完成后清除警告；未识别出旧冲突的退出码 1 仍提供修复按钮；主题切换就地复用缓存控件；页面缓存复用；主题持久化；等。自检不改动真实注册表、登录启动、任务栏或真实渲染器。记录见 [docs/测试记录.txt](docs/测试记录.txt)（95 项）与 [docs/测试记录-核心.txt](docs/测试记录-核心.txt)（66 项；发布包内为 `指南/测试记录.txt`）。
- **性能与短时浸泡**：见[性能与流畅度](#性能与流畅度)；原始数据在 [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt)、[docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt)、[docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt) 与 [docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt)。
- **实机验证（Windows 11 专业版 build 26300 x64，真实 `explorer.exe`）**
  1. **1.0.3 最终构建**以 `--tray` 启动后，内置渲染组件常驻（`TranslucentTB.exe` 子进程约 74 MB 常驻内存），任务栏恢复透明（见 [taskbar-transparent.png](docs/screenshots/taskbar-transparent.png)），会话记录为 `was_auto:false`。这是 1.0.3 的实机运行验证。
  2. **透明修复的实机来源是 1.0.2**：当时复现了旧版 `ExplorerTAP.dll` 残留（`%TEMP%\TranslucentTB\ExplorerTAP.dll`，2025-04-23，550256 字节）导致内置组件弹出模态“需要重启资源管理器”框并以退出码 1 退出、任务栏不透明；重启资源管理器后新版组件接管（TAP API v4）并恢复透明，同版本验证了启动前检测、一键修复与手动重启后约 1 秒内自动重试。**1.0.3 没有在实机重新触发旧 TAP 冲突**；1.0.3 的修复逻辑仅改为异步执行并新增看门狗 / 退出码按钮兜底，相关状态机由自检（模拟边界）覆盖，重启 Explorer 的底层路径未改变。
  3. 1.0.2 在实机验证过深色 / 浅色 / 跟随系统切换、DWM 深色标题栏与五页导航；1.0.3 的界面截图由 `--shots` 离屏渲染生成（含中文浅 / 深色、English 深色与自绘对话框）。1.0.3 的主题就地换肤、语言切换、滚动、DPI 换算与无障碍由自检覆盖。

### 尚未实机验证与已知限制

- **高 DPI**：物理 150% / 200% 显示器、混合 DPI 多屏与 PerMonitor 动态切换未实机验证；仅完成 100% 布局复核与 `Ui.S` 缩放断言。
- **可访问性**：未使用屏幕阅读器 / Narrator 做端到端人工验收；UIA 高级模式（如滑杆的 RangeValue）未逐一验证；自绘取色器只支持滑杆 + Hex，无滴管。
- **可靠性的实机边界**：1.0.3 的异步修复、看门狗（对话框阻塞 / 启动超时）与退出码 1 的修复按钮在自检的模拟边界中验证；未在真实 1.0.3 上重新注入旧组件或故意制造上游模态对话框做故障注入实机验证。已实机验证的是 1.0.2 的同一资源管理器重启修复路径与 1.0.3 的正常透明运行。
- **系统原生文件对话框**：打开 / 保存 / 导入 / 导出 / 快照使用的 Windows `OpenFileDialog` / `SaveFileDialog` 跟随系统外观，不随本应用主题强制变暗；这是已知界面不一致点。
- **其他未实机验证**：Explorer 多屏实际显隐；注销再登录后的真实开机启动项与系统弹窗；Windows 10 x64 经典任务栏兼容路径；与 ExplorerPatcher、RoundedTB 的组合；长期浸泡（本次仅 40 轮 / 200 次切换，且使用 `FakeBridge`）。
- 除已验证的场景外，其余外观材质细节（模糊、亚克力、上缘细线、显示桌面按钮等）在不同 Windows 版本与任务栏上的表现仍可能不同；“系统默认”材质不着色。
- 性能与浸泡数字来自单台本机（Windows 11 build 26300、12 逻辑核），1.0.3 的切页 / 冷构建数字高于 1.0.2 最终版（新增语言卡片、控件改造与机器负载），界面基准使用 `FakeBridge`，不代表所有机器或所有负载。
- 不提供 ARM64 或 32 位原生构建。
- 旧外观组件残留导致的任务栏不透明在 1.0.2 中已提供程序内检测与一键修复，1.0.3 继续提供并增强；若修复失败或未出现按钮，请按 [docs/故障排查.md](docs/故障排查.md) 手动处理并反馈。
- CI 工作流已加入仓库，但其通过情况以 GitHub Actions 实际运行结果为准。

## 许可证与第三方归属

- **TaskbarFlow**：本交付新增的主程序及其源代码以 **GNU General Public License v3.0** 发布。全文见仓库根目录 `LICENSE`、`licenses/GPL-3.0.md`（发布包中为 `Licenses/GPL-3.0.md`）。本程序无任何担保。
- **SmartTaskbar 1.4.5**：Copyright (c) 2018–2021 ChanpleCai，MIT 许可。显隐行为的设计参考来自该版本源码，TaskbarFlow 以自己的代码实现，未捆绑原 `SmartTaskbar.exe`；完整 MIT 声明随附（`licenses/SmartTaskbar-MIT.txt`，发布包为 `Licenses/SmartTaskbar-MIT.txt`）。
  <https://github.com/ChanpleCai/SmartTaskbar>
- **TranslucentTB 2026.4**：Copyright 归 TranslucentTB 作者及贡献者所有（包括 ethanhs、sylveon、MrAksel、denosawr 等）；上游原图标作者 dAKirby309，TaskbarFlow 主图标由本项目另行绘制。Windows 11 专用原生渲染资源取自该版本官方 **portable-x64** 发布包，**未经修改**；上游为 GPLv3，完整原始源码随附在 `third_party/TranslucentTB-2026.4-source.zip`（发布包中为 `Source/TranslucentTB-2026.4-source.zip`）。上游使用的 spdlog、WIL、RapidJSON、Member Thunk 等依赖的归属见原项目及其依赖清单。原始发布 ZIP 的 SHA-256：`7c0007cc1a1a1f6a3124fee3551fc3653a301d3162aeba78ed9ecf4cdd16aea3`。
  <https://github.com/TranslucentTB/TranslucentTB/releases/tag/2026.4>
- **Microsoft.VCLibs / Microsoft.UI.Xaml**：`runtime/`（发布包 `Runtime/`）中三个 `.appx` 是 Microsoft Corporation 的独立 Windows 框架包，发布者、清单与签名均未改动，遵循其原有条款，不随本项目更改许可。
- 许可不暗示任何组织或上游作者对本项目的背书。完整归属见 `licenses/组件归属.txt`（发布包为 `Licenses/组件归属.txt`）。

## 参与贡献

欢迎反馈问题与提交改进。构建方式、C# 5 / .NET Framework 4.8 代码约束、本地化 / 主题 / DPI / 无障碍约定、自检与开发命令、PR 要求见 [CONTRIBUTING.md](CONTRIBUTING.md)。仓库地址：<https://github.com/NingNuo08/TaskbarFlow>。

- 问题反馈：使用 `.github/ISSUE_TEMPLATE/` 中的 Bug report / Feature request 模板（可用 English 或简体中文）。
- 安全漏洞：**不要开公开 Issue**，请按 [SECURITY.md](SECURITY.md) 使用 GitHub 私下漏洞报告。
- English documentation: [README.en.md](README.en.md).

| 文档 | 内容 |
| --- | --- |
| [README.en.md](README.en.md) | 完整 English README |
| [CONTRIBUTING.md](CONTRIBUTING.md) | 如何构建、代码风格、本地化 / 主题 / DPI / 无障碍约定、自检与 `--bench` / `--shots` / `--soak`、PR 要求 |
| [SECURITY.md](SECURITY.md) | 安全漏洞私下报告与范围说明 |
| [docs/构建与发布.md](docs/构建与发布.md) | 离线构建、单一版本源、发布包清单、`SHA256.txt` 生成、CI 与 GitHub Release 建议 |
| [docs/故障排查.md](docs/故障排查.md) | 运行库缺失、旧组件残留与修复透明、看门狗状态、程序冲突、语言与主题、自启动、诊断命令 |
| [docs/功能与验证.txt](docs/功能与验证.txt) | 功能对照、验证边界、五分钟实机验收步骤 |
| [docs/测试记录.txt](docs/测试记录.txt) / [docs/测试记录-核心.txt](docs/测试记录-核心.txt) | 1.0.3 界面自检（95 项）与核心自检（66 项）原始输出 |
| [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt) / [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) / [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt) | 1.0.3 最终基准与历史对照 |
| [docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt) | 1.0.3 短时浸泡（40 轮 / 40 次主题切换 / 200 次页面导航） |
| [CHANGELOG.md](CHANGELOG.md) | 版本变更记录（1.0.3、1.0.2、1.0.1） |
