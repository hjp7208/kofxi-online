@echo off
setlocal
cd /d "%~dp0" || exit /b 1
call tool.cmd || exit /b 1
node rights\dll7.cjs --build "%~1" "%~2" "%~3"
exit /b %errorlevel%