# PowerShell Build Script for TourManagement Solution
# This ensures the build is executed from the correct directory with the correct solution file

param(
    [string]$Configuration = "Debug",
    [switch]$Clean,
    [switch]$Restore,
    [switch]$Help
)

$ErrorActionPreference = "Stop"

# Display help
if ($Help) {
    Write-Host "TourManagement Build Script" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Usage: .\build.ps1 [-Configuration <config>] [-Clean] [-Restore] [-Help]"
    Write-Host ""
    Write-Host "Parameters:"
    Write-Host "  -Configuration  Build configuration (Debug or Release). Default: Debug"
    Write-Host "  -Clean          Clean before building"
    Write-Host "  -Restore        Force package restore"
    Write-Host "  -Help           Display this help message"
    Write-Host ""
    Write-Host "Examples:"
    Write-Host "  .\build.ps1                          # Build in Debug mode"
    Write-Host "  .\build.ps1 -Configuration Release   # Build in Release mode"
    Write-Host "  .\build.ps1 -Clean -Restore          # Clean, restore, and build"
    exit 0
}

# Get script directory and navigate to it
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptDir

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "TourManagement Solution Build" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Solution Root: $ScriptDir"
Write-Host "Build Configuration: $Configuration"
Write-Host ""

# Verify solution file exists
$SolutionFile = "TourManagement.sln"
if (-not (Test-Path $SolutionFile)) {
    Write-Host "ERROR: $SolutionFile not found!" -ForegroundColor Red
    Write-Host "Current directory: $(Get-Location)"
    Write-Host "Expected location: $ScriptDir\$SolutionFile"
    exit 1
}

Write-Host "Solution file found: $SolutionFile" -ForegroundColor Green
Write-Host ""

# Clean if requested
if ($Clean) {
    Write-Host "Cleaning solution..." -ForegroundColor Yellow
    dotnet clean $SolutionFile --configuration $Configuration
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "Clean failed with exit code: $LASTEXITCODE" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    Write-Host "Clean completed" -ForegroundColor Green
    Write-Host ""
}

# Restore packages
if ($Restore -or $Clean) {
    Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
    dotnet restore $SolutionFile
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "Package restore failed with exit code: $LASTEXITCODE" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    Write-Host "Package restore completed" -ForegroundColor Green
    Write-Host ""
}

# Build the solution
Write-Host "Building TourManagement solution..." -ForegroundColor Yellow
dotnet build $SolutionFile --configuration $Configuration --no-restore
$BuildResult = $LASTEXITCODE

Write-Host ""
if ($BuildResult -eq 0) {
    Write-Host "==========================================" -ForegroundColor Green
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "==========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "  - Run tests: dotnet test $SolutionFile"
    Write-Host "  - Run application: dotnet run --project src\TourManagement.Web\TourManagement.Web.csproj"
} else {
    Write-Host "==========================================" -ForegroundColor Red
    Write-Host "Build failed with exit code: $BuildResult" -ForegroundColor Red
    Write-Host "==========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting:" -ForegroundColor Yellow
    Write-Host "  - Check the error messages above"
    Write-Host "  - Ensure all dependencies are installed"
    Write-Host "  - Try: .\build.ps1 -Clean -Restore"
    Write-Host "  - See BUILD_GUIDE.md for more help"
}

exit $BuildResult
