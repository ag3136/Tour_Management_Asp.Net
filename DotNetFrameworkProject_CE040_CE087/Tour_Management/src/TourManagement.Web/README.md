# TourManagement.Web

This is the web presentation layer for the Tour Management application.

## ⚠️ CRITICAL: MSB1003 Error Prevention

**DO NOT run `dotnet build` from this directory!**

### The Problem
Running `dotnet build` from this directory will cause:
```
MSBUILD : error MSB1003: Specify a project or solution file. 
The current working directory does not contain a project or solution file.
```

### The Solution

#### Option 1: Use the Local Build Script (RECOMMENDED)
```bash
# From this directory (TourManagement.Web)
./build.sh          # Linux/Mac
build.bat           # Windows
```

These scripts automatically navigate to the solution root and build correctly.

#### Option 2: Navigate to Solution Root
```bash
# Navigate to solution root
cd ../..

# Build the entire solution
dotnet build TourManagement.sln

# Or use the solution-level build script
./build.sh          # Linux/Mac
build.bat           # Windows
```

#### Option 3: Build Specific Project from Solution Root
```bash
# From solution root
dotnet build src/TourManagement.Web/TourManagement.Web.csproj
```

## Directory Structure

```
Tour_Management/                    <- Solution Root (build from here)
├── TourManagement.sln              <- Solution file
├── build.sh / build.bat            <- Solution-level build scripts
├── Directory.Build.props           <- Common build properties
├── Directory.Build.targets         <- Build targets
└── src/
    └── TourManagement.Web/         <- This directory (DO NOT build from here)
        ├── TourManagement.Web.csproj
        ├── build.sh                <- Use this to build from here
        └── build.bat               <- Or this for Windows
```

## Why This Happens

The MSB1003 error occurs because:
1. **MSBuild Context**: When you run `dotnet build` without specifying a project/solution file, MSBuild looks in the current directory
2. **Missing Context**: The build system cannot find `TourManagement.Web.csproj` automatically
3. **Dependency Resolution**: This project depends on other projects (Application, Infrastructure) that need to be built first
4. **Solution-Level Build**: Building from the solution root ensures proper dependency order and resolution

## Running the Application

### Development Mode
```bash
# From this directory
dotnet run

# Or from solution root
dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj
```

### Watch Mode (Auto-reload)
```bash
# From this directory
dotnet watch run

# Or from solution root
dotnet watch run --project src/TourManagement.Web/TourManagement.Web.csproj
```

## Quick Reference

| Task | Command (from this directory) | Command (from solution root) |
|------|------------------------------|------------------------------|
| Build | `./build.sh` or `build.bat` | `dotnet build TourManagement.sln` |
| Run | `dotnet run` | `dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj` |
| Watch | `dotnet watch run` | `dotnet watch run --project src/TourManagement.Web/TourManagement.Web.csproj` |
| Test | N/A | `dotnet test TourManagement.sln` |

## Project Dependencies

This project depends on:
- `TourManagement.Application` - Business logic layer
- `TourManagement.Infrastructure` - Data access layer

These dependencies are automatically resolved when building from the solution root.

## Configuration

### Application Settings
- `appsettings.json` - Production configuration
- `appsettings.Development.json` - Development configuration

### Database Connection
Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TourManagement;Trusted_Connection=True;"
  }
}
```

## Troubleshooting

### MSB1003 Error
**Problem**: `MSBUILD : error MSB1003: Specify a project or solution file`

**Solution**: 
1. Use the local build scripts: `./build.sh` or `build.bat`
2. Or navigate to solution root: `cd ../..` then `dotnet build TourManagement.sln`

### Dependency Errors
**Problem**: Cannot find referenced projects

**Solution**: Build from solution root to ensure all dependencies are built in correct order

### Package Restore Errors
**Problem**: NuGet packages not found

**Solution**: 
```bash
# From solution root
dotnet restore TourManagement.sln
```

## Additional Resources

- [Solution Root README](../../README.md) - Complete project documentation
- [Build Guide](../../BUILD_GUIDE.md) - Comprehensive build instructions
- [Quick Start](../../QUICK_START.md) - Quick reference guide
- [MSB1003 Fix Summary](../../MSB1003_FIX_SUMMARY.md) - Detailed error explanation

## Summary

✅ **DO**: Use `./build.sh` or `build.bat` from this directory
✅ **DO**: Build from solution root: `cd ../.. && dotnet build TourManagement.sln`
✅ **DO**: Run directly: `dotnet run` (from this directory)

❌ **DON'T**: Run `dotnet build` from this directory without a script
❌ **DON'T**: Try to build without specifying the solution or project file
