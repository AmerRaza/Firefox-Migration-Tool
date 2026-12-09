@echo off
REM Automated Firefox Migration Tool - Windows
REM No prompts, no manual setup required

REM Auto-detect Windows Terminal and configure if available
if exist "%LOCALAPPDATA%\Microsoft\WindowsApps\wt.exe" (
    echo Using Windows Terminal for optimal experience...
    wt.exe -p "Command Prompt" -- bmtool.exe %*
) else (
    REM Fallback to regular command prompt with UTF-8
    chcp 65001 >nul 2>&1
    bmtool.exe %*
)

REM Auto-exit without "Press any key"
exit /b %ERRORLEVEL%