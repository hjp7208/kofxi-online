@echo off
setlocal
cd /d "%~dp0" || exit /b 1
if exist blend exit /b 1
mkdir blend || exit /b 1
cd blend
set "TMP=%CD%"
set "TEMP=%CD%"
"%~1" --version || exit /b 1
"%~1" -std=c11 -O3 -Wall -Wextra -Werror -shared ..\launcher\MenuBlend.c -o MenuBlend.dll
exit /b %errorlevel%