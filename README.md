# TaskbarFlow

**Windows 11 x64 任务栏控制中心**：把智能显隐与任务栏外观收进同一个托盘程序。

当前版本：**1.0.2**（2026-12-26） ｜ 平台：**Windows 11 x64** ｜ 许可证：**GPL-3.0**

TaskbarFlow 让任务栏在挡住窗口时让出空间、在需要时保持克制，并可针对桌面、普通窗口、最大化窗口和系统面板分别指定材质、颜色与透明度。整个工具只有一个 `TaskbarFlow.exe`、一个控制中心、一个托盘图标和一套用户偏好。1.0.2 带来重新设计的 iOS 风格界面与浅色/深色主题、程序内一键修复旧外观组件残留导致的透明失效，以及控制中心切页性能的大幅优化。

## 界面预览

![TaskbarFlow 1.0.2 控制中心「概览」页（浅色主题）](docs/screenshots/overview-light.png)

> 1.0.2 的控制中心：iOS 风格圆角卡片、胶囊按钮与开关，浅色 / 深色两套配色。以下截图均取自 Windows 11 专业版 build 26300 x64 实机。

**更多实机截图**

| 概览 · 深色主题 | 外观场景 · 浅色主题 |
| --- | --- |
| <img src="docs/screenshots/overview-dark.png" alt="控制中心概览页（深色主题）" width="440"> | <img src="docs/screenshots/appearance-light.png" alt="控制中心外观场景页（浅色主题）" width="440"> |
| **外观场景 · 深色主题** | **设置与诊断 · 深色主题** |
| <img src="docs/screenshots/appearance-dark.png" alt="控制中心外观场景页（深色主题）" width="440"> | <img src="docs/screenshots/settings-dark.png" alt="控制中心设置与诊断页（深色主题）" width="440"> |
| **设置与诊断 · 浅色主题** | **恢复透明后的 Windows 11 任务栏（实机桌面）** |
| <img src="docs/screenshots/settings-light.png" alt="控制中心设置与诊断页（浅色主题）" width="440"> | <img src="docs/screenshots/taskbar-transparent.png" alt="恢复透明后的 Windows 11 任务栏，壁纸透出任务栏" width="440"> |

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

- **四种显隐方式**
  - **跟随 Windows**：完全交还 Windows 管理，不接管。
  - **智能避让（默认）**：前台窗口与任务栏区域相交时收起任务栏，桌面露出或遮挡解除时展开。
  - **始终显示**：保持任务栏显示。
  - **系统自动隐藏**：保持任务栏收起。
- **判断细节**
  - 鼠标指针停在任务栏上时不强制收起。
  - 桌面、开始菜单、搜索、任务视图、通知区域与缩略图等系统界面优先显示，不会被相交的窗口压下去。
  - 支持主任务栏与次任务栏、四边停靠（上/下/左/右）以及带负坐标的多屏布局；每块屏幕默认根据自己屏幕上的前景窗口独立判断，其他屏幕的窗口不会让本条任务栏收起。
  - 只有边缘相接不算重叠；没有有效前景窗口时保持现状，不来回抖动。
- **减少反复弹出（默认开启）**：记住最近遮挡任务栏的大窗口；切到不遮挡的小窗口时不急着弹出，直到大窗口关闭、最小化或移开。
- **兼容模式**：直接切换 Windows 自己的自动隐藏开关，由系统统一联动所有屏幕，切换时窗口工作区可能重排。Explorer 拒绝或未及时响应私有显隐消息（约 2.3 秒超时）时，程序会自动回退到该模式；也可在「智能显隐」页手动启用。
- **退出策略**：恢复启动前设置（默认）、退出时显示任务栏、保留当前显隐方式。接管前的自动隐藏状态会记在本地 `visibility-session.json`，异常退出后重新打开可尝试恢复。
- **Windows 菜单动画开关**：对应原项目的系统菜单动画开关。它是系统全局设置，会影响所有系统菜单；程序启动时不会主动改动，只有你手动切换时才写入。

### 7 个场景的任务栏外观

外观按场景分别配置，优先级为：

**节电模式 ＞ 任务视图 ＞ 开始菜单 ＞ 搜索面板 ＞ 最大化窗口 ＞ 普通窗口 ＞ 桌面**

- **七个场景**：桌面、普通窗口、最大化窗口、开始菜单、搜索面板、任务视图、节电模式。每个场景可单独启用或停用（桌面作为兜底场景）；普通窗口与最大化窗口还可以叠加窗口规则。
- **五种材质**：系统默认、不透明、透明、模糊、亚克力。不同 Windows 版本与任务栏上的实际表现可能不同；“系统默认”不着色。
- **颜色与不透明度**：颜色格式为 `#RRGGBBAA`，最后两位是不透明度（`00` 全透明、`FF` 实色）。可用取色器选色、直接输入色值，或用滑条拖动不透明度。
- **模糊半径**：模糊、亚克力材质可调，范围 0–750。
- **分场景开关**：任务栏上缘细线（Windows 11）、显示桌面按钮（经典任务栏）。
- **预览 5 秒**：把选中场景的样式临时套到任务栏上，5 秒后自动回到实际场景，或点「结束预览」提前结束；预览不会改写已保存的场景与优先级。
- **配置与迁移**
  - 导出 / 导入 TaskbarFlow 备份（含显隐、主题、场景与规则；不迁移 Windows 开机启动项）。
  - 导入原版 TranslucentTB 的 `settings.json`：支持 JSONC 注释与尾随逗号，只迁移外观，已保存的显隐设置与界面主题保持不变。
  - 高级 JSON 编辑与校验：无效配置不会覆盖现有设置。
  - 「本次会话临时修改，不写入个人配置」：适合临时试效果；关闭该选项时会提交当前修改。
  - 恢复默认设置。
