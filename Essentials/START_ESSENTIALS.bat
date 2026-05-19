@echo off
REM Essentials Project - Quick Start
REM Double-click this file to open PowerShell in the correct directory

echo ================================================
echo   Essentials Project - Quick Start
echo ================================================
echo.
echo Starting PowerShell in project directory...
echo.

cd /d "%~dp0Essentials"
powershell.exe -NoExit -Command "& {Set-Location 'D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials'; if (Test-Path 'essentials-profile.ps1') {. .\essentials-profile.ps1} else {Write-Host '? In project directory' -ForegroundColor Green}}"
