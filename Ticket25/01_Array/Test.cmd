@echo off
cd /d "%~dp0"
dotnet test Tests --logger "console;verbosity=normal"
pause