- **日志与诊断**：组件日志级别（跟踪 / 调试 / 信息 / 警告 / 错误 / 严重 / 关闭）、打开最新日志、保存状态快照、重置动态状态、重建组件与缓存、打开本地数据目录。

### 任务栏透明修复（1.0.2 新增）

- **问题原因**：如果资源管理器里已经驻留了旧版 `ExplorerTAP.dll` / `ExplorerHooks.dll`（常见来源是旧版 TranslucentTB 或旧版 TaskbarFlow 的残留注入），新版内置外观组件无法接管任务栏，任务栏保持不透明。
- **启动前检测**：1.0.2 在启动外观组件前，按文件 SHA-256 比较资源管理器进程已加载的 `ExplorerTAP.dll`、`ExplorerHooks.dll` 与程序内置资源。发现旧版残留时不再启动组件，也不只是报“退出码 1”，而是直接显示「**需要重启资源管理器**」，并在「概览 → 外观服务」与「设置与诊断 → 运行诊断」显示「**修复透明（重启资源管理器）**」按钮。
- **一键修复**：点击按钮并确认后，程序会重启 Windows 资源管理器并自动重新连接外观组件。重启期间任务栏与桌面会短暂消失后恢复，**已打开的文件资源管理器窗口会关闭**，其他程序不受影响。成功后外观服务应显示「原生外观运行中」，任务栏恢复透明或所选材质。
- **手动重启也能自动恢复**：如果你自行在任务管理器重启了 Windows 资源管理器（或重启电脑），程序会在约 1 秒内自动检测并重试接管，无需再点按钮。
- **已实机验证**：在 Windows 11 专业版 build 26300 x64、真实 `explorer.exe` 上复现了旧组件残留（旧版 `%TEMP%\TranslucentTB\ExplorerTAP.dll`，2025-04-23，550256 字节）导致的不透明；重启资源管理器后新版组件成功接管（资源管理器加载新版 `ExplorerTAP.dll`，TAP API v4），任务栏恢复透明，见上方实机截图。详细步骤与失败排查见 [docs/故障排查.md](docs/故障排查.md)。

### 窗口规则

- 三张规则表：**普通窗口规则**、**最大化窗口规则**、**忽略的窗口**。
- **匹配方式**
  - 进程文件名：填写带 `.exe` 的文件名，忽略大小写。
  - 窗口类名：精确匹配。
  - 窗口标题：包含指定片段即匹配。
- 同一个窗口命中多条时，按 **窗口类名 → 进程文件名 → 窗口标题** 的顺序取第一条。
- 每条外观规则可单独设置材质、颜色、不透明度、模糊半径、上缘线、显示桌面按钮，并可在「窗口未激活时」页签启用另一套样式。
- 忽略的窗口只影响外观场景，不会让智能显隐失效。
- 规则需要开启对应的外观场景才会生效。

### 控制中心与系统托盘

- **单实例**：再次双击 `TaskbarFlow.exe` 只会打开已有控制中心，不会启动第二份，即使托盘图标已隐藏。
- **关闭不等于退出**：关闭窗口只是收起；请用「概览 → 退出应用」或托盘右键菜单「退出 TaskbarFlow」完全退出。
- **托盘图标**
  - 单击：打开控制中心。
  - 双击：在「始终显示」与「系统自动隐藏」之间切换。
  - 右键菜单：打开控制中心、切换显示 / 自动隐藏、退出 TaskbarFlow。
  - 可在「设置与诊断」中隐藏托盘图标；隐藏后再次双击 `TaskbarFlow.exe` 即可找回控制中心。
- **五个页面**：概览、智能显隐、外观场景、窗口规则、设置与诊断。界面语言为简体中文。
- **登录自启动（可选，默认关闭）**：勾选「登录 Windows 时自动启动（后台）」后，仅写入当前用户的启动项，不需要管理员权限；取消勾选即关闭。

### 深色模式与 iOS 风格界面（1.0.2 新增）

- **iOS 风格界面**：圆角卡片、胶囊按钮、iOS 风格开关（开启为绿色），侧栏当前页面为蓝色选中胶囊，下拉框与列表也统一为新风格；浅色与深色各有一套配色。
- **三种主题**
  - **跟随系统（默认）**：按 Windows 的“应用”深浅色设置（当前用户 `AppsUseLightTheme`）决定界面配色；运行期间系统切换深浅色时，程序会自动跟随（约每 2 秒检查一次）。
  - **浅色** / **深色**：固定使用对应配色。
- **在哪里切换**
  - 「设置与诊断 → 外观 → 主题」下拉框；
  - 侧栏底部的「**切换深色 / 浅色**」快捷按钮：点一下立即在明确的浅色与深色之间切换并保存。
- **深色标题栏**：深色主题下，控制中心主窗口、窗口规则对话框与高级配置 JSON 对话框的标题栏使用 DWM 深色标题栏。
- **只影响控制中心**：主题改变的是控制中心界面；任务栏本身的材质与颜色仍在「外观场景」中设置。
- **保存与兼容**：主题保存在 `settings.json` 的 `"theme": "system" | "light" | "dark"` 字段。1.0.1 的旧备份或缺少 `theme` 字段的备份按「跟随系统」读取；`theme` 为其他值时整份备份会被拒绝导入。从 1.0.1 升级后主题默认为「跟随系统」。

## 性能与流畅度

1.0.2 重点优化了控制中心的卡顿与页面切换。以下数字为开发者基准在本机测得的均值，仅用于说明优化幅度，不代表所有机器；复现方式见 [CONTRIBUTING.md](CONTRIBUTING.md) 的 `--bench`。

### 做了什么

