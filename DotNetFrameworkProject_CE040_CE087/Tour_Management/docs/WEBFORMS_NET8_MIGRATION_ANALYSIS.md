# ASP.NET Web Forms to .NET 8 Migration Analysis

Analysis date: 2026-08-10
Module: Tour_Management
Current framework: ASP.NET Web Forms 4.7.2
Target framework: .NET 8
Rules applied: /studio-app/claude-workspace/versionUpgrade/159/_claude/upgrade-analysis-rules.json

## Inventory

- Web Forms pages: 12
- Code-behind files: 12
- User controls: 0
- Master pages: 0
- Global.asax files: 0
- Configuration files: Web.config, packages.config, Tour_Management.csproj

## Primary migration blockers

1. The project is a legacy non-SDK-style ASP.NET Web Application targeting .NET Framework 4.7.2.
2. System.Web and Web Forms page/control APIs are used throughout markup, code-behind, designer files, project references, and Web.config.
3. Web.config contains ASP.NET Framework-only configuration, System.Web.DataVisualization handlers, CodeDOM compiler configuration, and a localdb .mdf connection string.
4. Pages depend on server controls, postback event handlers, Page_Load lifecycle methods, GridView, SqlDataSource, FileUpload, validators, and Response/Server APIs.
5. Data access is implemented directly in page code-behind with System.Data.SqlClient and ConfigurationManager rather than EF Core 8 repositories/services.
6. Authentication is custom and insecure, including hard-coded admin credentials, plaintext password storage, and SQL string concatenation in login.

## Required migration direction

Migrate this module to a clean .NET 8 architecture with Domain, Application, Infrastructure, and Web layers. Replace Web Forms pages with Razor Pages or MVC views. Replace SqlDataSource and code-behind ADO.NET calls with EF Core 8 repositories and application services. Replace Web.config with appsettings.json and Program.cs middleware/service registration. Replace custom login logic with ASP.NET Core Identity or a secure authentication provider.

## Component complexity

- Simple: AdminProfile.aspx, MainProfilePage.aspx
- Medium: AdminLogin2.aspx, userlogin.aspx, SignUpForm.aspx, Order.aspx, AddTour.aspx
- Complex: DisplayTours.aspx, TourCrud.aspx, usercrud.aspx, allbooking.aspx, mybooking.aspx

## Notes

This document was generated as a persistent migration analysis artifact. No build command was executed.