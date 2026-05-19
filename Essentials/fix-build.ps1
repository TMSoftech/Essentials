# Fix Build Issues Script
# This script cleans build artifacts and fixes common issues

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "CBS Management - Build Fix Utility" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Close any running instances
Write-Host "Step 1: Checking for running instances..." -ForegroundColor Yellow
$dotnetProcesses = Get-Process -Name "dotnet" -ErrorAction SilentlyContinue
if ($dotnetProcesses) {
    Write-Host "Found running dotnet processes. Please close them manually." -ForegroundColor Red
    Write-Host "Press any key to continue after closing dotnet processes..." -ForegroundColor Yellow
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}

# Step 2: Clean build artifacts
Write-Host ""
Write-Host "Step 2: Cleaning build artifacts..." -ForegroundColor Yellow
if (Test-Path "obj") {
    Remove-Item "obj" -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "? Removed obj folder" -ForegroundColor Green
}
if (Test-Path "bin") {
    Remove-Item "bin" -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "? Removed bin folder" -ForegroundColor Green
}

# Step 3: Clean solution
Write-Host ""
Write-Host "Step 3: Running dotnet clean..." -ForegroundColor Yellow
dotnet clean --nologo
Write-Host "? Clean completed" -ForegroundColor Green

# Step 4: Restore packages
Write-Host ""
Write-Host "Step 4: Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore --nologo
Write-Host "? Restore completed" -ForegroundColor Green

# Step 5: Build
Write-Host ""
Write-Host "Step 5: Building project..." -ForegroundColor Yellow
$buildResult = dotnet build --nologo 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "? Build SUCCESS!" -ForegroundColor Green
} else {
    Write-Host "? Build FAILED" -ForegroundColor Red
    Write-Host ""
    Write-Host "Build Output:" -ForegroundColor Yellow
    Write-Host $buildResult
    Write-Host ""
    Write-Host "Common Solutions:" -ForegroundColor Cyan
    Write-Host "1. Close Visual Studio if it's open"
    Write-Host "2. Close any running instances of the application"
    Write-Host "3. Manually delete obj and bin folders"
    Write-Host "4. Restart your computer"
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Fix attempt completed!" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
