## What does this change?

<!-- A short description of the problem and the solution. Link related issues. -->

## How was it verified?

- [ ] `src\Build.cmd` succeeds offline
- [ ] `TaskbarFlow.exe --self-test report.txt` passes
- [ ] `TaskbarFlow.exe --ui-self-test report.txt` passes (if UI changed)
- [ ] Real Windows 11 check done (if transparency / Explorer / tray behaviour changed; note the Windows build)

## Checklist

- [ ] No build output (`TaskbarFlow.exe`, `*.pdb`), personal `settings.json`, logs or screenshots with private data are committed
- [ ] New UI strings are wrapped in `L.S("中文","English")` (or `L.F`) where applicable, and the new controls are themed/dark-mode safe
- [ ] Version is not hard-coded in new places; use `AppInfo.Version` / `AppInfo.FileVersion`
- [ ] Custom painted metrics use `Ui.S(...)` so they scale with DPI; interactive controls remain keyboard reachable
- [ ] Docs/CHANGELOG updated if user-visible behaviour changed
