# Quick Navigation Script for Essentials Project
# Run this anytime you need to get back to the project directory

Write-Host "`n=== Essentials Project Navigator ===" -ForegroundColor Cyan

$projectPath = "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials"

if (Test-Path $projectPath) {
    Set-Location $projectPath
    Write-Host "? Navigated to project directory" -ForegroundColor Green
    Write-Host "  Location: $(Get-Location)" -ForegroundColor Gray

    # Verify key files
    Write-Host "`n? Verifying project files..." -ForegroundColor Yellow
    $keyFiles = @("Essentials.csproj", "Program.cs", "appsettings.json")
    $allPresent = $true

    foreach ($file in $keyFiles) {
        if (Test-Path $file) {
            Write-Host "  ? $file" -ForegroundColor Green
        } else {
            Write-Host "  ? $file (MISSING!)" -ForegroundColor Red
            $allPresent = $false
        }
    }

    if ($allPresent) {
        Write-Host "`n? All project files present. Ready to build!" -ForegroundColor Green
        Write-Host "`nQuick Commands:" -ForegroundColor Cyan
        Write-Host "  dotnet build   - Build the project"
        Write-Host "  dotnet run     - Run the application"
        Write-Host "  dotnet clean   - Clean build artifacts"
    }
} else {
    Write-Host "? Project directory not found!" -ForegroundColor Red
    Write-Host "  Expected: $projectPath" -ForegroundColor Gray
}

Write-Host "`n================================`n" -ForegroundColor Cyan
