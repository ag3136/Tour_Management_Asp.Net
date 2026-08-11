@echo off
REM Build script for TourManagement solution
REM This ensures the build is executed from the correct directory with the correct solution file

setlocal enabledelayedexpansion

set SCRIPT_DIR=%~dp0
cd /d "%SCRIPT_DIR%"

echo ==========================================
echo TourManagement Solution Build
echo ==========================================
echo.
echo Solution Root: %SCRIPT_DIR%
echo Build Configuration: %1
echo.

REM Verify solution file exists
if not exist "TourManagement.sln" (
    echo ERROR: TourManagement.sln not found!
    echo Current directory: %CD%
    echo Expected location: %SCRIPT_DIR%TourManagement.sln
    exit /b 1
)

echo Solution file found: TourManagement.sln
echo.

REM Restore packages first
echo Restoring NuGet packages...
dotnet restore TourManagement.sln
set RESTORE_RESULT=%ERRORLEVEL%

if !RESTORE_RESULT! NEQ 0 (
    echo.
    echo Package restore failed with exit code: !RESTORE_RESULT!
    exit /b !RESTORE_RESULT!
)

echo Package restore completed
echo.

REM Build the solution
echo Building TourManagement solution...
dotnet build TourManagement.sln %*
set BUILD_RESULT=%ERRORLEVEL%

echo.
if !BUILD_RESULT! EQU 0 (
    echo ==========================================
    echo Build completed successfully!
    echo ==========================================
    echo.
    echo Next steps:
    echo   - Run tests: dotnet test TourManagement.sln
    echo   - Run application: dotnet run --project src\TourManagement.Web\TourManagement.Web.csproj
) else (
    echo ==========================================
    echo Build failed with exit code: !BUILD_RESULT!
    echo ==========================================
    echo.
    echo Troubleshooting:
    echo   - Check the error messages above
    echo   - Ensure all dependencies are installed
    echo   - Try: dotnet clean ^&^& dotnet restore
    echo   - See BUILD_GUIDE.md for more help
)

exit /b !BUILD_RESULT!
