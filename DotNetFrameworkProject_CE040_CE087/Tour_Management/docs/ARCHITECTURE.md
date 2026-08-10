# Architecture

The application follows clean architecture principles inside one SDK-style .NET 8 web project.

## Layers
- Domain: entities, repository contracts, service contracts, and domain exceptions.
- Application: DTOs and business services.
- Infrastructure: EF Core DbContext, repositories, and database seeding.
- Web: Razor Pages, layout, static files, authentication pages, and UI workflows.

Dependencies point inward: Web depends on Application and Domain abstractions through dependency injection; Infrastructure implements Domain repository contracts.
