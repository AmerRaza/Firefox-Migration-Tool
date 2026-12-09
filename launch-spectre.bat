@echo off
REM Force Spectre.Console mode with emoji support

echo 🎨 Launching Firefox Migration Tool in Spectre.Console mode...

REM Set environment variable to force Spectre mode
set BMTOOL_UI=spectre

REM Configure UTF-8 encoding
chcp 65001 >nul

REM Set console title
title 🦊 Firefox Migration Tool - Spectre.Console Mode

REM Launch with Spectre mode
bmtool.exe --spectre

pause