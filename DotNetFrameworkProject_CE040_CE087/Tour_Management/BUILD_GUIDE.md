# Build Configuration Guide

## MSB1003 Error - "Specify a project or solution file"

### What This Error Means

The MSB1003 error occurs when MSBuild (the .NET build system) cannot find a project (.csproj) or solution (.sln) file in the current working directory.

**Error Message:**
```
MSBUILD : error MSB1003: Specify a project or solution file. The current working directory does not contain a project or solution file.
```

### Common Causes

1. **Wrong Directory**: Running `dotnet build` from a subdirectory that doesn't contain a project file
2. **Missing File**: The project or solution file doesn't exist
3. **Incorrect Path**: The build system is looking in the wrong location

### Solution

This project has been configured with multiple safeguards to prevent this error:

#### 1. Build Scripts (Recommended)

Use the provided build scripts that automatically navigate to the correct directory:

**Linux/Mac:**
```bash
./build.sh
```

**Windows:**
```cmd
build.bat
```

#### 2. Build from Solution Root

Always run build commands from the solution root directory (where `TourManagement.sln` is located):

```bash
# Correct - from solution root
cd /path/to/Tour_Management
dotnet build TourManagement.sln

# Incorrect - from subdirectory
cd /path/to/Tour_Management/src/TourManagement.Web
dotnet build  # This will fail with MSB1003
```

#### 3. Specify Project Explicitly

If you need to build a specific project, always specify the full path:

```bash
# From anywhere
dotnet build /path/to/Tour_Management/src/TourManagement.Web/TourManagement.Web.csproj

# Or use relative path from solution root
dotnet build src/TourManagement.Web/TourManagement.Web.csproj
```

### Configuration Files Added

To help prevent build issues, the following configuration files have been added:

1. **Directory.Build.props** - Common build properties for all projects
2. **nuget.config** - NuGet package source configuration
3. **global.json** - .NET SDK version specification
4. **build.sh / build.bat** - Build scripts that ensure correct directory
5. **.editorconfig** - Code formatting standards
6. **.gitignore** - Prevents build artifacts from being committed

### Project Structure

```
Tour_Management/                    <- BUILD FROM HERE
├── TourManagement.sln              <- Solution file
├── build.sh                        <- Build script (Linux/Mac)
├── build.bat                       <- Build script (Windows)
├── Directory.Build.props           <- Common build properties
├── nuget.config                    <- NuGet configuration
├── global.json                     <- SDK version
├── .editorconfig                   <- Code formatting
├── .gitignore                      <- Git ignore rules
└── src/
    ├── TourManagement.Domain/
    │   └── TourManagement.Domain.csproj
    ├── TourManagement.Application/
    │   └── TourManagement.Application.csproj
    ├── TourManagement.Infrastructure/
    │   └── TourManagement.Infrastructure.csproj
    └── TourManagement.Web/         <- DO NOT BUILD FROM HERE
        └── TourManagement.Web.csproj
```

### Build Commands Reference

#### Build Entire Solution
```bash
# From solution root
dotnet build TourManagement.sln

# Or use build script
./build.sh  # Linux/Mac
build.bat   # Windows
```

#### Build Specific Project
```bash
# From solution root
dotnet build src/TourManagement.Web/TourManagement.Web.csproj
```

#### Restore NuGet Packages
```bash
# From solution root
dotnet restore TourManagement.sln
```

#### Clean Build Artifacts
```bash
# From solution root
dotnet clean TourManagement.sln
```

#### Run the Application
```bash
# From solution root
dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj

# Or navigate to project directory
cd src/TourManagement.Web
dotnet run
```

### Troubleshooting

If you still encounter MSB1003 error:

1. **Verify you're in the correct directory:**
   ```bash
   pwd  # Should show .../Tour_Management
   ls   # Should show TourManagement.sln
   ```

2. **Check if solution file exists:**
   ```bash
   ls -la TourManagement.sln
   ```

3. **Use absolute paths:**
   ```bash
   dotnet build /full/path/to/Tour_Management/TourManagement.sln
   ```

4. **Check for file permissions:**
   ```bash
   ls -la *.sln *.csproj
   ```

5. **Verify .NET SDK is installed:**
   ```bash
   dotnet --version  # Should show 8.0.x or higher
   ```

### Best Practices

1. ✅ Always build from solution root
2. ✅ Use build scripts for consistency
3. ✅ Specify project/solution file explicitly
4. ✅ Keep solution file at the root
5. ❌ Don't run `dotnet build` without arguments from subdirectories
6. ❌ Don't move or rename solution file without updating references

### Additional Resources

- [MSBuild Documentation](https://docs.microsoft.com/en-us/visualstudio/msbuild/msbuild)
- [.NET CLI Documentation](https://docs.microsoft.com/en-us/dotnet/core/tools/)
- [Solution and Project Files](https://docs.microsoft.com/en-us/visualstudio/ide/solutions-and-projects-in-visual-studio)
