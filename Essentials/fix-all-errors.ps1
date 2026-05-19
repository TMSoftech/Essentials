# Complete Fix Script - SQL Errors and Build Issues
# Run this script to fix all build problems

Write-Host "`n================================================" -ForegroundColor Cyan
Write-Host "  CBS Management - Complete Build Fix Script  " -ForegroundColor Cyan
Write-Host "================================================`n" -ForegroundColor Cyan

# Ensure we're in the right directory
$projectPath = "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials"
if ((Get-Location).Path -ne $projectPath) {
    Write-Host "? Navigating to project directory..." -ForegroundColor Yellow
    Set-Location $projectPath
}

Write-Host "? Current directory: $(Get-Location)`n" -ForegroundColor Green

# Step 1: Kill processes
Write-Host "[1/5] Stopping processes..." -ForegroundColor Yellow
Get-Process -Name "VBCSCompiler" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Where-Object {$_.Path -like "*Essentials*"} | Stop-Process -Force -ErrorAction SilentlyContinue
Write-Host "? Processes stopped`n" -ForegroundColor Green

# Step 2: Clean build folders
Write-Host "[2/5] Cleaning build folders..." -ForegroundColor Yellow
if (Test-Path "obj") {
    Remove-Item -Path "obj" -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "? Removed obj folder" -ForegroundColor Green
}
if (Test-Path "bin") {
    Remove-Item -Path "bin" -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "? Removed bin folder" -ForegroundColor Green
}
Write-Host ""

# Step 3: Clean solution
Write-Host "[3/5] Running dotnet clean..." -ForegroundColor Yellow
dotnet clean --nologo --verbosity quiet
Write-Host "? Clean completed`n" -ForegroundColor Green

# Step 4: Restore packages
Write-Host "[4/5] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore --nologo --verbosity quiet
Write-Host "? Restore completed`n" -ForegroundColor Green

# Step 5: Build
Write-Host "[5/5] Building project..." -ForegroundColor Yellow
$buildOutput = dotnet build --nologo 2>&1 | Out-String

if ($LASTEXITCODE -eq 0) {
    Write-Host "? BUILD SUCCESS!`n" -ForegroundColor Green

    # Count warnings (mostly SQL)
    $warningCount = ($buildOutput | Select-String -Pattern "Warning\(s\)" -AllMatches).Matches.Count
    if ($warningCount -gt 0) {
        Write-Host "? Note: SQL file warnings are normal and can be ignored" -ForegroundColor Cyan
        Write-Host "  These are PostgreSQL scripts that Visual Studio doesn't understand`n" -ForegroundColor Gray
    }

    Write-Host "================================================" -ForegroundColor Green
    Write-Host "  ? Ready to run!" -ForegroundColor Green
    Write-Host "================================================`n" -ForegroundColor Green

    Write-Host "Next step: Run the application" -ForegroundColor Yellow
    Write-Host "  Option 1: Press F5 in Visual Studio" -ForegroundColor White
    Write-Host "  Option 2: Run 'dotnet run' in terminal`n" -ForegroundColor White

    # Ask if user wants to run now
    $response = Read-Host "Do you want to run the application now? (y/n)"
    if ($response -eq 'y' -or $response -eq 'Y') {
        Write-Host "`nStarting application..." -ForegroundColor Green
        Write-Host "? Open browser to: https://localhost:7257/Login`n" -ForegroundColor Yellow
        dotnet run
    }

} else {
    Write-Host "? BUILD FAILED`n" -ForegroundColor Red

    # Check for C# errors (not SQL)
    $csErrors = $buildOutput | Select-String -Pattern "\.cs\(\d+,\d+\):" | Select-Object -First 5

    if ($csErrors) {
        Write-Host "C# Errors found:" -ForegroundColor Red
        $csErrors | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
    }

    Write-Host "`n? Troubleshooting:" -ForegroundColor Cyan
    Write-Host "1. Close Visual Studio completely" -ForegroundColor White
    Write-Host "2. Run this script again" -ForegroundColor White
    Write-Host "3. If still fails, check SQL_ERRORS_EXPLAINED.md`n" -ForegroundColor White
}

Write-Host "================================================`n" -ForegroundColor Cyan
