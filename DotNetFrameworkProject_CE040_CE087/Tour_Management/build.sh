#!/bin/bash
# Build script for TourManagement solution
# This ensures the build is executed from the correct directory with the correct solution file

set -e  # Exit on error

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
cd "$SCRIPT_DIR"

echo "=========================================="
echo "TourManagement Solution Build"
echo "=========================================="
echo ""
echo "Solution Root: $SCRIPT_DIR"
echo "Build Configuration: ${1:-Debug}"
echo ""

# Verify solution file exists
if [ ! -f "TourManagement.sln" ]; then
    echo "❌ ERROR: TourManagement.sln not found!"
    echo "Current directory: $(pwd)"
    echo "Expected location: $SCRIPT_DIR/TourManagement.sln"
    exit 1
fi

echo "✅ Solution file found: TourManagement.sln"
echo ""

# Restore packages first
echo "Restoring NuGet packages..."
dotnet restore TourManagement.sln
RESTORE_RESULT=$?

if [ $RESTORE_RESULT -ne 0 ]; then
    echo ""
    echo "❌ Package restore failed with exit code: $RESTORE_RESULT"
    exit $RESTORE_RESULT
fi

echo "✅ Package restore completed"
echo ""

# Build the solution
echo "Building TourManagement solution..."
dotnet build TourManagement.sln "$@"
BUILD_RESULT=$?

echo ""
if [ $BUILD_RESULT -eq 0 ]; then
    echo "=========================================="
    echo "✅ Build completed successfully!"
    echo "=========================================="
    echo ""
    echo "Next steps:"
    echo "  - Run tests: dotnet test TourManagement.sln"
    echo "  - Run application: dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj"
else
    echo "=========================================="
    echo "❌ Build failed with exit code: $BUILD_RESULT"
    echo "=========================================="
    echo ""
    echo "Troubleshooting:"
    echo "  - Check the error messages above"
    echo "  - Ensure all dependencies are installed"
    echo "  - Try: dotnet clean && dotnet restore"
    echo "  - See BUILD_GUIDE.md for more help"
fi

exit $BUILD_RESULT
