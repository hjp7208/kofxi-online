@echo off
setlocal
cd /d "%~dp0"
set "NODE_OPTIONS="
node live.cjs host
if errorlevel 1 pause
