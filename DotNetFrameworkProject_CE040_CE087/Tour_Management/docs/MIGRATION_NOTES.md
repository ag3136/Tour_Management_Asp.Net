# Migration Notes

The legacy ASP.NET Web Forms application was migrated to a .NET 8 Razor Pages application using clean architecture folders under `src/`.

## Key Changes
- Removed System.Web dependencies and replaced Web Forms pages with Razor Pages.
- Replaced ADO.NET SQL command usage with EF Core 8 repositories and services.
- Replaced Web.config configuration with appsettings.json.
- Replaced hard-coded login workflows with ASP.NET Core Identity.
- Replaced Global.asax startup concepts with Program.cs middleware and dependency injection.

## Entity Mapping
- `Tour` table became the `Tour` entity.
- `booking` table became the `Booking` entity.
- `UserInfo` table became the `Customer` entity plus ASP.NET Core Identity users.
