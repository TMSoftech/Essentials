# Essentials Project - PowerShell Profile Helper
# This script sets up shortcuts and aliases for the Essentials project

# Project path constant
$ESSENTIALS_PROJECT = "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials"

# Function to go to project directory
function goto-essentials {
    Set-Location $ESSENTIALS_PROJECT
    Write-Host "`n? Navigated to Essentials project" -ForegroundColor Green
    Write-Host "  Location: $(Get-Location)`n" -ForegroundColor Gray

    # Show quick commands
    Write-Host "Quick Commands:" -ForegroundColor Cyan
    Write-Host "  build-essentials  - Build the project"
    Write-Host "  run-essentials    - Run the application"
    Write-Host "  clean-essentials  - Clean build artifacts"
    Write-Host "  fix-essentials    - Run complete fix script`n"
}

# Function to build
function build-essentials {
    goto-essentials
    Write-Host "Building..." -ForegroundColor Yellow
    dotnet build
}

# Function to run
function run-essentials {
    goto-essentials
    Write-Host "Starting application..." -ForegroundColor Yellow
    Write-Host "? Browser will open to: https://localhost:7257/Login`n" -ForegroundColor Cyan
    dotnet run
}

# Function to clean
function clean-essentials {
    goto-essentials
    Write-Host "Cleaning..." -ForegroundColor Yellow
    dotnet clean
    Remove-Item obj, bin -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "? Clean completed`n" -ForegroundColor Green
}

# Function to fix everything
function fix-essentials {
    goto-essentials
    if (Test-Path "fix-all-errors.ps1") {
        .\fix-all-errors.ps1
    } else {
        Write-Host "Cleaning..." -ForegroundColor Yellow
        dotnet clean
        Remove-Item obj, bin -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host "Building..." -ForegroundColor Yellow
        dotnet build
        Write-Host "`nRun 'run-essentials' to start the app" -ForegroundColor Cyan
    }
}

# Create aliases
Set-Alias -Name ge -Value goto-essentials -Description "Go to Essentials project"
Set-Alias -Name be -Value build-essentials -Description "Build Essentials"
Set-Alias -Name re -Value run-essentials -Description "Run Essentials"
Set-Alias -Name ce -Value clean-essentials -Description "Clean Essentials"
Set-Alias -Name fe -Value fix-essentials -Description "Fix Essentials"

# Display help on load
Write-Host "`n================================================" -ForegroundColor Cyan
Write-Host "  Essentials Project Helper Loaded" -ForegroundColor Cyan
Write-Host "================================================`n" -ForegroundColor Cyan

Write-Host "Available Commands:" -ForegroundColor Yellow
Write-Host "  goto-essentials  (ge)  - Navigate to project"
Write-Host "  build-essentials (be)  - Build project"
Write-Host "  run-essentials   (re)  - Run application"
Write-Host "  clean-essentials (ce)  - Clean build files"
Write-Host "  fix-essentials   (fe)  - Fix all errors`n"

Write-Host "Current directory: $(Get-Location)" -ForegroundColor Gray
if ((Get-Location).Path -ne $ESSENTIALS_PROJECT) {
    Write-Host "? Type 'ge' or 'goto-essentials' to navigate to project`n" -ForegroundColor Yellow
} else {
    Write-Host "? Already in project directory`n" -ForegroundColor Green
}

Write-Host "================================================`n" -ForegroundColor Cyan
