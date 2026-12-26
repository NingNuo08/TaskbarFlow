# TaskbarFlow

**Taskbar Control Center for Windows 11 x64** — smart taskbar visibility and taskbar appearance in one tray application.

Current version: **1.0.3** (2026-12-26) ｜ Platform: **Windows 11 x64** ｜ License: **GPL-3.0**

English ｜ [简体中文](README.md)

TaskbarFlow lets the taskbar give up space when it covers a window, stay out of the way when needed, and independently choose material, colour and transparency for the desktop, normal windows, maximized windows and system surfaces. The whole tool is one `TaskbarFlow.exe`, one control center, one tray icon and one set of user preferences.

**Highlights of 1.0.3**: a switchable Simplified Chinese / English UI with a `language` preference; background (asynchronous) transparency repair with a startup watchdog and an exit-code-1 repair fallback; dark-mode finishing touches (themed tray menu, self-drawn message dialogs, self-drawn HSV colour picker and in-place theme switching); the 150 ms visibility poll moved off the UI thread; keyboard scrolling, system-DPI-scaled custom metrics and MSAA accessibility roles; plus a single version source, a GitHub Actions build workflow and the `--shots` / `--soak` developer commands.

## Screenshots

![TaskbarFlow 1.0.3 control center — Overview in English, dark theme](docs/screenshots/overview-en-dark.png)

> The 1.0.3 control center: iOS-style rounded cards, pill buttons and switches; light and dark palettes; Simplified Chinese and English interfaces. Unless noted otherwise, UI screenshots are rendered offscreen by the application's own `--shots` command at 100% DPI. [taskbar-transparent.png](docs/screenshots/taskbar-transparent.png) is a real Windows 11 taskbar screenshot from a 1.0.3 run.

**English UI (dark theme)**

| Overview | Settings |
| --- | --- |
| <img src="docs/screenshots/overview-en-dark.png" alt="TaskbarFlow control center Overview page in English, dark theme" width="440"> | <img src="docs/screenshots/settings-en-dark.png" alt="TaskbarFlow control center Settings page in English, dark theme" width="440"> |
| **Appearance** | **Rules** |
| <img src="docs/screenshots/appearance-en-dark.png" alt="TaskbarFlow Appearance page in English, dark theme" width="440"> | <img src="docs/screenshots/rules-en-dark.png" alt="TaskbarFlow Rules page in English, dark theme" width="440"> |

**Simplified Chinese UI (light / dark)**

![TaskbarFlow 1.0.3 control center — Overview in Simplified Chinese, light theme](docs/screenshots/overview-light.png)

| Overview · dark | Appearance · light |
| --- | --- |
| <img src="docs/screenshots/overview-dark.png" alt="控制中心概览页（深色主题）" width="440"> | <img src="docs/screenshots/appearance-light.png" alt="控制中心外观场景页（浅色主题）" width="440"> |
| **Appearance · dark** | **Rules · light** |
| <img src="docs/screenshots/appearance-dark.png" alt="控制中心外观场景页（深色主题）" width="440"> | <img src="docs/screenshots/rules-light.png" alt="控制中心窗口规则页（浅色主题）" width="440"> |
| **Rules · dark** | **Settings · light** |
| <img src="docs/screenshots/rules-dark.png" alt="控制中心窗口规则页（深色主题）" width="440"> | <img src="docs/screenshots/settings-light.png" alt="控制中心设置与诊断页（浅色主题）" width="440"> |
| **Settings · dark** | **Taskbar after transparency was restored (real desktop)** |
| <img src="docs/screenshots/settings-dark.png" alt="控制中心设置与诊断页（深色主题）" width="440"> | <img src="docs/screenshots/taskbar-transparent.png" alt="Windows 11 taskbar with transparency restored, wallpaper showing through" width="440"> |

**Self-drawn dialogs and controls (dark theme)**

| Rule editor (Simplified Chinese) | Rule editor (English) |
| --- | --- |
| <img src="docs/screenshots/ruledialog-dark.png" alt="Window appearance rule editor in Simplified Chinese, dark theme" width="360"> | <img src="docs/screenshots/ruledialog-en-dark.png" alt="Window appearance rule editor in English, dark theme" width="360"> |
| **Self-drawn HSV colour picker** | **Self-drawn message dialog (English)** |
| <img src="docs/screenshots/colorpicker-dark.png" alt="Self-drawn HSV colour picker with hue, saturation, brightness sliders and hex input" width="340"> | <img src="docs/screenshots/messagedialog-en-dark.png" alt="Self-drawn message dialog with pill-shaped OK and Cancel buttons" width="360"> |

