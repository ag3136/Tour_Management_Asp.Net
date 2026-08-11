@echo off
REM Verification script for Tour Management solution
REM This script checks if all required files are present and the solution is ready to build

echo ==========================================
echo Tour Management Solution Verification
echo ==========================================
echo.

cd /d "%~dp0"

set ERRORS=0

echo 1. Checking Solution File...
if exist "TourManagement.sln" (
    echo [OK] TourManagement.sln
) else (
    echo [MISSING] TourManagement.sln
    set /a ERRORS+=1
)
echo.

echo 2. Checking Configuration Files...
if exist "Directory.Build.props" (echo [OK] Directory.Build.props) else (echo [MISSING] Directory.Build.props & set /a ERRORS+=1)
if exist "nuget.config" (echo [OK] nuget.config) else (echo [MISSING] nuget.config & set /a ERRORS+=1)
if exist "global.json" (echo [OK] global.json) else (echo [MISSING] global.json & set /a ERRORS+=1)
if exist ".editorconfig" (echo [OK] .editorconfig) else (echo [MISSING] .editorconfig & set /a ERRORS+=1)
if exist ".gitignore" (echo [OK] .gitignore) else (echo [MISSING] .gitignore & set /a ERRORS+=1)
echo.

echo 3. Checking Build Scripts...
if exist "build.sh" (echo [OK] build.sh) else (echo [MISSING] build.sh & set /a ERRORS+=1)
if exist "build.bat" (echo [OK] build.bat) else (echo [MISSING] build.bat & set /a ERRORS+=1)
echo.

echo 4. Checking Documentation...
if exist "README.md" (echo [OK] README.md) else (echo [MISSING] README.md & set /a ERRORS+=1)
if exist "BUILD_GUIDE.md" (echo [OK] BUILD_GUIDE.md) else (echo [MISSING] BUILD_GUIDE.md & set /a ERRORS+=1)
if exist "QUICK_START.md" (echo [OK] QUICK_START.md) else (echo [MISSING] QUICK_START.md & set /a ERRORS+=1)
if exist "MSB1003_FIX_SUMMARY.md" (echo [OK] MSB1003_FIX_SUMMARY.md) else (echo [MISSING] MSB1003_FIX_SUMMARY.md & set /a ERRORS+=1)
echo.

echo 5. Checking Project Directories...
if exist "src\TourManagement.Domain\" (echo [OK] src\TourManagement.Domain\) else (echo [MISSING] src\TourManagement.Domain\ & set /a ERRORS+=1)
if exist "src\TourManagement.Application\" (echo [OK] src\TourManagement.Application\) else (echo [MISSING] src\TourManagement.Application\ & set /a ERRORS+=1)
if exist "src\TourManagement.Infrastructure\" (echo [OK] src\TourManagement.Infrastructure\) else (echo [MISSING] src\TourManagement.Infrastructure\ & set /a ERRORS+=1)
if exist "src\TourManagement.Web\" (echo [OK] src\TourManagement.Web\) else (echo [MISSING] src\TourManagement.Web\ & set /a ERRORS+=1)
echo.

echo 6. Checking Project Files...
if exist "src\TourManagement.Domain\TourManagement.Domain.csproj" (echo [OK] TourManagement.Domain.csproj) else (echo [MISSING] TourManagement.Domain.csproj & set /a ERRORS+=1)
if exist "src\TourManagement.Application\TourManagement.Application.csproj" (echo [OK] TourManagement.Application.csproj) else (echo [MISSING] TourManagement.Application.csproj & set /a ERRORS+=1)
if exist "src\TourManagement.Infrastructure\TourManagement.Infrastructure.csproj" (echo [OK] TourManagement.Infrastructure.csproj) else (echo [MISSING] TourManagement.Infrastructure.csproj & set /a ERRORS+=1)
if exist "src\TourManagement.Web\TourManagement.Web.csproj" (echo [OK] TourManagement.Web.csproj) else (echo [MISSING] TourManagement.Web.csproj & set /a ERRORS+=1)
echo.

echo 7. Checking Test Projects...
if exist "tests\TourManagement.UnitTests\" (echo [OK] tests\TourManagement.UnitTests\) else (echo [MISSING] tests\TourManagement.UnitTests\ & set /a ERRORS+=1)
if exist "tests\TourManagement.IntegrationTests\" (echo [OK] tests\TourManagement.IntegrationTests\) else (echo [MISSING] tests\TourManagement.IntegrationTests\ & set /a ERRORS+=1)
if exist "tests\TourManagement.UnitTests\TourManagement.UnitTests.csproj" (echo [OK] TourManagement.UnitTests.csproj) else (echo [MISSING] TourManagement.UnitTests.csproj & set /a ERRORS+=1)
if exist "tests\TourManagement.IntegrationTests\TourManagement.IntegrationTests.csproj" (echo [OK] TourManagement.IntegrationTests.csproj) else (echo [MISSING] TourManagement.IntegrationTests.csproj & set /a ERRORS+=1)
echo.

echo 8. Checking .NET SDK...
where dotnet >nul 2>nul
if %ERRORLEVEL% EQU 0 (
    echo [OK] .NET SDK installed
    dotnet --version
) else (
    echo [MISSING] .NET SDK not found
    set /a ERRORS+=1
)
echo.

echo ==========================================
if %ERRORS% EQU 0 (
    echo [SUCCESS] All checks passed!
    echo.
    echo The solution is ready to build.
    echo Run: build.bat
    echo.
    exit /b 0
) else (
    echo [ERROR] %ERRORS% error(s) found
    echo.
    echo Please fix the errors above before building.
    echo.
    exit /b 1
)
