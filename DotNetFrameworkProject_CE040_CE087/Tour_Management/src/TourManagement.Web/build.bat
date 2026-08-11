@echo off
REM Build script for TourManagement.Web project
REM This script navigates to the solution root and builds the entire solution
REM to avoid MSB1003 error (project/solution file not found)

setlocal

set SCRIPT_DIR=%~dp0
set SOLUTION_ROOT=%SCRIPT_DIR%..\..

echo ==========================================
echo TourManagement.Web Build Script
echo ==========================================
echo.
echo Note: Building from solution root to avoid MSB1003 error
echo Solution root: %SOLUTION_ROOT%
echo.

cd /d "%SOLUTION_ROOT%"

if not exist "TourManagement.sln" (
    echo ERROR: TourManagement.sln not found in %SOLUTION_ROOT%
    echo Current directory: %CD%
    exit /b 1
)

echo Building TourManagement solution...
dotnet build TourManagement.sln %*

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ==========================================
    echo Build completed successfully!
    echo ==========================================
) else (
    echo.
    echo ==========================================
    echo Build failed with exit code: %ERRORLEVEL%
    echo ==========================================
)

exit /b %ERRORLEVEL%
