# Security Policy

TaskbarFlow is a local Windows desktop utility. It runs with the current user's privileges (the manifest requests `asInvoker`), does not install services or drivers, and does not make network requests.

## Reporting a vulnerability

Please **do not open a public issue** for a security problem. Use GitHub's private vulnerability reporting:

<https://github.com/NingNuo08/TaskbarFlow/security/advisories/new>

Include the TaskbarFlow version, Windows build, a description of the impact and, if possible, reproduction steps. Please give the maintainer a reasonable window to respond before public disclosure.

## Scope notes

- `TaskbarFlow.exe` embeds the unmodified TranslucentTB 2026.4 portable engine binaries and starts them as a child process. Vulnerabilities in that upstream engine should also be reported to the TranslucentTB project.
- The app writes under `%LOCALAPPDATA%\TaskbarFlow` and optionally writes the current-user `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` value `TaskbarFlow` when the user enables login startup. Reports about unexpected writes elsewhere, privilege escalation, DLL search-order hijacking, or network activity are in scope.
- Diagnostic reports (`--diagnose`) and the in-app status snapshot intentionally omit window titles and personal file names. Do not paste personal configuration files, logs or screenshots containing private information into issues.
