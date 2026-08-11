#!/bin/bash
# Verification script for Tour Management solution
# This script checks if all required files are present and the solution is ready to build

echo "=========================================="
echo "Tour Management Solution Verification"
echo "=========================================="
echo ""

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
cd "$SCRIPT_DIR"

# Color codes
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check function
check_file() {
    if [ -f "$1" ]; then
        echo -e "${GREEN}✓${NC} $1"
        return 0
    else
        echo -e "${RED}✗${NC} $1 (MISSING)"
        return 1
    fi
}

check_dir() {
    if [ -d "$1" ]; then
        echo -e "${GREEN}✓${NC} $1/"
        return 0
    else
        echo -e "${RED}✗${NC} $1/ (MISSING)"
        return 1
    fi
}

ERRORS=0

echo "1. Checking Solution File..."
check_file "TourManagement.sln" || ((ERRORS++))
echo ""

echo "2. Checking Configuration Files..."
check_file "Directory.Build.props" || ((ERRORS++))
check_file "nuget.config" || ((ERRORS++))
check_file "global.json" || ((ERRORS++))
check_file ".editorconfig" || ((ERRORS++))
check_file ".gitignore" || ((ERRORS++))
echo ""

echo "3. Checking Build Scripts..."
check_file "build.sh" || ((ERRORS++))
check_file "build.bat" || ((ERRORS++))
echo ""

echo "4. Checking Documentation..."
check_file "README.md" || ((ERRORS++))
check_file "BUILD_GUIDE.md" || ((ERRORS++))
check_file "QUICK_START.md" || ((ERRORS++))
check_file "MSB1003_FIX_SUMMARY.md" || ((ERRORS++))
echo ""

echo "5. Checking Project Directories..."
check_dir "src/TourManagement.Domain" || ((ERRORS++))
check_dir "src/TourManagement.Application" || ((ERRORS++))
check_dir "src/TourManagement.Infrastructure" || ((ERRORS++))
check_dir "src/TourManagement.Web" || ((ERRORS++))
echo ""

echo "6. Checking Project Files..."
check_file "src/TourManagement.Domain/TourManagement.Domain.csproj" || ((ERRORS++))
check_file "src/TourManagement.Application/TourManagement.Application.csproj" || ((ERRORS++))
check_file "src/TourManagement.Infrastructure/TourManagement.Infrastructure.csproj" || ((ERRORS++))
check_file "src/TourManagement.Web/TourManagement.Web.csproj" || ((ERRORS++))
echo ""

echo "7. Checking Test Projects..."
check_dir "tests/TourManagement.UnitTests" || ((ERRORS++))
check_dir "tests/TourManagement.IntegrationTests" || ((ERRORS++))
check_file "tests/TourManagement.UnitTests/TourManagement.UnitTests.csproj" || ((ERRORS++))
check_file "tests/TourManagement.IntegrationTests/TourManagement.IntegrationTests.csproj" || ((ERRORS++))
echo ""

echo "8. Checking .NET SDK..."
if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    echo -e "${GREEN}✓${NC} .NET SDK installed (version: $DOTNET_VERSION)"
    
    # Check if version is 8.x
    if [[ $DOTNET_VERSION == 8.* ]]; then
        echo -e "${GREEN}✓${NC} .NET 8 SDK detected"
    else
        echo -e "${YELLOW}⚠${NC} .NET 8 SDK recommended (current: $DOTNET_VERSION)"
    fi
else
    echo -e "${RED}✗${NC} .NET SDK not found"
    ((ERRORS++))
fi
echo ""

echo "=========================================="
if [ $ERRORS -eq 0 ]; then
    echo -e "${GREEN}✓ All checks passed!${NC}"
    echo ""
    echo "The solution is ready to build."
    echo "Run: ./build.sh"
    echo ""
    exit 0
else
    echo -e "${RED}✗ $ERRORS error(s) found${NC}"
    echo ""
    echo "Please fix the errors above before building."
    echo ""
    exit 1
fi
