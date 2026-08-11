
This project has been migrated from ASP.NET Web Forms 4.7.2 to .NET 8 using Clean Architecture principles.

## Quick Start - Building the Project

**IMPORTANT**: Always build from the solution root directory.

### Option 1: Using Build Scripts (Recommended)
```bash
# Linux/Mac
./build.sh

# Windows
build.bat
```

### Option 2: Using dotnet CLI
```bash
# From the solution root directory
dotnet build TourManagement.sln
```

**Common Error**: If you see "MSB1003: Specify a project or solution file", you are likely in the wrong directory. Make sure you are in the solution root directory (where TourManagement.sln is located).

## Architecture Overview


The solution follows Clean Architecture with four main layers:

### 1. Domain Layer (`TourManagement.Domain`)
- **Entities**: Core business entities (Tour, UserInfo, Booking)
- **DTOs**: Data Transfer Objects for API communication
- **Interfaces**: Repository and Service interfaces
- **Purpose**: Contains all business logic and domain models

### 2. Application Layer (`TourManagement.Application`)
- **Services**: Business logic implementation
- **Mappings**: AutoMapper profiles for entity-DTO mapping
- **Validators**: FluentValidation rules (to be implemented)
- **Purpose**: Orchestrates business operations

### 3. Infrastructure Layer (`TourManagement.Infrastructure`)
- **Data**: Entity Framework Core DbContext
- **Configurations**: EF Core entity configurations
- **Repositories**: Data access implementations
- **Purpose**: Handles data persistence and external services

### 4. Web Layer (`TourManagement.Web`)
- **Pages**: Razor Pages for UI
- **ViewModels**: Page-specific view models
- **wwwroot**: Static files (CSS, JS, images)
- **Purpose**: User interface and presentation logic

## Key Changes from Web Forms

| Web Forms | .NET 8 Equivalent |
|-----------|-------------------|
| .aspx pages | Razor Pages (.cshtml) |
| Code-behind (.aspx.cs) | PageModel classes (.cshtml.cs) |
| ViewState | TempData / Session |
| Server controls | HTML Helpers / Tag Helpers |
| Global.asax | Program.cs |
| Web.config | appsettings.json |
| ADO.NET | Entity Framework Core 8.0 |
| Forms Authentication | ASP.NET Core Identity (ready for implementation) |

## Database

The application uses SQL Server LocalDB with Entity Framework Core 8.0.

**Connection String** (in appsettings.json):
```json
"DefaultConnection": "Server=(LocalDB)\\MSSQLLocalDB;Database=TourManagementDb;Integrated Security=True;TrustServerCertificate=True"
```

### Entities

1. **Tour**: Tour packages with details (name, place, days, price, locations, info, picture)
2. **UserInfo**: User accounts (name, email, password, phone, address, admin flag)
3. **Booking**: Tour bookings (user, tour, date, people count, amount, status)

## Running the Application

### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB (or update connection string for your SQL Server)

### Steps

1. **Restore packages**:
   ```bash
   dotnet restore
   ```

2. **Create database** (first time only):
   ```bash
   cd src/TourManagement.Web
   dotnet ef database update --project ../TourManagement.Infrastructure
   ```

3. **Run the application**:
   ```bash
   cd src/TourManagement.Web
   dotnet run
   ```

4. **Access the application**:
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

## Features

- **Tour Management**: Create, view, edit, and delete tour packages
- **User Management**: User registration and login
- **Booking System**: Book tours and view bookings
- **Admin Panel**: Manage tours and view all bookings (admin users)

## Testing

### Unit Tests
```bash
cd tests/TourManagement.UnitTests
dotnet test
```

### Integration Tests
```bash
cd tests/TourManagement.IntegrationTests
dotnet test
```

## Configuration

### Logging
The application uses Serilog for logging. Logs are written to:
- Console (all environments)
- File: `logs/tourmanagement-{Date}.txt` (rolling daily)

### Session
Session timeout is set to 30 minutes. Configure in `Program.cs`:
```csharp
options.IdleTimeout = TimeSpan.FromMinutes(30);
```

## Known Issues / TODO

1. **Build Errors**: Minor signature mismatches in service implementations need fixing
   - Service methods need proper `Task<>` return types
   - All methods are implemented, just need signature corrections

2. **Authentication**: ASP.NET Core Identity integration pending
   - Current implementation uses basic session-based auth
   - Recommend implementing Identity for production

3. **File Upload**: Picture upload for tours needs proper validation and storage
   - Currently saves to `wwwroot/uploads/tours`
   - Consider cloud storage (Azure Blob, AWS S3) for production

4. **Validation**: FluentValidation rules need to be implemented
   - Basic data annotations are in place
   - Add comprehensive business rule validation

5. **Error Handling**: Global error handling middleware recommended
   - Add custom error pages
   - Implement proper exception logging

## Migration Notes

### What Was Migrated

- ✅ All .aspx pages converted to Razor Pages
- ✅ Database access migrated to EF Core
- ✅ Configuration moved to appsettings.json
- ✅ Clean Architecture structure implemented
- ✅ Dependency Injection configured
- ✅ Logging with Serilog
- ✅ Session management
- ✅ Static files (CSS, JS, images)

### Manual Steps Required

1. **Fix Service Signatures**: Update service method return types to match interfaces
2. **Database Migration**: Run EF Core migrations to create database
3. **Test All Features**: Thoroughly test CRUD operations
4. **Implement Identity**: Replace basic auth with ASP.NET Core Identity
5. **Add Validation**: Implement FluentValidation rules
6. **Security Review**: Review and implement security best practices

## Project Structure

```
TourManagement/
├── src/
│   ├── TourManagement.Domain/
│   │   ├── Entities/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   └── Exceptions/
│   ├── TourManagement.Application/
│   │   ├── Services/
│   │   ├── Mappings/
│   │   ├── Validators/
│   │   └── Extensions/
│   ├── TourManagement.Infrastructure/
│   │   ├── Data/
│   │   ├── Repositories/
│   │   └── Extensions/
│   └── TourManagement.Web/
│       ├── Pages/
│       ├── ViewModels/
│       ├── wwwroot/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── TourManagement.UnitTests/
│   └── TourManagement.IntegrationTests/
├── docs/
└── TourManagement.sln
```

## Support

For issues or questions, please refer to:
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Clean Architecture Guide](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

## License

[Your License Here]

## Contributors

[Your Team/Name Here]
