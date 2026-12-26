@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (echo Missing .NET Framework 4.x compiler. & exit /b 1)
"%CSC%" -out:TaskbarFlow.exe @build.rsp
if errorlevel 1 exit /b 1
echo Built %CD%\TaskbarFlow.exe
exit /b 0