- **页面缓存**：五个页面只在首次访问时构建，之后通过显示 / 隐藏切换，不再每次切页都销毁并重建整页控件树（`--ui-self-test` 中有“切页复用已缓存控件”的断言）。
- **轻量自绘布局**：用自绘的 `StackPanel` / `WrapPanel` 取代开销较大的嵌套自动布局面板；圆角卡片、胶囊按钮、iOS 开关、下拉选择框、不透明度滑杆、数字步进器、滚动条、列表表头与侧栏导航项全部自绘并启用双缓冲——深色模式下不再出现原生下拉框白边、白色滚动条或白色列表表头；字体按字号与字重复用（字体缓存），颜色统一取自主题调色板。
- **页面后台预热**：主窗口显示后按约 140ms 间隔逐页构建其余四个页面（不阻塞首次显示），因此首次点开各页通常已经命中缓存；首次打开外观场景页不再出现约 1 秒级的整页构建卡顿。
- **滑杆节流**：拖动不透明度滑杆时，把写配置与通知渲染器的频率合并到约 14 次/秒（70ms 合并窗口）；松开滑杆时立即提交最终值。
- **状态标签差量更新**：状态文字由固定高度的标签承载，状态刷新只更新文本真正发生变化的标签，不再每次刷新都触发整页布局；修复透明按钮也只在需要显示 / 隐藏时切换。
- **双缓冲**：主窗口、页面容器与自绘控件启用双缓冲与重绘优化，减少切页、调色与主题切换时的闪烁。

### 切页耗时（毫秒 / 次）

| 页面 | 1.0.1：每次切页销毁并重建整页 | 1.0.2：命中页面缓存后切换 |
| --- | ---: | ---: |
| 概览 | 349.7 | 4.539 |
| 智能显隐 | 216.1 | 3.734 |
| 外观场景 | 1093.8 | 5.202 |
| 窗口规则 | 176.4 | 3.233 |
| 设置与诊断 | 932.4 | 5.341 |

- 1.0.2 为 5 次预热后 10 次真实切换的均值（每次从别的页面切过来）；1.0.1 为其“每次重建整页”模式下的均值。
- 在「概览」与「智能显隐」之间交替切换并包含重绘与 `DoEvents`：1.0.2 约 **15.375 ms/次**；`RefreshStatus` 状态刷新约 **0.0074 ms/次**。
- 冷构建一页（基准进程禁用后台预热，`Navigate + DoEvents`）：智能显隐 44.85 ms、外观场景 82.47 ms、窗口规则 56.03 ms、设置与诊断 84.50 ms；1.0.1 对应约为 235.6 / 1017.4 / 208.0 / 900.9 ms。正常运行时窗口显示后即后台预热各页，之后的切换走上表的缓存路径。
- 后台轮询开销与 1.0.1 基本持平：`WindowsBridge.Tick`（智能模式、外观关闭）0.211 ms/次，`Bar.Scan` 0.534 ms/次（1.0.1 基线 0.247 / 0.529 ms/次）。
- **测试环境**：本机 Windows 11 专业版 build 26300、12 逻辑核、CLR 4.0.30319.42000。界面基准使用 `FakeBridge` 测试替身；`WindowsBridge.Tick` 与 `Bar.Scan` 为真实桥接测量。原始记录见 [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) 与对照基线 [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt)。

## 系统要求

