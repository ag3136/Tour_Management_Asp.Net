# Tour Management Solution - Documentation Index

## 🚀 Quick Start

**New to this project?** Start here:
1. Read [QUICK_START.md](QUICK_START.md) - Quick reference for building and running
2. Run verification: `./verify.sh` (Linux/Mac) or `verify.bat` (Windows)
3. Build the solution: `./build.sh` (Linux/Mac) or `build.bat` (Windows)

## 📚 Documentation

### Essential Reading
- **[QUICK_START.md](QUICK_START.md)** - Quick reference card for common commands
- **[README.md](README.md)** - Complete project overview and architecture guide
- **[BUILD_GUIDE.md](BUILD_GUIDE.md)** - Comprehensive build instructions and troubleshooting

### Problem-Specific Guides
- **[MSB1003_FIX_SUMMARY.md](MSB1003_FIX_SUMMARY.md)** - Details about the MSB1003 error fix

### Project-Specific Documentation
- **[src/TourManagement.Web/README.md](src/TourManagement.Web/README.md)** - Web project documentation

### Historical Documentation
- **[CLEANUP_SUMMARY.md](CLEANUP_SUMMARY.md)** - Summary of cleanup operations
- **[VERIFICATION_REPORT.md](VERIFICATION_REPORT.md)** - Verification report

## 🛠️ Build & Run

### Verify Setup
```bash
# Linux/Mac
./verify.sh

# Windows
verify.bat
```

### Build Solution
```bash
# Linux/Mac
./build.sh

# Windows
build.bat

# Or use dotnet CLI
dotnet build TourManagement.sln
```

### Run Application
```bash
dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj
```

### Run Tests
```bash
dotnet test TourManagement.sln
```

## 📁 Project Structure

```
Tour_Management/
├── 📄 TourManagement.sln              # Solution file
├── 📄 Directory.Build.props           # Common build properties
├── 📄 nuget.config                    # NuGet configuration
├── 📄 global.json                     # .NET SDK version
├── 📄 .editorconfig                   # Code formatting rules
├── 📄 .gitignore                      # Git ignore rules
│
├── 🔧 build.sh / build.bat            # Build scripts
├── 🔧 verify.sh / verify.bat          # Verification scripts
│
├── 📖 README.md                       # Main documentation
├── 📖 QUICK_START.md                  # Quick reference
├── 📖 BUILD_GUIDE.md                  # Build guide
├── 📖 MSB1003_FIX_SUMMARY.md         # Error fix details
├── 📖 INDEX.md                        # This file
│
├── 📂 src/                            # Source code
│   ├── TourManagement.Domain/         # Domain layer
│   ├── TourManagement.Application/    # Application layer
│   ├── TourManagement.Infrastructure/ # Infrastructure layer
│   └── TourManagement.Web/            # Web layer
│
├── 📂 tests/                          # Test projects
│   ├── TourManagement.UnitTests/
│   └── TourManagement.IntegrationTests/
│
└── 📂 docs/                           # Additional documentation
```

## 🎯 Common Tasks

### First Time Setup
1. Verify prerequisites: `./verify.sh` or `verify.bat`
2. Restore packages: `dotnet restore`
3. Build solution: `./build.sh` or `build.bat`
4. Create database: `cd src/TourManagement.Web && dotnet ef database update --project ../TourManagement.Infrastructure`
5. Run application: `dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj`

### Daily Development
1. Pull latest changes: `git pull`
2. Restore packages: `dotnet restore`
3. Build: `./build.sh` or `build.bat`
4. Run tests: `dotnet test`
5. Run application: `dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj`

### Troubleshooting
- **MSB1003 Error**: See [BUILD_GUIDE.md](BUILD_GUIDE.md) or [MSB1003_FIX_SUMMARY.md](MSB1003_FIX_SUMMARY.md)
- **Build Errors**: Ensure you're building from solution root
- **Package Errors**: Run `dotnet restore`
- **Database Errors**: Check connection string in `appsettings.json`

## 🏗️ Architecture

This solution follows **Clean Architecture** with four layers:

1. **Domain** - Business entities and interfaces
2. **Application** - Business logic and services
3. **Infrastructure** - Data access and external services
4. **Web** - User interface and presentation

See [README.md](README.md) for detailed architecture documentation.

## 🧪 Testing

### Unit Tests
```bash
dotnet test tests/TourManagement.UnitTests/TourManagement.UnitTests.csproj
```

### Integration Tests
```bash
dotnet test tests/TourManagement.IntegrationTests/TourManagement.IntegrationTests.csproj
```

### All Tests
```bash
dotnet test TourManagement.sln
```

## 📦 Dependencies

- .NET 8.0 SDK
- SQL Server LocalDB (or SQL Server)
- Entity Framework Core 8.0
- AutoMapper 12.0
- FluentValidation 11.9
- Serilog 8.0
- xUnit 2.6 (for testing)

## 🔧 Configuration Files

### Build Configuration
- **Directory.Build.props** - Common MSBuild properties
- **nuget.config** - NuGet package sources
- **global.json** - .NET SDK version specification

### Code Quality
- **.editorconfig** - Code formatting and style rules
- **.gitignore** - Files to exclude from version control

### Application Configuration
- **appsettings.json** - Application settings (production)
- **appsettings.Development.json** - Development settings

## 🆘 Getting Help

1. Check the documentation in this index
2. Read the specific guide for your issue
3. Run verification script: `./verify.sh` or `verify.bat`
4. Check [BUILD_GUIDE.md](BUILD_GUIDE.md) for troubleshooting

## 📝 Contributing

1. Follow the architecture patterns established in the solution
2. Use the .editorconfig settings for code formatting
3. Write tests for new features
4. Update documentation as needed

## 🔗 Useful Links

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Clean Architecture Guide](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET CLI Documentation](https://docs.microsoft.com/en-us/dotnet/core/tools/)

---

**Last Updated**: 2024
**Version**: 1.0
**Target Framework**: .NET 8.0
