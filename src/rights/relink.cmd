@echo off
setlocal
set "CL="
set "_CL_="
set "LINK="
set "_LINK_="
set "INCLUDE="
set "LIB="
set "LIBPATH="
call "%ProgramFiles(x86)%\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" -vcvars_ver=14.44 || exit /b 1
node "%~dp0relink.cjs" %*
exit /b %errorlevel%
