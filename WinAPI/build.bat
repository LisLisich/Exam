@echo off
setlocal
cd /d "%~dp0"
for %%i in (file pipe threads mail) do (
    cl /nologo /W4 /EHsc /utf-8 /std:c++17 /Zi %%i.cpp /Fe:%%i.exe
    if errorlevel 1 exit /b 1
)