The Screenshots section of the [Simplified Chinese README](README.md#界面预览) shows the same set of 1.0.3 images. The legacy 1.0.1 UI is preserved at [docs/screenshots/legacy-1.0.1.png](docs/screenshots/legacy-1.0.1.png).

## Contents

- [Features](#features)
- [Performance and responsiveness](#performance-and-responsiveness)
- [System requirements](#system-requirements)
- [Quick start](#quick-start)
- [Building from source](#building-from-source)
- [Repository layout](#repository-layout)
- [How it works](#how-it-works)
- [Troubleshooting (summary)](#troubleshooting-summary)
- [Privacy and security](#privacy-and-security)
- [Known limitations and verification boundaries](#known-limitations-and-verification-boundaries)
- [License and third-party attribution](#license-and-third-party-attribution)
- [Contributing](#contributing)

## Features

### Smart visibility

The visibility logic is designed with reference to SmartTaskbar 1.4.5 and implemented independently in TaskbarFlow's own C# code. **The original `SmartTaskbar.exe` is neither bundled nor started.**

- **Four modes**: Follow Windows, **Smart auto-hide** (default), Always show, System auto-hide.
  - **Follow Windows** hands control back to Windows entirely.
  - **Smart auto-hide** tucks the taskbar away when the foreground window intersects the taskbar area, and brings it back on the desktop or once the overlap is gone.
  - **Always show** keeps the taskbar visible; **System auto-hide** keeps it hidden.
- **Details**
  - Hovering the pointer over the taskbar never forces it to hide.
  - Shell surfaces — desktop, Start, Search, Task view, notification area and thumbnails — take priority and are not pushed under by an overlapping window.
  - Primary and secondary taskbars, all four docking edges (top / bottom / left / right) and multi-monitor layouts with negative coordinates are supported. Each monitor is judged independently from its own foreground window by default; a window on another monitor does not hide this taskbar.
  - Touching edges do not count as overlap; with no valid foreground window the current state is held rather than flickering.
- **Reduce pop-up flicker** (on by default): remembers large windows that recently covered the taskbar so switching to a small window does not immediately pop the taskbar back; closing, minimizing or moving the large window releases it.
- **Compatibility mode**: toggles Windows' own auto-hide setting directly, so Windows applies it to every monitor; work areas may be rearranged when it switches. If Explorer rejects private visibility messages or does not respond within about 2.3 seconds, TaskbarFlow falls back to this mode automatically; it can also be enabled manually under **Visibility**.
- **Exit policy**: Restore previous setting (default), Show taskbar on exit, or Keep current state. The auto-hide state captured before takeover is stored in `visibility-session.json` so it can be restored after an abnormal exit.
- **Windows menu-animation switch**: the original project's system-wide menu animation option. TaskbarFlow never changes it on startup; it is only written when you toggle it explicitly.
- **Background polling (1.0.3)**: the ~150 ms visibility poll runs on a dedicated background thread, `TaskbarFlow visibility poll`, instead of the UI thread. `Bar.Scan` still runs about once every 1.2 seconds and forces an immediate rescan on the next tick when a taskbar handle becomes invalid or no taskbar is found.

### Taskbar appearance in seven scenes

Scenes are evaluated in this priority order:

**Battery saver > Task view > Start menu > Search > Maximized window > Normal window > Desktop**

- **Seven scenes**: Desktop, Normal window, Maximized window, Start menu, Search, Task view, Battery saver. Each scene can be enabled or disabled individually (Desktop is the fallback scene). Normal-window and Maximized-window scenes can additionally layer window rules.
- **Five materials**: System default, Opaque, Clear, Blur, Acrylic. Results can differ between Windows versions and taskbars; “System default” does not tint the taskbar.
- **Colour and opacity**: colour is `#RRGGBBAA`, where the last two digits are opacity (`00` fully transparent, `FF` opaque). Pick a colour with the self-drawn picker, type a hex value directly, or drag the opacity slider.
- **Self-drawn HSV colour picker (1.0.3)**: replaces the native colour dialog and follows the light / dark theme. It provides hue, saturation and brightness sliders with numeric steppers, a live colour preview, hex input and “Apply hex”. It intentionally supports sliders + hex only — there is no eyedropper.
- **Blur radius**: available for Blur and Acrylic, range 0–750; disabled for other materials.
- **Per-scene switches**: taskbar top line (Windows 11) and Show desktop button (classic taskbar).
- **Preview 5 s**: temporarily applies the selected scene's style to the taskbar for five seconds (or until “End preview”); previews never overwrite saved scenes or their priority.
- **Configuration and migration**
  - Export / import a TaskbarFlow backup (visibility, theme, language, scenes and rules; Windows login startup is not migrated).
  - Import a native TranslucentTB `settings.json`: JSONC comments and trailing commas are supported; only appearance is migrated, while saved visibility, theme and language are kept.
  - Advanced JSON editor with validation; an invalid configuration never replaces the current settings.
  - “Temporary changes for this session only (not saved)” for experiments; unticking it commits the changes.
  - Reset to defaults.
- **Logging and diagnostics**: renderer log level (Trace / Debug / Info / Warning / Error / Critical / Off), open latest log, save status snapshot, reset dynamic state, rebuild engine & cache, open local data folder.

### Transparency repair, asynchronous execution and startup watchdog (1.0.2, enhanced in 1.0.3)

- **Root cause**: if an older `ExplorerTAP.dll` / `ExplorerHooks.dll` is still loaded in Windows Explorer — typically left behind by an older TranslucentTB or TaskbarFlow injection — the bundled appearance engine cannot take over and the taskbar stays opaque.
- **Pre-flight check (since 1.0.2)**: before starting the engine, TaskbarFlow compares the SHA-256 of `ExplorerTAP.dll` and `ExplorerHooks.dll` loaded by Explorer with the bundled resources. When a stale module is found the engine is not started; the UI shows **Explorer restart required** and exposes **Fix transparency (restart Explorer)** under Overview → Appearance service and Settings → Runtime diagnostics.
- **Asynchronous one-click repair (1.0.3)**: after you confirm in the self-drawn dialog, a background thread named `TaskbarFlow repair` restarts Windows Explorer and reconnects the appearance engine. The UI thread is no longer blocked (the synchronous repair in 1.0.2 could leave the window unresponsive for up to about 12 seconds). While the repair runs, the panel is temporarily disabled, the wait cursor is shown and notices such as “Restarting Windows Explorer — please wait…” appear, preventing duplicate operations; the panel is re-enabled when it finishes. The taskbar and desktop briefly disappear and come back, **open File Explorer windows close**, and other programs are unaffected. On success the service reads **Native appearance running** and the taskbar becomes transparent or shows the chosen material.
- **Startup watchdog (1.0.3)**: after the engine starts, if an upstream modal dialog (`#32770`) is present for 2.5 seconds, or no `TrayWindow` appears within 15 seconds, TaskbarFlow ends that child process, reports **Appearance engine blocked by a dialog** or **Appearance engine startup timed out**, and shows the repair button instead of sitting at “Starting engine” forever.
- **Exit-code-1 button fallback (1.0.3)**: even when the pre-flight check found no stale `ExplorerTAP.dll` / `ExplorerHooks.dll`, an appearance engine that exits with code 1 now sets `RepairSuggested`, shows **Fix transparency (restart Explorer)** and suggests checking for stale modules or a missing runtime.
- **Manual restart still recovers automatically**: while the state is **Explorer restart required**, restarting Windows Explorer manually (Task Manager → Windows Explorer → Restart) or rebooting makes TaskbarFlow retry within about one second — no button press needed.
- **What has actually been verified on real hardware**: the stale-component opacity failure and the one-click Explorer-restart repair path were reproduced and verified in 1.0.2 on Windows 11 Pro build 26300 x64 with a real `explorer.exe`. In 1.0.3 the final build was verified running on real hardware with a persistent renderer and a transparent taskbar; the stale-TAP conflict was **not** re-triggered on hardware in 1.0.3. The 1.0.3 changes make the repair asynchronous and add the watchdog / exit-code fallback; those state machines are covered by self-tests under the simulated boundary. See [Known limitations and verification boundaries](#known-limitations-and-verification-boundaries) and the troubleshooting guide (Simplified Chinese) [docs/故障排查.md](docs/故障排查.md).

### Window rules

- Three rule lists: **Normal window rules**, **Maximized window rules**, **Ignored windows**.
- **Match by**
  - **Process name**: the file name including `.exe`, case-insensitive.
  - **Window class**: exact match.
  - **Window title**: matches when it contains the given fragment.
- If several rules match a window, the order is **window class → process name → window title**, first match wins.
- Each appearance rule can set material, colour, opacity, blur radius, top line and Show desktop button, and can enable a separate style under the **Inactive** tab (“Use a different style when inactive”).
- Ignoring a window affects appearance scenes only and never disables smart visibility.
- Rules only take effect when the corresponding appearance scene is enabled.

### Control center and system tray

- **Single instance**: launching `TaskbarFlow.exe` again only brings up the existing control center, never a second copy, even if the tray icon is hidden.
- **Closing is not quitting**: closing the window just hides it. Use **Overview → Quit** or the tray menu **Quit TaskbarFlow** to exit completely.
- **Tray icon**
  - Single click: open the control center.
  - Double click: toggle between **Always show** and **System auto-hide**.
  - Right-click menu (themed and localised since 1.0.3): **Open control center**, **Toggle show / auto-hide**, **Quit TaskbarFlow**.
  - The icon can be hidden under Settings; start `TaskbarFlow.exe` again to bring the control center back.
- **Five pages**: Overview, Visibility, Appearance, Rules, Settings.
- **Optional login startup (off by default)**: ticking “Start TaskbarFlow in the background when I sign in to Windows” writes a per-user startup entry only and needs no administrator rights; unticking removes it. When launched at login with `--tray`, hidden pages are not prewarmed until the control center is opened for the first time.

### Languages and the English UI (new in 1.0.3)

- **Three language modes**: Follow system (default), Simplified Chinese, English. They live on the first card, **Language**, under Settings.
- **How “Follow system” works**: at startup or when you change the option, TaskbarFlow checks the current Windows UI language — Chinese uses Simplified Chinese, any other language uses English. Older settings files or backups without a `language` field are read as Follow system. You can always pin Simplified Chinese or English in the UI regardless of Windows' language.
- **Immediate and persistent**: switching updates navigation, page titles, every card / button / description, status and discovery messages, appearance-engine states and details, missing-runtime and repair texts, the tray menu and tooltip, message dialogs, the colour picker, rule editor, advanced JSON dialog, errors / confirmations and option names (scenes, materials, visibility modes, exit policies, filter types, log levels, theme, language). The choice is written to `settings.json` immediately; no restart is needed.
- **English UI**: the window title becomes `TaskbarFlow · Taskbar Control Center`, and navigation reads Overview / Visibility / Appearance / Rules / Settings. See the English screenshots above.
- **Storage and compatibility**: `language` is stored at the top level of `settings.json` as `"system"`, `"zh"` or `"en"`; invalid values are rejected on import. The `--diagnose` report keeps its English technical format regardless of the UI language. Status snapshot field names stay English while dynamic status texts follow the current UI language.
- **Developer interface**: UI strings are provided through `L.S("中文","English")` / `L.F(...)`; new user-visible text must supply both languages (see [CONTRIBUTING.md](CONTRIBUTING.md)).

### Dark mode, self-drawn dialogs and iOS-style UI (since 1.0.2, finished in 1.0.3)

- **iOS-style interface**: rounded cards, pill buttons, iOS-style switches (green when on), a blue selected pill in the sidebar, and self-drawn drop-downs, opacity sliders, numeric steppers, scroll bars, list headers and navigation items — all double-buffered so dark mode no longer shows white native combo edges, scroll bars or list headers. Fonts are reused by point size / style (font cache) and colours come from the theme palette.
- **Three themes**: Follow system (default), Light, Dark. Choose under **Settings → Appearance → Theme**, or use the sidebar button **Toggle dark / light** to switch between explicit light and dark.
- **Follow system**: uses the Windows “app” light/dark setting (`AppsUseLightTheme` for the current user) and follows runtime system changes automatically (checked about every 2 seconds).
- **Dark title bar**: in dark mode the main window, window rule dialog and advanced JSON dialog use the DWM dark title bar.
- **1.0.3 finishing touches**
  - **Themed tray menu**: a custom `ThemeMenuColors` table paints the tray context menu to match light / dark instead of showing a bright system menu.
  - **Self-drawn message dialogs**: all confirmation / information prompts use `MessageDialog` painted in the current theme with pill OK / Cancel buttons; fatal startup errors use it too (falling back to a system MessageBox only if the themed dialog itself cannot be created).
  - **Self-drawn HSV colour picker**: `ColorPickerDialog` replaces the native `ColorDialog`, with hue / saturation / brightness sliders, live preview and hex input.
  - **In-place theme switching**: switching themes no longer disposes and rebuilds pages; it walks the cached pages, updates semantic colours (via `Tag` roles) and repaints, keeping the same control instances (asserted by self-tests). The theme-switch benchmark dropped from 164.68 ms to 23.44 ms per call.
  - **Deferred while hidden**: changing the theme while the window is hidden only marks it dirty and applies it on the next open; `--tray` login startup does not prewarm hidden pages.
- **Scope**: the theme affects the control center only; taskbar material is still configured under Appearance.
- **Storage and compatibility**: `"theme": "system" | "light" | "dark"` in `settings.json`; 1.0.1 backups or backups missing `theme` are read as Follow system, and invalid values are rejected on import.
- **Known visual boundary**: native Windows file dialogs used for open / save / import / export / snapshot (`OpenFileDialog` / `SaveFileDialog`) follow the **system** appearance and are deliberately not forced dark or themed by TaskbarFlow.

### Keyboard scrolling, DPI scaling and accessibility (new in 1.0.3)

- **Keyboard scrolling**
  - With focus in the main view, `PageUp` / `PageDown` / `Home` / `End` scroll the page; these keys are not intercepted while focus is in a `TextBox` or similar text input.
  - The mouse wheel and dragging the self-drawn scroll bar work as before. The custom drop-down (`SelectBox`) supports arrow keys, Space, Enter and type-first-letter jumping; drop-downs and steppers mark the wheel event handled so the page does not scroll at the same time.
- **System-DPI scaling**
  - The main window and all dialogs use `AutoScaleMode.None`; `Ui.InitDpi()` computes `Ui.Scale` from the system DPI at startup. All custom metrics — cards, buttons, switches, drop-downs, sliders, steppers, scroll bars, list column widths, padding and icons — are scaled through `Ui.S()` / `Ui.SF()`, while fonts stay in points and render with DPI.
  - Self-tests verify the `Ui.S` conversion (e.g. 10 → 20 when `Scale=2`), and **the 100% layout has been reviewed**. **Physical 150% / 200% displays, mixed-DPI multi-monitor and dynamic PerMonitor changes have not been verified on real hardware** — do not read this as high-DPI certification.
- **Accessibility (MSAA)**
  - Self-drawn controls expose accessible objects and roles: `PillButton` / `NavButton` → `ButtonAccessible` (PushButton, DefaultAction, `DoDefaultAction` performs the click); `SwitchBox` → `SwitchAccessible` (CheckButton, Checked state, default action toggles); drop-downs → ComboBox; sliders → Slider; steppers → SpinButton; the scroll bar → ScrollBar; `IosListView` is a native List.
  - Focus visuals: pill buttons, navigation buttons, switches, drop-downs, sliders and steppers draw a highlighted outline when focused.
  - Self-tests cover the simulated switch's default accessibility action, the drop-down's role and selected item, and the Slider / Stepper / ScrollBar roles.
  - **Boundaries**: no end-to-end manual screen-reader / Narrator acceptance has been performed; advanced UIA patterns (such as RangeValue on sliders) have not been individually verified; the custom colour picker supports sliders + hex only and has no eyedropper.

## Performance and responsiveness

1.0.2 cut page switching from “rebuild the whole page every time” to single-digit milliseconds through page caching, background prewarming, lightweight self-drawn layout, diff-based status updates and slider throttling. 1.0.3 additionally moves the 150 ms visibility poll off the UI thread and switches themes in place, and adds scroll / theme-switch benchmarks plus a short soak check. All numbers below are means from developer benchmarks on a single local machine; they indicate magnitude and regression baselines only and **do not represent every machine**. Reproduction is described in [CONTRIBUTING.md](CONTRIBUTING.md) (`--bench`).

### What changed in 1.0.3

- **Polling moved off the UI thread**: the ~150 ms `WindowsBridge.Tick` runs on the background thread `TaskbarFlow visibility poll`; `Host` guards shared state for `Tick` / `Configure` / `Preview` / `Stop` / asynchronous repair with `lock(sync)`. The UI timer now only handles activation events, preview timeouts, system-theme checks, status refresh and error notices, so dragging, scrolling and clicking no longer compete with visibility polling. `Bar.Scan` still runs about every 1.2 seconds; `forceScan` makes the next tick rescan immediately when a taskbar handle is invalid or no taskbar is found.
- **In-place theme switching**: light / dark changes walk all cached pages, update `StackPanel` backgrounds and `Label` semantic colours and repaint, instead of destroying and rebuilding the page tree (self-tests assert cached controls are reused). Within the same 1.0.3 code, the theme-switch benchmark went from 164.68 ms/call to 23.44 ms/call.
- **Page cache and background prewarming (from 1.0.2)**: pages are built on first visit and then shown / hidden; after the main window appears, the other pages are prewarmed in the background about every 140 ms, so the first click usually hits the cache. `--tray` login launches do not prewarm hidden pages; prewarming starts on the first open.
- **Self-drawn controls and themed dialogs**: rounded cards, pill buttons, switches, drop-downs, sliders, steppers, scroll bars, lists and the tray menu are self-drawn and double-buffered; message dialogs, the colour picker and the rule editor follow theme / language and expose accessibility roles; fonts are reused by size / weight and colours come from the theme palette.
- **Slider throttling and diff-based status updates (from 1.0.2)**: dragging the opacity slider coalesces settings writes and renderer notifications to about 14 per second (70 ms window) and commits the final value on release; `RefreshStatus` only changes labels whose text actually differs, status labels have fixed height, and the repair button is toggled only when its visibility changes.
- **Scrolling**: in the Settings-page 200-step benchmark, layout movement alone costs 1.361 ms/step; a scroll step with paint and `DoEvents` costs 18.587 ms/call; keyboard, mouse wheel and self-drawn scroll-bar dragging are supported.

### Page-switch time (ms per call)

| Page | 1.0.1: page destroyed and rebuilt every time | 1.0.2: cached switch | 1.0.3: cached switch |
| --- | ---: | ---: | ---: |
| Overview | 349.7 | 4.539 | 6.393 |
| Visibility | 216.1 | 3.734 | 6.797 |
| Appearance | 1093.8 | 5.202 | 6.645 |
| Rules | 176.4 | 3.233 | 4.353 |
| Settings | 932.4 | 5.341 | 6.630 |

- 1.0.2 / 1.0.3 figures are means of 10 real switches after 5 warm-up runs (each switch comes from another page); the 1.0.1 column is its “rebuild the entire page every time” mode. The 1.0.3 data comes from `docs/性能基准-1.0.3.txt`, the final 1.0.2 data from `docs/性能基准-1.0.2.txt`, and the 1.0.1 baseline from `docs/性能基准-1.0.1.txt`.

- Cold build of one page (background prewarming disabled in the benchmark process, `Navigate + DoEvents`, ms):

  | Page | 1.0.1 (approx.) | 1.0.2 | 1.0.3 |
  | --- | ---: | ---: | ---: |
  | Visibility | 235.6 | 44.85 | 84.62 |
  | Appearance | 1017.4 | 82.47 | 129.40 |
  | Rules | 208.0 | 56.03 | 78.56 |
  | Settings | 900.9 | 84.50 | 167.28 |

  In normal use the remaining pages are prewarmed after the window appears, so first clicks usually hit cached pages already. Cold-build figures describe construction cost; they are still far below 1.0.1's rebuild-every-time cost.

- Other interaction metrics:

  | Metric | 1.0.2 | 1.0.3 |
  | --- | ---: | ---: |
  | Alternate Overview ↔ Visibility + paint + `DoEvents` | 15.375 ms/call | 19.725 ms/call |
  | `RefreshStatus` | 0.0074 ms/call | 0.0082 ms/call |
  | `WindowsBridge.Tick` (smart mode, appearance off) | 0.211 ms/call | 0.365 ms/call |
  | `Bar.Scan` | 0.534 ms/call | 0.866 ms/call |

  (The 1.0.1 baselines for `WindowsBridge.Tick` / `Bar.Scan` are 0.247 / 0.529 ms/call.) 1.0.3 also measures: Settings-page scroll with layout movement only 1.361 ms/step; one scroll step + repaint + `DoEvents` 18.587 ms/call; theme switch (`SetTheme` + repaint) 23.44 ms/call (mean of 10).

- **How to read this**: 1.0.3 page-switch / cold-build figures are higher than the final 1.0.2 run (for example Overview 4.539 → 6.393 ms). That comes from adding the language card, themed controls and dialogs and from machine load during the run; they remain one to two orders of magnitude below 1.0.1's full-page rebuild and can be reproduced with `--bench` on the same machine. Compare versions using the same report and environment; do not treat these numbers as a promise for every device.
- **Test environment**: local Windows 11 Pro build 26300, 12 logical cores, CLR 4.0.30319.42000. UI benchmarks use the `FakeBridge` test double; `WindowsBridge.Tick` and `Bar.Scan` are measured on the real bridge. Raw outputs: [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt), [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) and [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt).

### Short soak (1.0.3)

- The developer command `TaskbarFlow.exe --soak <report.txt>` uses `FakeBridge` in the test host for **40 rounds**: each round switches the theme once (40 theme switches in total) and visits all five pages (200 page navigations), comparing handle counts and memory before and after.
- Local result ([docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt)): GDI handles **55 → 55 (Δ 0)**; USER handles **191 → 190 (Δ −1)**; working set **45.9 → 51.6 MB**.
- This is a short regression check: no GDI / USER handle growth was observed and the working set rose by about 5.7 MB. **40 rounds / 200 navigations are not a guarantee against leaks over long runs**, and do not cover the real renderer, high DPI or long uptime.

## System requirements

| Item | Requirement |
| --- | --- |
| Operating system | Windows 11 x64 (the target platform of this release). Windows 10 x64 has an in-app classic taskbar compatibility path, but it is not in the verified scope; see [known limitations](#known-limitations-and-verification-boundaries). |
| Runtime | The .NET Framework 4.8 shipped with Windows 11 (4.8 / 4.8.1 both work). No .NET 8, Python or Node installation is needed. |
| Architecture | x64. No ARM64 or 32-bit native build is provided. |
| Privileges | Standard user. The manifest requests `asInvoker`; no administrator rights are required. |
| Network | None needed to run or build (apart from downloading the release itself). |
| Appearance engine dependencies (Windows 11) | Microsoft.VCLibs.140.00 (≥ 14.0.33519.0, x64), Microsoft.UI.Xaml.2.8 (≥ 8.2501.31001.0, x64), and Microsoft.VCLibs.140.00.UWPDesktop (≥ 14.0.33728.0, x64) or the Microsoft x64 C++ desktop runtime already present in the system. Many PCs already have some or all of these; when anything is missing TaskbarFlow names it explicitly, and the packages can be installed offline following `runtime/` (or `Runtime/` in the release ZIP). **Smart visibility alone needs none of these frameworks.** |
| Building from source (optional) | The 64-bit .NET Framework 4.x `csc.exe` bundled with Windows (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`), Windows PowerShell (used by `Build.cmd` to run `sync-version.ps1`), or the `csc` from Visual Studio / .NET Framework 4.x SDK. |
| Display scaling | Custom metrics scale with system DPI and the 100% layout has been reviewed; physical 150% / 200% displays, mixed-DPI multi-monitor and dynamic PerMonitor changes have **not** been verified on real hardware. |

## Quick start

1. Extract the release ZIP completely into a writable folder you intend to keep. Do not run it from inside the archive preview.
2. If standalone TranslucentTB or SmartTaskbar is in use, exit them from their own tray menus and disable their own login-startup entries so that two programs do not take over at once. TaskbarFlow never uninstalls, terminates or moves other programs.
3. Double-click `TaskbarFlow.exe`. On first run it prepares personal settings and its private appearance engine under `%LOCALAPPDATA%\TaskbarFlow`. Smart auto-hide is on by default, login startup is off by default, and both UI language and theme default to Follow system.
4. Check visibility and the appearance service under **Overview**, then adjust what you need on the other pages. If the taskbar is not transparent at first, see [Troubleshooting (summary)](#troubleshooting-summary).
5. Change the UI language under **Settings → Language**; change light / dark under **Settings → Appearance** or the sidebar **Toggle dark / light** button.
6. To exit, use **Overview → Quit**: TaskbarFlow applies the exit policy and recycles the appearance child process.

### Updating from 1.0.2 or earlier

1. In the old control center click **Overview → Quit** and wait for the old TaskbarFlow and its private appearance engine to exit. **Never run two versions at the same time.**
2. Extract the new ZIP into a new folder, or overwrite the files in the old folder after the old version has exited (never overwrite a running EXE). Start the new `TaskbarFlow.exe`; the title and sidebar version should read **1.0.3**. If you still see the old interface, the old version is still running — exit it completely and try again.
3. No need to clear local configuration: 1.0.3 keeps your visibility, materials, rules, theme and renderer cache. The new UI language defaults to Follow system when `language` is absent (Simplified Chinese on Chinese Windows, English on other Windows); you can change it in Settings at any time. Settings from 1.0.1 without `theme` are read as Follow system.
4. If an older appearance engine is still resident in Explorer, the UI shows **Explorer restart required**; click **Fix transparency (restart Explorer)** and confirm. The 1.0.3 repair runs in the background and the panel is temporarily disabled while it works — this is expected; see [docs/故障排查.md](docs/故障排查.md).
5. If you moved the whole folder, re-enable login startup from the new location; moving it back to the original path restores the original startup state.

## Building from source

1.0.3 source lives in `src/` in the repository (and in `Source/TaskbarFlow-source.zip` inside the release package; both have the same contents). Extract it to any writable folder and run in the source folder:

```bat
Build.cmd
```

`Build.cmd` first synchronises the manifest version, then invokes the 64-bit C# compiler bundled with Windows. Its key steps are equivalent to:

```bat
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0sync-version.ps1"
"%CSC%" -out:TaskbarFlow.exe @build.rsp
```

- **Single version source (1.0.3)**: product version lives only in `src/Version.cs`:

  ```csharp
  internal static class AppInfo {
      public const string Version="1.0.3";
      public const string FileVersion="1.0.3.0";
  }
  ```

  `[assembly:AssemblyVersion(...)]` / `[assembly:AssemblyFileVersion(...)]` in `Program.cs` reference `AppInfo.FileVersion`; the sidebar version, the first line of `--diagnose` and the status snapshot header reference `AppInfo.Version`. Do not hard-code version numbers in new code.
- **Manifest sync and generated version resource**: `sync-version.ps1` reads `AppInfo.FileVersion` from `Version.cs` and rewrites the `assemblyIdentity version` of `Assets/TaskbarFlow.manifest`; a failure aborts the build. `build.rsp` then uses `-win32icon:Assets/TaskbarFlow.ico` and `-win32manifest:Assets/TaskbarFlow.manifest`. **The prebuilt `TaskbarFlow.res` is gone since 1.0.3**; `csc` generates the Win32 `VS_VERSION_INFO` from the assembly version attributes, so the final EXE reports `FileVersion` / `ProductVersion` `1.0.3.0`.
- **`-out:TaskbarFlow.exe` must come before `@build.rsp`**: the response file lists source files and `csc` requires the output option before them (fixed in 1.0.2, kept in 1.0.3).
- If the .NET Framework compiler has been removed from Windows, use the `csc` from Visual Studio or the .NET Framework 4.x SDK, but run the version-sync script before compiling:

  ```bat
  powershell -NoProfile -ExecutionPolicy Bypass -File .\sync-version.ps1
  csc -out:TaskbarFlow.exe @build.rsp
  ```

- The build is fully local and offline: no network, no package manager, no restore, no Visual Studio, no registry changes and no software installed. `sync-version.ps1` only needs Windows PowerShell, which ships with Windows.
- `build.rsp` fixes `-nologo`, `-target:winexe`, `-platform:x64`, `-optimize+`, **`-langversion:5`** (C# 5 — no string interpolation, `?.`, `nameof`, expression-bodied members or newer syntax), the Win32 icon and manifest, the icon resource, the 8 embedded renderer resources, and an explicit list of all source files (including `Version.cs` and `Bench.cs`). **Add or remove a `.cs` file and you must update `build.rsp`.**
- The main program embeds all 8 native appearance resources and their SHA-256 digests (`Assets.cs`), so **the native backend does not need to be built first**. Only rebuilding the upstream native renderer needs `third_party/TranslucentTB-2026.4-source.zip` (in the release package `Source/TranslucentTB-2026.4-source.zip`) with the matching Visual Studio, Windows SDK and vcpkg/NuGet environment, following that project's contributing guide.
- Placing the rebuilt EXE next to the release package's `Runtime/` folder keeps **Open offline runtime** working.
- After building, confirm `VersionInfo.FileVersion` / `ProductVersion`, the assembly version and the manifest identity are all `1.0.3.0`; self-tests also assert version consistency and CI checks it again.

### Developer commands (not user features)

These commands are implemented in `Bench.cs` and compiled into the EXE so maintainers can reproduce documentation figures. They are **not user features and not release-validation commands**; see [CONTRIBUTING.md](CONTRIBUTING.md).

- `TaskbarFlow.exe --bench [report.txt]`: micro-benchmarks (`WindowsBridge.Tick` and `Bar.Scan` on the real bridge; `FakeBridge` UI benchmarks for cold builds, cached switches, scrolling, theme switching and status refresh). The real-bridge part drives local taskbar logic and may temporarily take over auto-hide and send visibility messages while measuring; it restores on exit. Do not run it during a demo or while actively using the taskbar.
- `TaskbarFlow.exe --shots [output-dir]`: offscreen documentation screenshots (Simplified Chinese light / dark pages, English dark pages, rule editors, HSV colour picker and a sample message dialog) using test doubles without touching the real system; default output is `%TEMP%\TaskbarFlow-shots`.
- `TaskbarFlow.exe --soak [report.txt]`: short handle / working-set soak using `FakeBridge` (40 rounds of theme switches and 200 page navigations); default report is `%TEMP%\TaskbarFlow-soak.txt`.

### Continuous integration

The repository ships a GitHub Actions workflow [`.github/workflows/build.yml`](.github/workflows/build.yml):

- Triggers: pushes to `main`, `pull_request`, and `workflow_dispatch`; permissions are limited to `contents: read`.
- Runner: `windows-latest`. Steps: checkout → offline build with `src\Build.cmd` → `--self-test` (66 assertions) → `--ui-self-test` (95 assertions) → verify that `Version.cs`'s `FileVersion` matches the EXE's `FileVersion` / `ProductVersion` and the manifest's `assemblyIdentity version` → upload test reports as an artifact (`TaskbarFlow-*.txt`) regardless of outcome.
- Whether the workflow currently passes is determined by the actual GitHub Actions runs in the repository. Local self-tests are still expected per [CONTRIBUTING.md](CONTRIBUTING.md), and changes touching real system behaviour need verification on real Windows 11.

## Repository layout

```text
TaskbarFlow/
├─ README.md                     # Simplified Chinese README
├─ README.en.md                  # English README (this file)
├─ LICENSE                       # GNU GPL v3.0 full text
├─ CONTRIBUTING.md
├─ CHANGELOG.md
├─ SECURITY.md                   # Private vulnerability reporting and scope
├─ .gitignore
├─ .gitattributes
├─ .github/
│  ├─ workflows/build.yml        # GitHub Actions: build, both self-tests, version check, report artifact
│  ├─ ISSUE_TEMPLATE/            # bug_report.yml, feature_request.yml, config.yml
│  └─ PULL_REQUEST_TEMPLATE.md
├─ src/                          # main program source (= Source/TaskbarFlow-source.zip in the release)
│  ├─ Build.cmd                  # runs sync-version.ps1, then csc -out:TaskbarFlow.exe @build.rsp
│  ├─ sync-version.ps1           # syncs manifest assemblyIdentity version to AppInfo.FileVersion
│  ├─ build.rsp
│  ├─ Program.cs                 # entry point, --diagnose/--self-test/--ui-self-test/--bench/--shots/--soak,
│  │                             #   single instance, Host and tray, themed tray menu, poll thread, async repair
│  ├─ Panel.cs                   # main window, five cached/prewarmed pages, in-place re-theme, language switch,
│  │                             #   keyboard scrolling, status snapshot
│  ├─ Controls.cs                # theme palette, DPI scaling, lightweight StackPanel/WrapPanel, self-drawn
│  │                             #   iOS-style controls, appearance editor, accessible objects, focus visuals
│  ├─ Dialogs.cs                 # self-drawn MessageDialog, ColorPickerDialog (HSV), rule editor, JSON dialog
│  ├─ Core.cs                    # settings model/validation (theme, language), JSON I/O, colour parsing,
│  │                             #   visibility decision Model.Decide
│  ├─ Shell.cs                   # Win32 bridge, Bar.Scan, WindowsBridge visibility / forced rescan / fallback,
│  │                             #   Explorer restart
│  ├─ Renderer.cs                # Windows 11 AppearanceService: stale-module check, release/launch, watchdog
│  ├─ Classic.cs                 # Windows 10 classic taskbar path (ClassicRenderer)
│  ├─ Checks.cs                  # --self-test / --ui-self-test
│  ├─ Bench.cs                   # developer --bench / --shots / --soak (not user features)
│  ├─ Version.cs                 # target framework attribute, AppInfo single version source, L localisation
│  ├─ Assets.cs                  # embedded resource list and SHA-256 digests
│  ├─ Assets/                    # TaskbarFlow.ico, TaskbarFlow.manifest, render/ (8 upstream native files);
│  │                             #   no TaskbarFlow.res since 1.0.3
│  ├─ TranslucentTB.schema.json  # upstream appearance schema (reference for advanced JSON)
│  ├─ 如何构建.txt
│  ├─ GPL-3.0.md
│  ├─ SmartTaskbar-MIT.txt
│  └─ 组件归属.txt
├─ docs/
│  ├─ 构建与发布.md              # build & release guide (Simplified Chinese)
│  ├─ 故障排查.md                # troubleshooting (Simplified Chinese)
│  ├─ 功能与验证.txt             # features & verification (Simplified Chinese)
│  ├─ 测试记录.txt               # 1.0.3 --ui-self-test: 95 PASS
│  ├─ 测试记录-核心.txt          # 1.0.3 --self-test: 66 PASS
│  ├─ 性能基准-1.0.3.txt
│  ├─ 性能基准-1.0.2.txt         # comparison
│  ├─ 性能基准-1.0.1.txt         # baseline
│  ├─ 浸泡测试-1.0.3.txt
│  └─ screenshots/              # Chinese light/dark, English dark pages, dialogs, colour picker, message dialog,
│                                #   taskbar-transparent.png, legacy-1.0.1.png
├─ third_party/
│  └─ TranslucentTB-2026.4-source.zip   # complete unmodified upstream source, GPLv3 corresponding source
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

**Release ZIP layout (1.0.3)**

```text
TaskbarFlow.exe             # main program (embedded renderer resources, icon and manifest; 1.0.3.0 generated by csc)
先读我.txt                  # end-user notes for 1.0.3
SHA256.txt                  # checksum list (15 files, excluding itself)
Runtime/                    # optional offline dependencies: vclibs-desktop-x64.appx, vclibs-uwp-x64.appx,
                            #   winui-x64.appx, 运行库说明.txt
Licenses/                   # GPL-3.0.md, SmartTaskbar-MIT.txt, 组件归属.txt
Source/                     # TaskbarFlow-source.zip (1.0.3), TranslucentTB-2026.4-source.zip, 如何构建.txt
指南/                       # 功能与验证.txt, 测试记录.txt, 控制中心预览.png
```

The release ZIP is a flat, ready-to-run layout; the GitHub Release asset is `TaskbarFlow-1.0.3-win11-x64.zip`. Repository material such as `docs/screenshots/`, `docs/构建与发布.md`, `docs/故障排查.md`, `README.en.md` and `.github/` is intended for developers and contributors and is not distributed inside the release ZIP (adjust if the actual release package differs).

## How it works

```text
TaskbarFlow.exe (single instance: Local\TaskbarFlow.Desktop.1)
│
├─ Host (Program.cs)
│   ├─ L.Apply(P.Language) → Ui.InitDpi() → Theme.Set(ResolveTheme(P.Theme))
│   ├─ tray NotifyIcon + themed ContextMenuStrip (ThemeMenuColors); texts follow language / theme
│   ├─ shared state under lock(sync); background thread "TaskbarFlow visibility poll": B.Tick every ~150 ms
│   │   UI timer: activation event, preview timeout, system-theme check (~2 s), status refresh (~850 ms), errors
│   ├─ async repair: AskRepair → MessageDialog.Ask → background thread "TaskbarFlow repair"
│   │   → WindowsBridge.RestartExplorerAndRetry → FinishRepair (BeginInvoke back to UI)
│   ├─ Preferences (Core.cs) → %LOCALAPPDATA%\TaskbarFlow\settings.json (atomic; includes theme, language)
│   └─ MainPanel (Panel.cs): five cached pages + prewarming + in-place theme/language + self-drawn controls
│
├─ WindowsBridge (Shell.cs, implements ISystemBridge)
│   ├─ background Tick → Bar.Scan discovers/validates taskbars (~1.2 s; forceScan when needed)
│   ├─ Model.Decide (Core.cs) → private visibility messages to verified real taskbar windows
│   ├─ compatibility fallback when needed → reads/writes Windows auto-hide
│   ├─ build ≥ 22000: AppearanceService (Renderer.cs)
│   │   ├─ ExplorerConflict: SHA-256 of Explorer-loaded TAP/Hooks vs bundled digests → Blocked / RepairSuggested
│   │   ├─ release 8 resources by hash → Job Object → controlled TranslucentTB.exe child
│   │   ├─ watchdog: modal dialog for 2.5 s or no TrayWindow for 15 s → kill child, suggest repair
│   │   └─ auto-retry within ~1 s after a manual Explorer restart; async restart Explorer + reconnect on confirm
│   └─ build < 22000: ClassicRenderer (Classic.cs) → applies classic taskbar material in-process
│
└─ %LOCALAPPDATA%\TaskbarFlow\
    ├─ settings.json                # visibility, exit policy, theme, language, appearance scenes, rules
    ├─ visibility-session.json      # Windows auto-hide state captured before takeover
    ├─ renderer-2026.4-x64\         # 8 released native files + renderer settings.json
    └─ renderer-temp\               # child TEMP/TMP and renderer logs
```

### Single instance and background residence

Startup creates the named mutex `Local\TaskbarFlow.Desktop.1` and the activation event `Local\TaskbarFlow.Activate.1`. If an instance is already running, a new process only signals the event and exits; the existing instance opens and activates its control center. Closing the window only hides it; **Quit TaskbarFlow** from the tray or **Overview → Quit** actually stops visibility handling, recycles the engine child process and restores the taskbar according to the exit policy.

### Smart visibility and background polling (Shell.cs / Core.cs / Program.cs)

- `Bar.Scan` combines the official taskbar position from `SHAppBarMessage(ABM_GETTASKBARPOS)`, primary / secondary taskbar windows (`Shell_TrayWnd`, `Shell_SecondaryTrayWnd`) and `EnumWindows` candidates, and validates handles by their Explorer / shell ownership. Only verified real taskbar windows receive private visibility messages; suspicious handles are rejected and the reason is recorded.
- Each monitor's taskbar is normalised into a docked “taskbar slot”; `Model.Decide` then weighs pointer position, shell pop-up surfaces, desktop state, whether the foreground window is valid, whether it intersects the slot and whether a large-window retention entry is active, producing show / hide / hold.
- If Explorer rejects a message or keeps not responding for about 2.3 seconds, TaskbarFlow switches to compatibility mode: it toggles the system auto-hide setting directly and waits for it to take effect.
- When standalone SmartTaskbar is running, the visibility part yields and explains this in the status line; it never ends the other process.
- In 1.0.3 the ~150 ms `B.Tick` runs on the background thread `TaskbarFlow visibility poll`; the UI thread no longer polls. `Host` protects `Tick`, `Configure`, preview, stop and async repair with `lock(sync)`. `Bar.Scan` still runs about every 1.2 seconds; if a taskbar handle becomes invalid or no taskbar is found, `forceScan` makes the next tick rescan immediately. The background poll skips `Tick` while a repair is in progress.

### Taskbar appearance (Windows 11, Renderer.cs)

1. **Configuration model**: appearance settings follow TranslucentTB's native structure (`desktop_appearance`, `visible_window_appearance`, …, `battery_saver_appearance`, `rules`, `ignored_windows`, `verbosity`, etc.) and are validated and normalised by TaskbarFlow before being handed to the renderer. `hide_tray` and `disable_saving` are forced to `true` by the host so a second tray or competing config writer cannot appear.
2. **Bundled resources**: the 8 files from the official TranslucentTB 2026.4 portable-x64 release are unmodified and compiled into `TaskbarFlow.exe` as embedded resources `tf.render.0`–`tf.render.7`; expected SHA-256 digests live in `Assets.cs`:

   | Embedded name | Source file (under `Assets/render/`) |
   | --- | --- |
   | `tf.render.0` | `Assets/SplashScreen.jpeg` |
   | `tf.render.1` | `Assets/SplashScreen.scale-400.jpeg` |
   | `tf.render.2` | `ExplorerHooks.dll` |
   | `tf.render.3` | `ExplorerTAP.dll` |
   | `tf.render.4` | `ProgramLog.dll` |
   | `tf.render.5` | `resources.pri` |
   | `tf.render.6` | `TranslucentTB.exe` |
   | `tf.render.7` | `Xaml.dll` |

3. **Release by hash**: on first use of appearance, or when the cache is missing or damaged, files are released to `%LOCALAPPDATA%\TaskbarFlow\renderer-2026.4-x64\`. Each file is written to a temporary file, verified against its SHA-256 and atomically replaced; a damaged cached file is repaired on the next release.
4. **Stale-module pre-flight check**: `AppearanceService.ExplorerConflict()` inspects modules loaded by the `explorer.exe` that owns the shell taskbar, considering only `ExplorerTAP.dll` and `ExplorerHooks.dll`: the file on disk is hashed and compared with the bundled digest; a missing file or mismatching digest counts as stale, other modules are ignored. If Explorer cannot be inspected the code does not guess and proceeds normally. On a stale module it enters `blocked` and sets `RepairSuggested`: the state becomes **Explorer restart required**, no child is started, and the repair button is shown.
5. **Controlled launch**: mutex check for standalone TranslucentTB (`344635E9-9AE4-4E60-B128-D53E25AB70A7`) → runtime check → stale-module check → release resources and write the renderer's `settings.json` → create a Job Object (`KILL_ON_JOB_CLOSE`, so closing it recycles the child) → start `TranslucentTB.exe` with `renderer-2026.4-x64` as working directory and `TEMP` / `TMP` pointing at `renderer-temp`. If the original application is running, TaskbarFlow only reports it; it neither starts its private engine nor ends the other app. Seeing `TranslucentTB.exe` in Task Manager is normal; it has no independent tray or second workflow.
6. **Runtime updates**: scene or rule changes rewrite only the renderer's `settings.json`; **Preview 5 s** uses a separate temporary configuration and never overwrites saved scenes; **Reset dynamic state** sends the renderer's native refresh message.
7. **Asynchronous transparency repair (1.0.3)**: when `NeedsExplorerRestart` (`blocked`) or `RepairSuggested` is true, the main UI shows **Fix transparency (restart Explorer)** under Overview → Appearance service and Settings → Runtime diagnostics. Clicking it asks for confirmation in the self-drawn `MessageDialog.Ask` (explaining that File Explorer windows will close). On confirm, `BeginRepair` starts a background thread (`TaskbarFlow repair`), marks `repairing`, sets the wait cursor / notice and disables the panel. In the background, `RestartExplorerAndRetry` holds `lock(sync)`, stops the appearance engine, kills the old `explorer.exe` owning `Shell_TrayWnd`, waits for a new visible taskbar window (up to about 12 seconds; if none appears after about 2.5 seconds it starts `%WINDIR%\explorer.exe` itself), then reconfigures and reconnects. On completion `FinishRepair` is invoked through `BeginInvoke`, re-enables the panel and shows success or failure. While `repairing`, configuration, save, edit and preview entry points are refused with “Fixing taskbar appearance — please wait…”, preventing duplicate operations. The UI thread is not blocked during the repair.
8. **Startup watchdog and exit-code fallback (1.0.3)**: after the engine starts, `AppearanceService.Check` watches the child: if a modal dialog (`#32770`) owned by the child has been present for at least 2.5 seconds, or no `TrayWindow` has appeared within 15 seconds, it kills the child, closes resources, sets the state to **Appearance engine blocked by a dialog** or **Appearance engine startup timed out**, sets `blocked` if the conflict check finds stale modules again, and sets `RepairSuggested=true` so the repair button is shown. Details either mention remaining stale modules and suggest “Fix transparency”, or suggest checking the runtime and retrying. If the child exits with code 1 and the pre-flight check found no stale modules, the state is **Appearance engine exited**, `RepairSuggested=true` and the repair button is still shown; other exit codes report the code and suggest checking runtime, conflicts with the original app or Windows security notifications.
9. **Automatic retry after a manual Explorer restart**: while `blocked` with no child, `Check` probes `ExplorerConflict()` about once per second; once the stale modules are gone it clears `tried` and runs `Configure` again — no button press needed.
10. **Stop and exit codes**: a normal stop first sends a close message to the renderer and now waits up to **900 ms** (reduced from 1800 ms in 1.0.3) before ending the child and closing the Job Object. If the renderer exits early, the state shows **Appearance engine exited** with the real **exit code** and follows step 8.
11. **Runtime checks**: before launch, package family name, version and x64 / neutral architecture are checked for `Microsoft.VCLibs.140.00`, `Microsoft.UI.Xaml.2.8`, and the Desktop runtime (an installed UWPDesktop package or `msvcp140.dll`, `msvcp140_atomic_wait.dll`, `vcruntime140.dll`, `vcruntime140_1.dll` in the system directory). Missing items are listed in the appearance service and Settings; TaskbarFlow never installs packages by itself.

### Control-center UI layer (since 1.0.2, evolved in 1.0.3)

- **Page cache and prewarming**: `MainPanel` keeps five `pageViews`. `Navigate` → `ShowPage` builds a page only on first visit and then hides others / shows the target; after the window appears, Host calls `PrewarmNext` about every 140 ms to build remaining pages in the background, and `--tray` login launches do not prewarm until the first `Open()`. Replacing the whole configuration (import, reset) invalidates and rebuilds the cache.
- **In-place theme switching**: `ApplyTheme` does not dispose pages; it walks cached pages and children, updates label foreground / background colours from `Tag` semantic roles, recolours `StackPanel`, inputs, list views, buttons and repaints — control instances stay the same (asserted by self-tests). While the window is hidden, a theme change only sets `visualDirty` and is applied on the next `Open()`.
- **Language switching**: `L.Apply(mode)` sets `L.English` (`en` true, `zh` false, `system` based on whether the process UI culture is Chinese); `Model.Localize()` refreshes option names (scenes, materials, visibility modes, exit policies, filter types, log levels). `ApplyLanguage` / `ApplySettingsFromPreferences` refresh titles, navigation, cards, statuses and tray menu immediately, and `Save` persists the choice. All UI text comes from `L.S("中文","English")` / `L.F(...)`.
- **Theme and title bars**: the static `Theme` class holds light and dark palettes; `Theme.Set(ResolveTheme(P.Theme))` runs at startup and on change. Follow system reads `AppsUseLightTheme` for the current user about every 2 seconds. `Ui.DarkTitle` calls `DwmSetWindowAttribute` for the main window and rule / JSON dialogs; self-drawn dialogs paint with the theme background themselves.
- **Self-drawn controls and font cache**: `Controls.cs` defines `StackPanel`, `WrapPanel`, `PillButton`, `SwitchBox`, `SelectBox`, `IosSlider`, `IosStepper`, `IosScrollBar`, `IosListView`, `NavButton` and more; `Ui.F` caches fonts by size / style; `LookEditor` coalesces the opacity slider during drags on a 70 ms window and commits on release.
- **DPI**: main window and all dialogs use `AutoScaleMode.None`; `Ui.InitDpi()` computes `Ui.Scale` from the system DPI at startup, and custom metrics — spacing, radii, scroll bars, switches, icons, list column widths — read `Ui.S()` / `Ui.SF()`. Fonts stay in points and are rendered with DPI by GDI+.
- **Accessibility and keyboard**: self-drawn buttons / navigation use `ButtonAccessible` (PushButton, DefaultAction, `DoDefaultAction` performs the click); `SwitchBox` uses `SwitchAccessible` (CheckButton, Checked state, default action toggles); `SelectBox`, `IosSlider`, `IosStepper` and `IosScrollBar` expose ComboBox, Slider, SpinButton and ScrollBar roles. Focused controls paint a highlight outline. `MainPanel` handles `PageUp` / `PageDown` / `Home` / `End` (not intercepted when a text box has focus); drop-downs support arrow keys, Space, Enter and first-letter jumping; drop-downs and steppers mark wheel events handled so the page does not scroll with them.
- **Status refresh**: `RefreshStatus` updates only labels whose text changed; status labels have fixed height; repair buttons toggle only when `NeedsExplorerRestart || RepairSuggested` changes.

### Classic Windows 10 path (Classic.cs)

Below Windows build 22000 the portable engine that targets Windows 11 is not started. Instead `ClassicRenderer` runs in the main process: it selects styles per taskbar using the same scene priority and window rules, applies accent / material through `SetWindowCompositionAttribute`, and manages the classic taskbar's Show desktop button; if another appearance tool is running it yields. This path needs no WinUI 2 runtime, and its status texts follow the UI language as well.

> Classic compatibility, ExplorerPatcher and RoundedTB combinations have not been verified on real hardware and are not listed as verified environments.

## Troubleshooting (summary)

See the full guide (Simplified Chinese, with key English UI labels in parentheses) in [docs/故障排查.md](docs/故障排查.md).

- **Appearance service shows “Explorer restart required” (stale appearance engine loaded)**
  An older `ExplorerTAP.dll` or `ExplorerHooks.dll` injected by an older TranslucentTB / TaskbarFlow is still loaded by Explorer, so the new engine cannot take over. TaskbarFlow detects it before launch and shows **Fix transparency (restart Explorer)** under Overview → Appearance service and Settings → Runtime diagnostics. Clicking it and confirming makes TaskbarFlow restart Explorer asynchronously and reconnect; open File Explorer windows close and other programs are unaffected, and the panel is temporarily disabled while the repair runs. You can also restart **Windows Explorer** in Task Manager or reboot; while in this blocked state TaskbarFlow retries within about one second automatically. Details in [docs/故障排查.md](docs/故障排查.md).
- **Appearance service shows “Appearance engine blocked by a dialog” or “Appearance engine startup timed out”**
  The startup watchdog has ended an engine child that could not connect (an upstream modal dialog for about 2.5 seconds, or no `TrayWindow` within 15 seconds) and shows the repair button. Click **Fix transparency (restart Explorer)** and confirm. If it recurs, check the runtime, conflicts with the original app and Windows security notifications, then report with the status snapshot and logs.
- **Appearance service shows “Appearance engine exited”, exit code 1**
  Even when no stale `ExplorerTAP.dll` / `ExplorerHooks.dll` was detected, 1.0.3 still shows the **Fix transparency** button. Try it first; if it still fails, check whether an older TranslucentTB is running, whether the runtime is missing and whether Windows security notifications or security software block the engine, then click **Retry appearance**. Other exit codes are displayed as-is.
- **“Missing Windows runtime”**
  Review the listed missing packages under Settings, click **Open offline runtime** to open `Runtime/` from the release package, and install the missing Microsoft x64 packages with Windows' App Installer in the documented order (see `运行库说明.txt` inside). Then click **Retry appearance**. If a newer suitable version is already installed, do not overwrite it. If organisational policy blocks installation, contact your administrator instead of bypassing signatures or security checks.
- **“Original TranslucentTB is running” or visibility yields**
  A standalone TranslucentTB or SmartTaskbar is still running. TaskbarFlow never ends other programs: exit them from their own tray menus (and cancel their startup entries), then click **Retry appearance**. Do not run two TaskbarFlow versions side by side.
- **Changing language or light / dark UI**
  Under **Settings → Language** choose Follow system, 简体中文 or English — it applies immediately and is saved. Under **Settings → Appearance → Theme** choose Follow system, Light or Dark; the sidebar **Toggle dark / light** button switches quickly. The theme only affects the control center, not taskbar material. “Follow system” language uses Windows' UI language (Chinese → Simplified Chinese, otherwise English); “Follow system” theme uses Windows' app light/dark setting (`AppsUseLightTheme`). Native file open / save / import / export / snapshot dialogs keep the system appearance and are not forced dark by the app theme.
- **No login startup after moving the folder**
  The startup entry records the full EXE path at the time it was enabled. After moving, re-tick “Start TaskbarFlow in the background when I sign in to Windows” under Settings.
- **Read-only diagnostic command** (writes only a report; output stays in English technical format):

  ```text
  TaskbarFlow.exe --diagnose "%TEMP%\TaskbarFlow-system.txt"
  ```

  The report contains the Windows build, number of taskbars found and discovery details, system auto-hide state, whether the current file is registered for login startup, runtime check results, and whether Explorer still hosts an older appearance engine (that line contains the stale DLL path — review before sharing publicly).

## Privacy and security

- **No network**: the main program contains no network requests, telemetry or auto-update logic; neither running nor building needs a network. It downloads nothing.
- **No administrator rights**: the manifest declares `asInvoker`; no services, drivers or machine-wide installation, and nothing is written to `Program Files` or system directories.
- **Local data is written only under the current user's** `%LOCALAPPDATA%\TaskbarFlow\`:
  - `settings.json`: visibility preferences, exit policy, UI theme (`theme`), UI language (`language`), appearance scenes and window rules;
  - `visibility-session.json`: Windows auto-hide state captured before takeover, used for restoration on exit;
  - `renderer-2026.4-x64\`: the 8 released native files and renderer configuration;
  - `renderer-temp\`: temporary folder and renderer logs of the appearance child process;
  - status snapshots, diagnostic reports and exported backups are written only to locations you pick in dialogs.
- **Read-only system access**: “Follow system” theme reads `AppsUseLightTheme` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` and never changes the system theme; “Follow system” language reads the process UI culture. Checking Explorer-loaded components only reads the module list of `explorer.exe` and hashes the corresponding DLL files.
- **The only optional registry write**: enabling login startup writes the value `TaskbarFlow` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` with data `"<full path to TaskbarFlow.exe>" --tray`; unticking removes it. It applies to the current user only.
- **System settings changed only at your request**: while visibility takeover is active TaskbarFlow reads / writes Windows auto-hide (restored per exit policy); system menu animations change only when you toggle them; **only after you click “Fix transparency (restart Explorer)” and confirm does the program restart Windows Explorer** (asynchronously, closing open File Explorer windows, other programs unaffected). It never restarts Explorer automatically. The startup watchdog only ends the appearance child process it started itself.
- **Other programs are left alone**: standalone TranslucentTB and SmartTaskbar are not uninstalled, ended or moved (outside the confirmed Explorer repair flow), runtimes are never installed automatically, and other programs' files and settings are never modified.
- **Diagnostics**: `--diagnose` reports and in-app status snapshots do not include window titles. The `--diagnose` line about a stale appearance engine includes the stale DLL's file path (which may contain a user directory), and the snapshot includes diagnostic fields such as `Language` and `RepairSuggested`; review and redact before sharing publicly. Snapshot value texts follow the current UI language while field names stay English; `--diagnose` reports are always in English technical format. Renderer logs stay in the local private folder by default and their level is adjustable in the UI.
- **Security note**: do not disable Defender, SmartScreen or organisational security policies to install runtimes or run TaskbarFlow. For vulnerabilities, do **not** open a public issue — follow [SECURITY.md](SECURITY.md) for private reporting.

## Known limitations and verification boundaries

### Verified for 1.0.3

- **Self-tests**: `--self-test` runs **66 core assertions**; `--ui-self-test` reports **95 PASS** (including the 66 core assertions, not added twice). Under the simulated system boundary (`FakeBridge` for UI) they cover: defaults, round-trips and invalid-value rejection for settings / theme / language; switching between English and Simplified Chinese and localising model options; the DPI scaling helper; the single version source reaching the Win32 file version and assembly version; HSV ↔ RGB conversion; accessibility roles and default actions for switches, drop-downs, sliders, steppers and scroll bars; the watchdog's modal-dialog grace period and 15-second silent startup timeout; asynchronous one-click repair running off the UI thread and clearing the warning on completion; exit code 1 without a detected conflict still offering the repair button; theme switching recolouring cached controls in place; page-cache reuse; theme persistence; and more. Self-tests do not modify the real registry, login startup, taskbar or real renderer. Records: [docs/测试记录.txt](docs/测试记录.txt) (95 items) and [docs/测试记录-核心.txt](docs/测试记录-核心.txt) (66 items; `指南/测试记录.txt` in the release package).
- **Performance and short soak**: see [Performance and responsiveness](#performance-and-responsiveness); raw data in [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt), [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt), [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt) and [docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt).
- **Real-hardware checks (Windows 11 Pro build 26300 x64, real `explorer.exe`)**
  1. The final 1.0.3 build, launched with `--tray`, kept the bundled renderer resident (`TranslucentTB.exe` child about 74 MB working set) and the taskbar transparent (see [taskbar-transparent.png](docs/screenshots/taskbar-transparent.png)); the session record was `was_auto:false`. This is the real-hardware run of 1.0.3.
  2. **The transparency-repair reproduction belongs to 1.0.2**: with a stale `ExplorerTAP.dll` loaded (`%TEMP%\TranslucentTB\ExplorerTAP.dll`, 2025-04-23, 550256 bytes), the bundled engine showed a modal “Explorer restart required” dialog and exited with code 1, leaving the taskbar opaque; after restarting Explorer the new engine took over (TAP API v4) and transparency returned. The pre-flight check, one-click repair and automatic retry within about one second after a manual Explorer restart were verified then. **The stale-TAP conflict was not re-triggered on hardware in 1.0.3**; its repair changes only make the flow asynchronous and add the watchdog / exit-code fallback, and those state machines are covered by self-tests under the simulated boundary — the underlying Explorer-restart path is unchanged.
  3. 1.0.2 verified dark / light / Follow system switching, the DWM dark title bar and five-page navigation on real hardware. 1.0.3 UI screenshots were rendered offscreen by `--shots` (Simplified Chinese light / dark, English dark and self-drawn dialogs). 1.0.3's in-place theme switch, language switch, scrolling, DPI conversion and accessibility are covered by self-tests.

### Not verified on real hardware and known limitations

- **High DPI**: physical 150% / 200% displays, mixed-DPI multi-monitor and dynamic PerMonitor changes are not verified on real hardware; only the 100% layout review and the `Ui.S` scaling assertions were completed.
- **Accessibility**: no end-to-end manual screen-reader / Narrator acceptance; advanced UIA patterns (such as RangeValue on sliders) were not individually verified; the custom colour picker supports sliders + hex only, with no eyedropper.
- **Real-hardware boundary of the reliability work**: the asynchronous repair, watchdog (dialog blocked / startup timeout) and exit-code-1 repair button were verified in self-tests under the simulated boundary, not by injecting stale modules or upstream modal dialogs into a real 1.0.3 process. What was verified on real hardware is the shared Explorer-restart repair path in 1.0.2 and normal transparent operation of 1.0.3.
- **Native system file dialogs**: Windows `OpenFileDialog` / `SaveFileDialog` used for open / save / import / export / snapshot follow the system appearance and are not forced dark by the application theme; this is a known visual inconsistency.
- **Other unverified areas**: multi-monitor actual visibility in Explorer; real login-startup and system pop-ups after sign-out / sign-in; the Windows 10 x64 classic taskbar compatibility path; combinations with ExplorerPatcher or RoundedTB; long-term soaking (only 40 rounds / 200 switches here, using `FakeBridge`).
- Apart from what was verified, other material details (blur, acrylic, top line, Show desktop button, etc.) may still behave differently across Windows versions and taskbars; “System default” does not tint the taskbar.
- Performance and soak numbers come from a single local machine (Windows 11 build 26300, 12 logical cores). 1.0.3 page-switch / cold-build figures are higher than the final 1.0.2 run (language card, control changes and machine load), and UI benchmarks use `FakeBridge`; they do not represent every machine or load.
- No ARM64 or 32-bit native build is provided.
- Stale-engine opacity was addressed in 1.0.2 with in-app detection and one-click repair, and 1.0.3 keeps and strengthens it; if repair fails or the button does not appear, follow [docs/故障排查.md](docs/故障排查.md) and report back.
- The CI workflow is present in the repository; whether it passes is subject to the actual GitHub Actions runs.

## License and third-party attribution

- **TaskbarFlow**: the newly written main program and its source code are released under the **GNU General Public License v3.0**. Full text: `LICENSE` at the repository root and `licenses/GPL-3.0.md` (`Licenses/GPL-3.0.md` in the release package). No warranty of any kind.
- **SmartTaskbar 1.4.5**: Copyright (c) 2018–2021 ChanpleCai, MIT licence. The visibility behaviour was designed with reference to that version's source; TaskbarFlow re-implemented it in its own code and does not bundle the original `SmartTaskbar.exe`. The full MIT notice is included (`licenses/SmartTaskbar-MIT.txt`; `Licenses/SmartTaskbar-MIT.txt` in the release package).
  <https://github.com/ChanpleCai/SmartTaskbar>
- **TranslucentTB 2026.4**: Copyright held by the TranslucentTB authors and contributors (including ethanhs, sylveon, MrAksel, denosawr and others); the upstream original icon author is dAKirby309; TaskbarFlow's own main icon was drawn separately for this project. The native rendering resources for Windows 11 come from that release's official **portable-x64** package and are **unmodified**. Upstream is GPLv3; the complete original source is bundled as `third_party/TranslucentTB-2026.4-source.zip` (`Source/TranslucentTB-2026.4-source.zip` in the release package). Attribution for upstream dependencies such as spdlog, WIL, RapidJSON and Member Thunk is documented in the original project and its dependency notices. SHA-256 of the original release ZIP: `7c0007cc1a1a1f6a3124fee3551fc3653a301d3162aeba78ed9ecf4cdd16aea3`.
  <https://github.com/TranslucentTB/TranslucentTB/releases/tag/2026.4>
- **Microsoft.VCLibs / Microsoft.UI.Xaml**: the three `.appx` packages under `runtime/` (`Runtime/` in the release package) are independent Microsoft Corporation Windows framework packages; their publisher, manifest and signatures are untouched and they remain under their own terms.
- Inclusion does not imply endorsement by any organisation or upstream author. Full attribution is in `licenses/组件归属.txt` (`Licenses/组件归属.txt` in the release package).

## Contributing

Feedback and improvements are welcome. Building instructions, C# 5 / .NET Framework 4.8 constraints, localisation / theme / DPI / accessibility conventions, self-tests and developer commands, and PR requirements are in [CONTRIBUTING.md](CONTRIBUTING.md). Repository: <https://github.com/NingNuo08/TaskbarFlow>.

- Issues: use the Bug report / Feature request templates under `.github/ISSUE_TEMPLATE/` (English or Simplified Chinese both welcome).
- Security vulnerabilities: **do not open a public issue**; report privately through GitHub as described in [SECURITY.md](SECURITY.md).
- Chinese documentation: [README.md](README.md).

| Document | Contents |
| --- | --- |
| [README.md](README.md) | Complete Simplified Chinese README |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Build, code style, localisation / theme / DPI / accessibility conventions, self-tests and `--bench` / `--shots` / `--soak`, PR requirements |
| [SECURITY.md](SECURITY.md) | Private vulnerability reporting and scope |
| [docs/构建与发布.md](docs/构建与发布.md) | Offline build, single version source, release package, `SHA256.txt`, CI and GitHub Release advice (Chinese) |
| [docs/故障排查.md](docs/故障排查.md) | Missing runtime, stale engine and repair, watchdog states, conflicts, language and theme, startup, diagnostic commands (Chinese) |
| [docs/功能与验证.txt](docs/功能与验证.txt) | Feature matrix, verification boundary, five-minute real-machine acceptance (Chinese) |
| [docs/测试记录.txt](docs/测试记录.txt) / [docs/测试记录-核心.txt](docs/测试记录-核心.txt) | Raw 1.0.3 UI self-test (95) and core self-test (66) outputs |
| [docs/性能基准-1.0.3.txt](docs/性能基准-1.0.3.txt) / [docs/性能基准-1.0.2.txt](docs/性能基准-1.0.2.txt) / [docs/性能基准-1.0.1.txt](docs/性能基准-1.0.1.txt) | Final 1.0.3 benchmarks and historical comparisons |
| [docs/浸泡测试-1.0.3.txt](docs/浸泡测试-1.0.3.txt) | Short 1.0.3 soak (40 rounds / 40 theme switches / 200 page navigations) |
| [CHANGELOG.md](CHANGELOG.md) | Release history (1.0.3, 1.0.2, 1.0.1) |
