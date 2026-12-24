@echo off
setlocal
cd /d "%~dp0"
dotnet run --project CSharp\Desktop --configuration Release
if errorlevel 1 pause
