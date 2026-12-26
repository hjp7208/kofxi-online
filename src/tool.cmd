@echo off
call "%ProgramFiles(x86)%\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" 10.0.26100.0 -vcvars_ver=14.44.35207 || exit /b 1
if not "%VCToolsVersion%"=="14.44.35207" exit /b 2
if not "%WindowsSDKVersion%"=="10.0.26100.0\" exit /b 3
echo toolset=%VCToolsVersion% SDK=%WindowsSDKVersion%
where cl.exe
where link.exe
where rc.exe
where ninja.exe
rem original locale
set "CMAKE_BUILD_PARALLEL_LEVEL=1"
set "NUMBER_OF_PROCESSORS=1"