@echo off
title Firefox Migration Tool v3.0
echo Starting Firefox Migration Tool...
echo.

REM Set UTF-8 encoding for emoji support
chcp 65001 >nul 2>&1

REM Check if Windows Terminal is available
where wt.exe >nul 2>&1
if %errorlevel% == 0 (
    echo Launching in Windows Terminal for best experience...
    wt.exe --title "Firefox Migration Tool" -d "%~dp0" -- firefox-migration-tool.exe
    goto :end
)

REM Check if PowerShell is available for better console
where powershell.exe >nul 2>&1
if %errorlevel% == 0 (
    echo Launching in PowerShell console...
    powershell.exe -NoExit -Command "Set-Location '%~dp0'; $OutputEncoding = [System.Text.Encoding]::UTF8; $Host.UI.RawUI.WindowTitle = 'Firefox Migration Tool'; .\firefox-migration-tool.exe"
    goto :end
)

REM Fallback to current console
echo Launching in current console...
firefox-migration-tool.exe

:end
echo.
echo Firefox Migration Tool session ended.
pause