| 项目 | 要求 |
| --- | --- |
| 操作系统 | Windows 11 x64（本版本的目标平台）。Windows 10 x64 另有内置的经典任务栏兼容路径，但未列入已验证范围，见[已知限制](#已知限制与验证边界)。 |
| 运行时 | Windows 11 自带的 .NET Framework 4.8（4.8 / 4.8.1 均可）。无需另装 .NET 8、Python 或 Node。 |
| 处理器架构 | x64。不提供 ARM64 或 32 位原生构建。 |
| 权限 | 普通用户即可。程序清单为 `asInvoker`，不需要管理员权限。 |
| 网络 | 运行、构建都不需要联网（下载发布包本身除外）。 |
| 外观组件依赖（Windows 11） | Microsoft.VCLibs.140.00（≥ 14.0.33519.0，x64）、Microsoft.UI.Xaml.2.8（≥ 8.2501.31001.0，x64），以及 Microsoft.VCLibs.140.00.UWPDesktop（≥ 14.0.33728.0，x64）或系统里已有的 Microsoft x64 C++ 桌面运行库。很多电脑已装有其全部或部分；缺失时程序会明确指出，可按 `runtime/` 或发布包 `Runtime/` 内的说明离线安装。**只用智能显隐不需要这些框架。** |
| 源码构建（可选） | 64 位 .NET Framework 4.x 的 `csc.exe`（Windows 自带于 `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），或 Visual Studio / .NET Framework 4.x SDK 的 `csc`。 |

## 快速开始

1. 将发布 ZIP 完整解压到一个准备长期保留的可写文件夹。不要从压缩包预览里直接运行。
2. 如果电脑上正在使用独立版 TranslucentTB 或 SmartTaskbar：先从它们各自的托盘菜单退出，并自行取消它们的开机自启动，避免两个程序同时接管。TaskbarFlow 不会卸载、结束或搬走其他程序。
3. 双击 `TaskbarFlow.exe`。首次运行会在 `%LOCALAPPDATA%\TaskbarFlow` 准备个人设置和私有外观组件。默认开启「智能避让」，登录自启动默认关闭。
4. 在「概览」分别确认显隐与外观服务状态，再按需进入各页调整。若首次没有透明效果，请看[故障排查（摘要）](#故障排查摘要)。
5. 不用时从「概览 → 退出应用」退出：程序会按退出策略恢复任务栏状态并回收外观子进程。

### 从旧版本（1.0.1 及更早）更新

1. 先在旧版控制中心点「概览 → 退出应用」，等待旧的 TaskbarFlow 及其私有外观组件退出。**不要同时运行两个版本。**
2. 把新 ZIP 解压到新文件夹，或在退出旧版后覆盖原文件夹中的对应文件（不要在程序运行时覆盖 EXE）。直接双击新版 `TaskbarFlow.exe`；标题与侧栏版本应显示 **1.0.2**。如果看到的仍是旧界面，说明旧版还在运行，请完全退出旧版后重试。
3. 本地配置无需清空：1.0.2 沿用旧版的显隐、材质、规则与渲染组件缓存。界面主题升级后默认「跟随系统」，可在「设置与诊断 → 外观」或侧栏「切换深色 / 浅色」中调整。
4. 如果旧版或独立版 TranslucentTB 曾在资源管理器中留下旧外观组件，1.0.2 会在「外观服务」中显示「需要重启资源管理器」，点「修复透明（重启资源管理器）」并确认即可；具体见 [docs/故障排查.md](docs/故障排查.md)。
5. 如果你移动了整个文件夹，请在新位置重新勾选登录启动；放回原路径则原自启状态保持不变。

## 从源码构建

1.0.2 的源码位于仓库 `src/`；发布包内对应 `Source/TaskbarFlow-source.zip`（内容一致）。把源码解压到任意可写目录，在源码目录执行：

```bat
Build.cmd
```

`Build.cmd` 调用 Windows 自带的 64 位 C# 编译器，实际等价于：

```bat
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" -out:TaskbarFlow.exe @build.rsp
```

- **`-out:TaskbarFlow.exe` 必须写在 `@build.rsp` 之前**：`build.rsp` 里列着源文件，`csc` 要求输出选项位于源文件之前。1.0.2 已修正 `Build.cmd` 与该顺序。
- 若系统精简掉了 .NET Framework 编译器，可用 Visual Studio 或 .NET Framework 4.x SDK 的 `csc`，在源码目录执行：

  ```bat
  csc -out:TaskbarFlow.exe @build.rsp
  ```

- 构建全程离线：不联网、不调用包管理器、不需要还原依赖、不需要 Visual Studio、不改注册表、不安装任何软件。
- `build.rsp` 固定了 `-nologo`、`-target:winexe`、`-platform:x64`、`-optimize+`、**`-langversion:5`**（C# 5，不能使用字符串内插、`?.`、`nameof`、表达式体成员等更新语法）、Win32 资源、图标、8 个嵌入的渲染资源，以及显式列出的全部源文件（包含开发基准 `Bench.cs`）。**新增或删除 `.cs` 文件时必须同步修改 `build.rsp`。**
- 主程序已把 8 个原生外观资源嵌入 EXE，并在 `Assets.cs` 中内置 SHA-256 校验，所以**不必先编译原生后端**。只有需要重建上游原生渲染器时，才需要 `third_party/TranslucentTB-2026.4-source.zip`（发布包中为 `Source/TranslucentTB-2026.4-source.zip`）及相应的 Visual Studio、Windows SDK、vcpkg/NuGet 环境，按其上游开发流程操作。
- 重新编译出的 EXE 放在发布包的 `Runtime/` 旁，即可继续使用「打开离线运行库」入口。
- **开发基准（不是用户功能）**：源码包含 `Bench.cs`，构建后的 EXE 支持 `TaskbarFlow.exe --bench [报告.txt]`，用于复现本文「性能与流畅度」的数字。它会在测量期间真实驱动本机任务栏逻辑，仅面向开发者，见 [CONTRIBUTING.md](CONTRIBUTING.md)。
- 版本号位置、发布包清单、`SHA256.txt` 生成方法与 Release 建议见 [docs/构建与发布.md](docs/构建与发布.md)。

## 目录结构

```text
TaskbarFlow/
├─ README.md
├─ LICENSE                       # GNU GPL v3.0 全文
├─ CONTRIBUTING.md
├─ CHANGELOG.md
├─ .gitignore
├─ .gitattributes
├─ src/                          # 主程序源码（即发布包 Source/TaskbarFlow-source.zip 的内容）
│  ├─ Build.cmd
│  ├─ build.rsp
│  ├─ Program.cs                 # 入口、版本属性、--diagnose/--self-test/--ui-self-test/--bench 分发、单实例、Host 与托盘
│  ├─ Panel.cs                   # 控制中心主窗口、五个页面、页面缓存、主题应用与状态差量刷新
│  ├─ Controls.cs                # 主题调色板、轻量 StackPanel/WrapPanel、iOS 风格按钮/开关/下拉框、外观编辑器
│  ├─ Dialogs.cs                 # 窗口规则对话框、高级 JSON 对话框
│  ├─ Core.cs                    # 配置模型与校验、JSON 读写、颜色解析、显隐决策 Model.Decide
│  ├─ Shell.cs                   # Win32 桥、任务栏发现 Bar.Scan、WindowsBridge 显隐/兼容回退、重启资源管理器
│  ├─ Renderer.cs                # Windows 11 外观服务 AppearanceService（旧组件残留检测、释放/校验/启动原生组件）
│  ├─ Classic.cs                 # Windows 10 经典任务栏兼容路径 ClassicRenderer
│  ├─ Checks.cs                  # --self-test / --ui-self-test
│  ├─ Bench.cs                   # 开发用 --bench 微基准（不是用户功能）
│  ├─ Assets.cs / Version.cs     # 嵌入资源哈希清单与目标框架特性
│  ├─ Assets/                    # TaskbarFlow.ico、TaskbarFlow.manifest、TaskbarFlow.res、render/（8 个上游原生资源）
│  ├─ TranslucentTB.schema.json  # 上游外观配置架构（高级 JSON 参考）
│  ├─ 如何构建.txt
│  ├─ GPL-3.0.md
│  ├─ SmartTaskbar-MIT.txt
│  └─ 组件归属.txt
├─ docs/
│  ├─ 构建与发布.md
│  ├─ 故障排查.md
│  ├─ 功能与验证.txt
│  ├─ 测试记录.txt                # 1.0.2 --ui-self-test：72 项 PASS
│  ├─ 测试记录-核心.txt           # 1.0.2 --self-test：48 项 PASS
│  ├─ 性能基准-1.0.2.txt
│  ├─ 性能基准-1.0.1.txt          # 对照基线
│  └─ screenshots/                # overview-light/dark、appearance-light/dark、settings-light/dark、
│                                 # taskbar-transparent、legacy-1.0.1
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

**发布 ZIP 结构（1.0.2）**

```text
TaskbarFlow.exe             # 主程序（含嵌入的外观资源、图标与清单）
先读我.txt                  # 面向使用者的说明与更新步骤
SHA256.txt                  # 发布包校验清单（15 个文件，不含自身）
Runtime/                    # 可选离线依赖：vclibs-desktop-x64.appx、vclibs-uwp-x64.appx、
                            # winui-x64.appx、运行库说明.txt
Licenses/                   # GPL-3.0.md、SmartTaskbar-MIT.txt、组件归属.txt
Source/                     # TaskbarFlow-source.zip（1.0.2）、TranslucentTB-2026.4-source.zip、如何构建.txt
指南/                       # 功能与验证.txt、测试记录.txt、控制中心预览.png
```

发布包采用可直接运行的扁平布局；GitHub Release 附件另提供 `TaskbarFlow-1.0.2-win11-x64.zip`。仓库中的 `docs/screenshots/`、`docs/构建与发布.md`、`docs/故障排查.md` 等文档面向开发者与贡献者，不随发布 ZIP 分发。

## 工作原理与架构

```text
TaskbarFlow.exe（单实例：Local\TaskbarFlow.Desktop.1）
│
├─ Host（Program.cs）
│   ├─ 主题：Theme.Set(ResolveTheme) → MainPanel.ApplyTheme；跟随系统时约每 2 秒检查 AppsUseLightTheme
│   ├─ 托盘 NotifyIcon：单击打开、双击切换、右键菜单
│   ├─ Preferences（Core.cs）→ %LOCALAPPDATA%\TaskbarFlow\settings.json（原子写入，含 theme）
│   ├─ 修复透明 AskRepair → WindowsBridge.RestartExplorerAndRetry → 重启 Explorer 并重连
│   └─ MainPanel（Panel.cs）：五页缓存 + iOS 风格自绘控件（Controls.cs） + 状态差量刷新
│
├─ WindowsBridge（Shell.cs，实现 ISystemBridge）
│   ├─ 每约 150 ms 的宿主定时器驱动一次 Tick → Bar.Scan 发现并校验任务栏
│   ├─ 显隐决策 Model.Decide（Core.cs）→ 向真实任务栏窗口投递私有显隐消息
│   ├─ 需要时回退兼容模式 → 读写 Windows 自动隐藏开关
│   ├─ build ≥ 22000：AppearanceService（Renderer.cs）
│   │   ├─ ExplorerConflict：比对 Explorer 已加载的 TAP/Hooks 与内置摘要 → Blocked/「需要重启资源管理器」
│   │   ├─ 按哈希释放 8 个资源 → Job Object → 受控 TranslucentTB.exe 子进程
│   │   └─ 手动重启 Explorer 后约 1 秒内自动重试 Configure；或在确认后重启 Explorer 并重连
│   └─ build < 22000：ClassicRenderer（Classic.cs）→ 在主进程内设置经典任务栏材质
│
└─ %LOCALAPPDATA%\TaskbarFlow\
    ├─ settings.json                # 显隐偏好、退出策略、界面主题、外观场景、规则
    ├─ visibility-session.json      # 接管前的 Windows 自动隐藏状态
    ├─ renderer-2026.4-x64\         # 8 个释放后的原生资源 + 渲染器 settings.json
    └─ renderer-temp\               # 子进程的 TEMP/TMP 与渲染器日志
```

### 单实例与后台驻留

启动时先创建命名互斥量 `Local\TaskbarFlow.Desktop.1` 与激活事件 `Local\TaskbarFlow.Activate.1`。已有实例在运行时，新进程只触发激活事件并退出；已有实例收到事件后打开并置前控制中心。关闭窗口只隐藏窗体；托盘「退出 TaskbarFlow」或「概览 → 退出应用」才真正停止显隐、回收子进程并按退出策略恢复任务栏。

### 智能显隐（Shell.cs / Core.cs）

- `Bar.Scan` 综合 `SHAppBarMessage(ABM_GETTASKBARPOS)` 的官方位置、主/次任务栏窗口（`Shell_TrayWnd`、`Shell_SecondaryTrayWnd`）与 `EnumWindows` 候选，并按 Explorer/Shell 的进程属主关系校验句柄；只有经确认的真实任务栏窗口才会收到私有显隐消息，可疑句柄被拒绝并记录原因。
- 每块屏幕的任务栏按停靠边归一化出“任务栏槽位”，再用 `Model.Decide` 结合鼠标位置、系统弹出界面、桌面状态、前景窗口是否有效、是否与槽位相交、是否处于“减少反复弹出”的保留状态，得出「显示 / 收起 / 保持」。
- 若 Explorer 拒绝消息，或在约 2.3 秒内持续不响应，程序切换到系统兼容模式：直接调用系统自动隐藏开关并等待其生效，不再依赖私有消息。
- 检测到独立版 SmartTaskbar 正在运行时，显隐部分主动让出并在状态栏说明，不结束对方进程。

### 任务栏外观（Windows 11，Renderer.cs）

1. **配置模型**：外观设置沿用 TranslucentTB 的原生配置结构（`desktop_appearance`、`visible_window_appearance`、…、`battery_saver_appearance`、`rules`、`ignored_windows`、`verbosity` 等），由主程序校验并规范化后交给渲染器；`hide_tray` 与 `disable_saving` 由宿主强制为 `true`，避免出现第二个托盘或竞争写入配置。面板文案注明「渲染器自己不保存、不额外显示托盘」。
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
4. **旧组件残留预检（1.0.2）**：`AppearanceService.ExplorerConflict()` 检查 Shell 任务栏所属的 `explorer.exe` 已加载模块，只关注 `ExplorerTAP.dll` 与 `ExplorerHooks.dll`：读取模块对应文件并计算 SHA-256，与内置摘要比较；文件缺失或摘要不一致即视为旧版残留，其他模块忽略。资源管理器无法检查时不猜测，继续正常流程。发现残留时进入 `blocked` 状态，状态显示「需要重启资源管理器」、不启动子进程；如果组件已经启动后以退出码 1 退出，会再次检查，仍有残留时同样给出带退出码的「需要重启资源管理器」提示。
5. **受控启动**：顺序为 原版 TranslucentTB 互斥量检查（`344635E9-9AE4-4E60-B128-D53E25AB70A7`）→ 运行库检查 → 旧组件残留预检 → 释放并写入组件 `settings.json` → 创建 Job Object（关闭即回收）→ 以 `renderer-2026.4-x64` 为工作目录、`TEMP`/`TMP` 指向 `renderer-temp` 启动 `TranslucentTB.exe`。原版正在运行时程序只提示，不启动私有组件、不结束对方。任务管理器中能看到 `TranslucentTB.exe` 是正常现象，它没有独立托盘或第二套操作入口。
6. **运行期更新**：场景或规则变化时只重写组件目录中的 `settings.json`；「预览 5 秒」使用独立的临时配置，不改写已保存的场景；「重置动态状态」向渲染器发送其原生刷新消息。
7. **修复透明（1.0.2）**：`NeedsExplorerRestart` 为真时，主界面在「概览 → 外观服务」与「设置与诊断 → 运行诊断」显示「修复透明（重启资源管理器）」按钮。点击后弹出确认框，说明将重启资源管理器且已打开的文件资源管理器窗口会关闭；确认后 `WindowsBridge.RestartExplorerAndRetry` 先停止外观服务，再结束持有任务栏的旧 `explorer.exe`，等待新的 `Shell_TrayWnd` 出现（最长约 12 秒，必要时在约 2.5 秒后主动启动 `%WINDIR%\explorer.exe`），随后重新配置并接管外观。若未能在超时内确认新资源管理器启动，会保留修复按钮并提示手动重启资源管理器或电脑。用户自行重启资源管理器时，处于 `blocked` 状态的外观服务会以约 1 秒为间隔探测冲突是否消失，消失后自动重试接管，无需再点按钮。
8. **停止与异常**：退出时先向渲染器发关闭消息，超时后结束进程并关闭 Job Object；如果渲染器提前退出，状态区会显示「外观组件已退出」及真实**退出码**，退出码 1 时提示检查旧组件残留或运行库（旧组件残留按第 4、7 步处理）。
9. **运行库检查**：启动前按 Microsoft 包系列名、版本与 x64/neutral 架构核对 `Microsoft.VCLibs.140.00`、`Microsoft.UI.Xaml.2.8`，以及 Desktop 运行库（已安装的 UWPDesktop 包或系统目录中的 `msvcp140.dll`、`msvcp140_atomic_wait.dll`、`vcruntime140.dll`、`vcruntime140_1.dll`）。缺失项会列在「外观服务」与「设置与诊断」里，程序本身不会自动安装任何包。

### 控制中心界面层（1.0.2）

- **页面缓存**：`MainPanel` 保存五个 `pageViews`。`Navigate` → `ShowPage` 只在某页首次访问时构建它，之后隐藏其他页、显示目标页；设置、导入、恢复默认等整体替换配置时才使缓存失效并重建。
- **主题**：`Theme` 静态类保存浅色 / 深色调色板；`Host` 启动时按 `theme` 解析初始主题，切换主题时更新 `Theme`、让主窗体重绘并 `ApplyTheme` 重建页面；`跟随系统` 时读取当前用户 `AppsUseLightTheme` 并约每 2 秒检查一次；`Ui.DarkTitle` 通过 `DwmSetWindowAttribute` 为主窗口与两个对话框启用深色标题栏。
- **自绘控件**：`Controls.cs` 定义 `StackPanel`、`WrapPanel`、`PillButton`、`SwitchBox`、`IosComboBox`、`NavButton` 等轻量控件，保留可访问性角色 / 名称；`LookEditor` 对拖动中的不透明度滑杆做 70ms 合并节流，松手提交最终值。`Ui.F` 按字号与字重缓存字体。
- **状态刷新**：`RefreshStatus` 通过标签集合只更新变化的文本；状态标签是固定高度，修复按钮仅在 `NeedsExplorerRestart` 变化时切换可见性，避免整页重新布局。

### Windows 10 经典路径（Classic.cs）

当 Windows build 低于 22000 时，不启动只适用于 Windows 11 的便携渲染组件，而由主进程内的 `ClassicRenderer` 处理：以相同的外观场景优先级与窗口规则为各块任务栏挑选样式，通过 `SetWindowCompositionAttribute` 应用强调色/材质，并接管经典任务栏的“显示桌面”按钮状态；若检测到另一个外观工具正在运行则让出。此路径不需要 WinUI 2 运行库。

> 经典兼容、ExplorerPatcher 与 RoundedTB 的组合未做实机兼容性验证，不列为已验证环境。

## 故障排查（摘要）

更完整的原因分析与步骤见 [docs/故障排查.md](docs/故障排查.md)。

- **外观服务显示「需要重启资源管理器」（旧外观组件残留）**
  旧版 TranslucentTB / 旧版 TaskbarFlow 注入到资源管理器中的 `ExplorerTAP.dll` 或 `ExplorerHooks.dll` 仍被加载时，新版组件无法接管。1.0.2 会提前检测并在「概览 → 外观服务」和「设置与诊断 → 运行诊断」显示「**修复透明（重启资源管理器）**」按钮：点击并确认即可重启资源管理器并自动重连（已打开的文件资源管理器窗口会关闭，其他程序不受影响）。也可以手动在任务管理器重启「Windows 资源管理器」或重启电脑，程序会在约 1 秒内自动重试接管。详见 [docs/故障排查.md](docs/故障排查.md)。
- **外观服务显示「外观组件已退出，组件退出码：1」**
  若同时提示旧组件残留，按上一条修复；否则依次检查旧版 TranslucentTB 是否在运行、运行库是否缺失、Windows 安全通知或安全软件是否拦截，然后点「重试外观」。1.0.1 及更早版本没有程序内检测，需要手动重启资源管理器。
- **提示「缺少 Windows 运行库」**
  在「设置与诊断」查看列出的缺失项，点「打开离线运行库」打开发布包的 `Runtime/`，用 Windows 的「应用安装程序」依次安装所缺的微软 x64 包（顺序与版本见其中的 `运行库说明.txt`），完成后点「重试外观」。如果已有更高版本无需覆盖；如果组织策略不允许，请联系管理员，不要绕过签名或安全功能。
- **提示「原 TranslucentTB 正在运行」或显隐让出**
  独立版 TranslucentTB 或 SmartTaskbar 仍在运行。TaskbarFlow 不会结束其他程序：请从它们各自的托盘菜单退出（并取消其自启动），再点「重试外观」。不要同时运行两款 TaskbarFlow 版本。
- **想改浅色 / 深色界面，或跟随系统没生效**
  「设置与诊断 → 外观 → 主题」可选跟随系统、浅色、深色；侧栏底部「切换深色 / 浅色」可快速在明确的浅色与深色间切换。主题只影响控制中心，不改变任务栏材质；跟随系统读取的是 Windows 的“应用”深浅色设置（`AppsUseLightTheme`），不是任务栏或“Windows 模式”的颜色。
- **移动文件夹后开机没有自启动**
  登录启动项记录的是勾选时的 EXE 完整路径。移动后请在「设置与诊断」中重新勾选「登录 Windows 时自动启动（后台）」。
- **只读诊断命令**（不修改系统，只写报告）：

  ```text
  TaskbarFlow.exe --diagnose "%TEMP%\TaskbarFlow-system.txt"
  ```

  报告含 Windows build、任务栏发现数量与诊断详情、系统自动隐藏状态、当前文件是否登记为登录启动项、运行库检查结果，以及资源管理器中是否仍驻留旧外观组件（该行会给出旧 DLL 的路径，公开分享前请自行检查）。

## 隐私与安全

- **不联网**：主程序源码不含网络请求、遥测或自动更新逻辑；运行与构建都不需要联网。程序不下载任何内容。
- **不需要管理员权限**：清单声明 `asInvoker`，不注册服务、驱动或系统级安装，不写 `Program Files` 或系统目录。
- **本地数据只写入当前用户目录** `%LOCALAPPDATA%\TaskbarFlow\`：
  - `settings.json`：你的显隐偏好、退出策略、界面主题（`theme`）、外观场景与窗口规则；
  - `visibility-session.json`：接管前的系统自动隐藏状态，用于退出时恢复；
  - `renderer-2026.4-x64\`：释放出的 8 个原生组件文件与渲染器配置；
  - `renderer-temp\`：外观子进程的临时目录与渲染器日志。
  - 状态快照、诊断报告、导出的备份只写入你通过对话框指定的位置。
- **只读的注册表访问**：界面主题为「跟随系统」时，程序读取 `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` 的 `AppsUseLightTheme` 来判断系统深浅色，不会修改系统主题。检查资源管理器已加载的组件时，只读取 `explorer.exe` 的模块列表与对应 DLL 文件的哈希。
- **唯一可选写入的注册表位置**：勾选「登录 Windows 时自动启动（后台）」时，写入
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下名为 `TaskbarFlow` 的值，数据为 `"<当前 TaskbarFlow.exe 完整路径>" --tray`；取消勾选即删除。仅当前用户生效。
- **会按你的选择修改的系统设置**：显隐接管期间会读写任务栏自动隐藏状态（退出时按策略恢复）；只有你手动切换时才修改系统菜单动画；**只有你点击「修复透明（重启资源管理器）」并在确认框选择「是」后，程序才会重启 Windows 资源管理器**（这将关闭已打开的文件资源管理器窗口，其他程序不受影响）。程序不会自动重启资源管理器。
- **不代管其他程序**：不卸载、不结束、不搬移独立版 TranslucentTB 或 SmartTaskbar（在上述经确认的资源管理器修复流程之外），不自动安装运行库，不修改其他程序的文件或设置。
- **诊断信息**：`--diagnose` 报告与程序内保存的状态快照不包含窗口标题；`--diagnose` 中“是否仍驻留旧外观组件”一行会包含旧 DLL 的文件路径（可能带有用户目录），公开分享前请检查。渲染器日志默认只保存在本机私有目录，级别可在界面调整。
- **安全提示**：不要为了安装运行库或让程序运行而关闭 Defender、SmartScreen 或组织安全策略。

## 已知限制与验证边界

### 1.0.2 已完成的验证

- **自检**：`--self-test` 执行 **48 项核心断言**；`--ui-self-test` 共 **72 项 PASS**（含 48 项核心断言，不重复相加）。界面自检在隔离图形会话中操作设置窗口、按钮、下拉框、滑条、主题切换、模态规则编辑器及退出 / 再次激活，并验证了页面缓存复用、深色 / 浅色 / 跟随系统主题的持久化、旧外观组件残留检测与一键修复的边界。自检把系统边界替换为测试替身，不改动真实注册表、登录启动、任务栏或真实渲染器。记录见 [docs/测试记录.txt](docs/测试记录.txt)（72 项）与 [docs/测试记录-核心.txt](docs/测试记录-核心.txt)（48 项；发布包内为 `指南/测试记录.txt`）。
- **性能基准**：见 [性能与流畅度](#性能与流畅度)；原始数据在 [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) 与 [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt)。界面基准使用 `FakeBridge` 测试替身。
- **实机验证（Windows 11 专业版 build 26300 x64，真实 `explorer.exe`）**
  1. **透明修复**：资源管理器已加载旧版 `ExplorerTAP.dll`（`%TEMP%\TranslucentTB\ExplorerTAP.dll`，2025-04-23，550256 字节）时，内置 `TranslucentTB.exe` 弹出模态“需要重启资源管理器”框并以退出码 1 退出，任务栏保持不透明；重启资源管理器后，新版组件成功运行（资源管理器加载新版 `ExplorerTAP.dll`，TAP API v4），任务栏恢复透明（见 [taskbar-transparent.png](docs/screenshots/taskbar-transparent.png)）。1.0.2 的启动前预检、`修复透明（重启资源管理器）` 一键修复，以及手动重启资源管理器后约 1 秒内自动重试接管，均已在该环境验证。
  2. **深色模式与界面**：深色 / 浅色 / 跟随系统切换正常（本机系统为深色，`AppsUseLightTheme=0`），DWM 深色标题栏正常，五页导航与滚动正常；界面截图见 `docs/screenshots/`。

### 尚未实机验证与已知限制

- **尚未实机验证**：Windows 10 x64 的经典任务栏兼容路径；Explorer 多屏实际显隐；注销再登录后的真实开机启动项与系统弹窗；物理屏幕高 DPI；以及与 ExplorerPatcher、RoundedTB 等第三方工具的组合。
- 除本次验证的透明修复与界面主题外，其余外观材质细节（模糊、亚克力、上缘细线、显示桌面按钮等）在不同 Windows 版本与任务栏上的表现仍可能不同；“系统默认”材质不着色。界面自检与性能基准不能替代所有真实设备的观感与兼容性验证。
- 性能数字来自单台本机（Windows 11 build 26300、12 逻辑核），不代表所有机器；实际观感还受系统负载、显卡与 DPI 等影响。
- 不提供 ARM64 或 32 位原生构建。
- 旧外观组件残留导致的任务栏不透明已在 1.0.2 中提供程序内检测与一键修复；若修复失败或未出现按钮，请按 [docs/故障排查.md](docs/故障排查.md) 手动处理并反馈。

## 许可证与第三方归属

- **TaskbarFlow**：本交付新增的主程序及其源代码以 **GNU General Public License v3.0** 发布。全文见仓库根目录 `LICENSE`、`licenses/GPL-3.0.md`（发布包中为 `Licenses/GPL-3.0.md`）。本程序无任何担保。
- **SmartTaskbar 1.4.5**：Copyright (c) 2018–2021 ChanpleCai，MIT 许可。显隐行为的设计参考来自该版本源码，TaskbarFlow 以自己的代码实现，未捆绑原 `SmartTaskbar.exe`；完整 MIT 声明随附（`licenses/SmartTaskbar-MIT.txt`，发布包为 `Licenses/SmartTaskbar-MIT.txt`）。
  <https://github.com/ChanpleCai/SmartTaskbar>
- **TranslucentTB 2026.4**：Copyright 归 TranslucentTB 作者及贡献者所有（包括 ethanhs、sylveon、MrAksel、denosawr 等）；上游原图标作者 dAKirby309，TaskbarFlow 主图标由本项目另行绘制。Windows 11 专用原生渲染资源取自该版本官方 **portable-x64** 发布包，**未经修改**；上游为 GPLv3，完整原始源码随附在 `third_party/TranslucentTB-2026.4-source.zip`（发布包中为 `Source/TranslucentTB-2026.4-source.zip`）。上游使用的 spdlog、WIL、RapidJSON、Member Thunk 等依赖的归属见原项目及其依赖清单。原始发布 ZIP 的 SHA-256：`7c0007cc1a1a1f6a3124fee3551fc3653a301d3162aeba78ed9ecf4cdd16aea3`。
  <https://github.com/TranslucentTB/TranslucentTB/releases/tag/2026.4>
- **Microsoft.VCLibs / Microsoft.UI.Xaml**：`runtime/`（发布包 `Runtime/`）中三个 `.appx` 是 Microsoft Corporation 的独立 Windows 框架包，发布者、清单与签名均未改动，遵循其原有条款，不随本项目更改许可。
- 许可不暗示任何组织或上游作者对本项目的背书。完整归属见 `licenses/组件归属.txt`（发布包为 `Licenses/组件归属.txt`）。

## 参与贡献

欢迎反馈问题与提交改进。构建方式、C# 5 / .NET Framework 4.8 代码约束、主题与界面约定、提交前自检命令与 PR 要求见 [CONTRIBUTING.md](CONTRIBUTING.md)。

| 文档 | 内容 |
| --- | --- |
| [CONTRIBUTING.md](CONTRIBUTING.md) | 如何构建、代码风格、自检与 `--bench`、PR 要求 |
| [docs/构建与发布.md](docs/构建与发布.md) | 离线构建、版本号位置、发布包清单、`SHA256.txt` 生成、GitHub Release 建议 |
| [docs/故障排查.md](docs/故障排查.md) | 运行库缺失、旧组件残留与修复透明、程序冲突、主题、自启动、诊断命令 |
| [docs/功能与验证.txt](docs/功能与验证.txt) | 功能对照、验证边界、五分钟实机验收步骤 |
| [docs/测试记录.txt](docs/测试记录.txt) / [docs/测试记录-核心.txt](docs/测试记录-核心.txt) | 1.0.2 界面自检（72 项）与核心自检（48 项）原始输出 |
| [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) / [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt) | 1.0.2 性能基准与对照基线 |
| [CHANGELOG.md](CHANGELOG.md) | 版本变更记录（1.0.2 正式发布与 1.0.1 历史基线） |
