@echo off
cd /d "%~dp0"
set "CSC=%WinDir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WinDir%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /nologo /codepage:65001 /out:Array25.exe Core\ArrayTools.cs Demo\Program.cs && Array25.exe
pause
