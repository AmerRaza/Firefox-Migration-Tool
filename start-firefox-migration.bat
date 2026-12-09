@echo off
cd /d "%~dp0"
title Firefox Migration Tool v3.0

echo ========================================
echo    Firefox Migration Tool v3.0
echo ========================================
echo.

REM Set UTF-8 encoding for emoji support
chcp 65001 >nul 2>&1

REM Check if the executable exists
if not exist "firefox-migration-tool.exe" (
    echo ERROR: firefox-migration-tool.exe not found!
    echo Please ensure you're running this from the correct directory.
    pause
    exit /b 1
)

echo Starting Firefox Migration Tool...
echo.

REM Try Windows Terminal first
where wt.exe >nul 2>&1
if %errorlevel% == 0 (
    echo [INFO] Launching in Windows Terminal for best experience...
    wt.exe --title "Firefox Migration Tool" -d "%~dp0" -- cmd /k "chcp 65001 >nul & firefox-migration-tool.exe"
    goto :end
)

REM Try PowerShell
where powershell.exe >nul 2>&1
if %errorlevel% == 0 (
    echo [INFO] Launching in PowerShell console...
    powershell.exe -NoExit -Command "Set-Location '%~dp0'; [Console]::OutputEncoding = [System.Text.Encoding]::UTF8; $Host.UI.RawUI.WindowTitle = 'Firefox Migration Tool'; & '.\firefox-migration-tool.exe'"
    goto :end
)

REM Fallback to current console
echo [INFO] Running in current console...
firefox-migration-tool.exe

:end
echo.
echo Firefox Migration Tool session ended.
pause