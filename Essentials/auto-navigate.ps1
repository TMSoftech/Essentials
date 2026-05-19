# Auto-Navigate to Essentials Project
# This script ALWAYS puts you in the correct directory

$CORRECT_PATH = "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials"
$CURRENT_PATH = Get-Location

# Check if we're in the wrong place
if ($CURRENT_PATH.Path -ne $CORRECT_PATH) {
    Write-Host "`n??  WRONG DIRECTORY DETECTED!" -ForegroundColor Red
    Write-Host "   Current: $($CURRENT_PATH.Path)" -ForegroundColor Yellow
    Write-Host "   Correct: $CORRECT_PATH" -ForegroundColor Green
    Write-Host "`n? Auto-navigating to correct directory...`n" -ForegroundColor Cyan

    Set-Location $CORRECT_PATH

    Write-Host "? Navigated to correct project directory!`n" -ForegroundColor Green
}

# Verify we're in the right place
$projectFile = Test-Path "Essentials.csproj"
if ($projectFile) {
    Write-Host "??????????????????????????????????????????" -ForegroundColor Green
    Write-Host "?  ? ESSENTIALS PROJECT DIRECTORY OK    ?" -ForegroundColor Green
    Write-Host "??????????????????????????????????????????" -ForegroundColor Green
    Write-Host ""
    Write-Host "?? Location: $CORRECT_PATH" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Quick Commands:" -ForegroundColor Cyan
    Write-Host "  dotnet build    - Build project"
    Write-Host "  dotnet run      - Run application"
    Write-Host "  dotnet clean    - Clean build files"
    Write-Host ""
} else {
    Write-Host "? ERROR: Project file not found!" -ForegroundColor Red
    Write-Host "   Expected: Essentials.csproj" -ForegroundColor Yellow
    Write-Host ""
}
