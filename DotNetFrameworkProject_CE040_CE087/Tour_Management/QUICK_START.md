# Quick Reference - Tour Management Build

## ⚠️ IMPORTANT: MSB1003 Error Prevention

**Always build from the solution root directory!**

## 🚀 Quick Commands

### Build the Solution
```bash
# Option 1: Use build script (recommended)
./build.sh          # Linux/Mac
build.bat           # Windows

# Option 2: Use dotnet CLI
dotnet build TourManagement.sln
```

### Run the Application
```bash
dotnet run --project src/TourManagement.Web/TourManagement.Web.csproj
```

### Run Tests
```bash
dotnet test TourManagement.sln
```

## 📁 Directory Structure
```
Tour_Management/              ← YOU ARE HERE (build from here)
├── TourManagement.sln        ← Solution file
├── build.sh / build.bat      ← Build scripts
└── src/
    └── TourManagement.Web/   ← Don't build from here!
```

## ❌ Common Mistake
```bash
cd src/TourManagement.Web
dotnet build                  # ❌ FAILS with MSB1003
```

## ✅ Correct Way
```bash
cd Tour_Management            # Solution root
dotnet build TourManagement.sln  # ✅ WORKS
```

## 📚 More Information
- See `BUILD_GUIDE.md` for detailed build instructions
- See `README.md` for project overview and architecture
- See `src/TourManagement.Web/README.md` for web project specifics

## 🆘 Troubleshooting
If you see "MSB1003: Specify a project or solution file":
1. Check your current directory: `pwd`
2. Verify solution file exists: `ls TourManagement.sln`
3. Navigate to solution root: `cd /path/to/Tour_Management`
4. Use build script: `./build.sh` or `build.bat`
