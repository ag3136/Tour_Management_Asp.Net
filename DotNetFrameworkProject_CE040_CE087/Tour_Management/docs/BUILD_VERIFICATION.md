# Build Verification

Build verification is expected to be performed by the pipeline after transformation. The generated project uses SDK-style .NET 8 project files and .NET 8-compatible packages.

## Compatibility Fixes
- Target framework set to `net8.0`.
- EF Core packages set to `8.0.0`.
- ASP.NET Core framework reference is provided by `Microsoft.NET.Sdk.Web`.
- Legacy Web Forms files were removed during cleanup.
