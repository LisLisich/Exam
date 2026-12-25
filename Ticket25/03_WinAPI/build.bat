@echo off
setlocal
cd /d "%~dp0"
where cl >nul 2>nul
if errorlevel 1 (
  for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath`) do call "%%i\Common7\Tools\VsDevCmd.bat" -arch=x64
)
cd /d "%~dp0"
cl /nologo /EHsc /std:c++17 /utf-8 /W4 /D_CRT_SECURE_NO_WARNINGS main.cpp /Fe:Philosophers.exe
if errorlevel 1 goto failed
Philosophers.exe
if errorlevel 1 goto failed
pause
exit /b 0
:failed
echo Build or run failed. Use x64 Native Tools Command Prompt for VS.
pause
exit /b 1
