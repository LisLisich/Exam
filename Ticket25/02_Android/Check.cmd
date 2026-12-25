@echo off
cd /d "%~dp0"
if not exist out mkdir out
javac -encoding UTF-8 -d out app\src\main\java\study\brackets\Brackets.java CheckBrackets.java && java -cp out CheckBrackets
pause
