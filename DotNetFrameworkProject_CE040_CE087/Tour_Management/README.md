# Tour Management

This is a .NET 8 Razor Pages application migrated from ASP.NET Web Forms to clean architecture.

## Structure
- `src/TourManagement.Domain`: entities and repository contracts.
- `src/TourManagement.Application`: DTOs and services.
- `src/TourManagement.Infrastructure`: EF Core DbContext and repositories.
- `src/TourManagement.Web`: Razor Pages UI, Identity, configuration, and static assets.
- `tests`: unit and integration test projects.

## Configuration
Update `src/TourManagement.Web/appsettings.json` with a SQL Server connection string before running migrations.

## Running
Use the .NET 8 SDK and run the web project from `src/TourManagement.Web`.
