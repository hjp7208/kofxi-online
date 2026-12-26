@echo off
setlocal
call "%~dp0tool.cmd" || exit /b 1
set "TEMP=%~1\scratch"
set "TMP=%TEMP%"
set "PYTHONDONTWRITEBYTECODE=1"
set "CMAKE_POLICY_VERSION_MINIMUM=3.5"
set "PATH=%~1\deps\bin;%~2\ninja;%~2\cmake\bin;%~2\python;%PATH%"
cd /d "%~1\deps-inputs\qtbase-everywhere-src-6.9.0\build" || exit /b 1
ninja -j1 || exit /b 1
ninja -j1 install || exit /b 1