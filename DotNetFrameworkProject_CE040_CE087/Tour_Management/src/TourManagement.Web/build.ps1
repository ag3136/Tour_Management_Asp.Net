# PowerShell Build Script for TourManagement.Web Project
# This script navigates to the solution root and builds the entire solution
# to avoid MSB1003 error (project/solution file not found)

param(
    [string]$Configuration = "Debug",
    [switch]$Help
)

$ErrorActionPreference = "Stop"

# Display help
if ($Help) {
    Write-Host "TourManagement.Web Build Script" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "This script navigates to the solution root and builds the entire solution."
    Write-Host ""
    Write-Host "Usage: .\build.ps1 [-Configuration <config>] [-Help]"
    Write-Host ""
    Write-Host "Parameters:"
    Write-Host "  -Configuration  Build configuration (Debug or Release). Default: Debug"
    Write-Host "  -Help           Display this help message"
    exit 0
}

# Get script directory
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$SolutionRoot = Join-Path $ScriptDir "..\..\"
$SolutionRoot = Resolve-Path $SolutionRoot

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "TourManagement.Web Build Script" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Note: Building from solution root to avoid MSB1003 error"
Write-Host "Solution root: $SolutionRoot"
Write-Host ""

# Navigate to solution root
Set-Location $SolutionRoot

# Verify solution file exists
$SolutionFile = "TourManagement.sln"
if (-not (Test-Path $SolutionFile)) {
    Write-Host "ERROR: $SolutionFile not found in $SolutionRoot" -ForegroundColor Red
    Write-Host "Current directory: $(Get-Location)"
    exit 1
}

Write-Host "Building TourManagement solution..." -ForegroundColor Yellow
dotnet build $SolutionFile --configuration $Configuration
$BuildResult = $LASTEXITCODE

Write-Host ""
if ($BuildResult -eq 0) {
    Write-Host "==========================================" -ForegroundColor Green
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "==========================================" -ForegroundColor Green
} else {
    Write-Host "==========================================" -ForegroundColor Red
    Write-Host "Build failed with exit code: $BuildResult" -ForegroundColor Red
    Write-Host "==========================================" -ForegroundColor Red
}

exit $BuildResult
