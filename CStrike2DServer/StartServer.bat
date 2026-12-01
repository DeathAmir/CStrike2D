@echo off
setlocal
cd /d "%~dp0"

set "NET_RELEASE="
for /f "tokens=3" %%R in ('reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release 2^>nul') do set "NET_RELEASE=%%R"

if not defined NET_RELEASE goto missing
set /a NET_RELEASE=%NET_RELEASE%
if %NET_RELEASE% LSS 528040 goto missing

CStrike2DServer.exe %*
if errorlevel 1 if /i not "%~1"=="--offline" pause
exit /b

:missing
echo CStrike2D Server requires Microsoft .NET Framework 4.8 or newer.
echo Download the official runtime from Microsoft:
start "" "https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48"
if /i not "%~1"=="--offline" pause
exit /b 1
