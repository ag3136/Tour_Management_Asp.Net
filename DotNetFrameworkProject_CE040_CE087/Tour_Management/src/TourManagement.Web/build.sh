#!/bin/bash
# Build script for TourManagement.Web project
# This script navigates to the solution root and builds the entire solution
# to avoid MSB1003 error (project/solution file not found)

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
SOLUTION_ROOT="$SCRIPT_DIR/../.."

echo "=========================================="
echo "TourManagement.Web Build Script"
echo "=========================================="
echo ""
echo "Note: Building from solution root to avoid MSB1003 error"
echo "Solution root: $SOLUTION_ROOT"
echo ""

cd "$SOLUTION_ROOT"

if [ ! -f "TourManagement.sln" ]; then
    echo "ERROR: TourManagement.sln not found in $SOLUTION_ROOT"
    echo "Current directory: $(pwd)"
    exit 1
fi

echo "Building TourManagement solution..."
dotnet build TourManagement.sln "$@"
BUILD_RESULT=$?

if [ $BUILD_RESULT -eq 0 ]; then
    echo ""
    echo "=========================================="
    echo "Build completed successfully!"
    echo "=========================================="
else
    echo ""
    echo "=========================================="
    echo "Build failed with exit code: $BUILD_RESULT"
    echo "=========================================="
fi

exit $BUILD_RESULT
