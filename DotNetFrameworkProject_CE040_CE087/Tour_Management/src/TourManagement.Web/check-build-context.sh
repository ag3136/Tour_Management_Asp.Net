#!/bin/bash
# Helper script to detect build context and provide guidance
# This script checks if we're in the correct directory for building

CURRENT_DIR="$(pwd)"
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"

echo "=========================================="
echo "TourManagement Build Context Checker"
echo "=========================================="
echo ""
echo "Current directory: $CURRENT_DIR"
echo "Script directory: $SCRIPT_DIR"
echo ""

# Check if we're in the solution root
if [ -f "$CURRENT_DIR/TourManagement.sln" ]; then
    echo "✅ You are in the solution root directory"
    echo "✅ You can safely run: dotnet build TourManagement.sln"
    echo ""
    exit 0
fi

# Check if we're in a project directory
if [ -f "$CURRENT_DIR/TourManagement.Web.csproj" ]; then
    echo "⚠️  You are in the TourManagement.Web project directory"
    echo "⚠️  Running 'dotnet build' here will cause MSB1003 error"
    echo ""
    echo "Solutions:"
    echo "  1. Use the local build script:"
    echo "     ./build.sh"
    echo ""
    echo "  2. Navigate to solution root:"
    echo "     cd ../.."
    echo "     dotnet build TourManagement.sln"
    echo ""
    echo "  3. Build specific project from solution root:"
    echo "     cd ../.."
    echo "     dotnet build src/TourManagement.Web/TourManagement.Web.csproj"
    echo ""
    exit 1
fi

# Check if we can find the solution root
SOLUTION_ROOT=""
CHECK_DIR="$CURRENT_DIR"
for i in {1..5}; do
    if [ -f "$CHECK_DIR/TourManagement.sln" ]; then
        SOLUTION_ROOT="$CHECK_DIR"
        break
    fi
    CHECK_DIR="$CHECK_DIR/.."
done

if [ -n "$SOLUTION_ROOT" ]; then
    echo "ℹ️  Solution root found at: $SOLUTION_ROOT"
    echo ""
    echo "To build, run:"
    echo "  cd $SOLUTION_ROOT"
    echo "  dotnet build TourManagement.sln"
    echo ""
    exit 1
else
    echo "❌ Cannot locate TourManagement.sln"
    echo "❌ Please navigate to the solution root directory"
    echo ""
    exit 1
fi
