@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "SRC=%~dp0core\"
if not exist "%SRC%recipe.json" exit /b 1
set "DEST=b%RANDOM%%RANDOM%"
mkdir "%DEST%" || exit /b 1
cd "%DEST%" || exit /b 1
mkdir tmp || exit /b 1
mkdir o || exit /b 1
set "TEMP=%CD%\tmp"
set "TMP=%CD%\tmp"
set "HERE=%CD%"
echo %HERE%
set "INCLUDE="
set "LIB="
set "LIBPATH="
set "CL="
set "_CL_="
set "LINK="
set "_LINK_="
call "%~dp0tool.cmd" || exit /b 1
cd /d "%HERE%" || exit /b 1
node "%SRC%compile.cjs"
exit /b %errorlevel%
