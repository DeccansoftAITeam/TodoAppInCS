# C# TodoApi Developer Guide

## Purpose
This document explains how to build, run, test, and maintain the C# API in this repository.

## Scope
- Project: backend-csharp/TodoApi
- Test project: backend-csharp/TodoApi.Tests
- Solution: TodosApp.slnx

## Tech Stack
- .NET 10 (TargetFramework: net10.0)
- ASP.NET Core Minimal API
- OpenAPI support in Development environment
- Entity Framework Core and SQLite packages are referenced
- xUnit test framework for unit tests

## Prerequisites
- .NET SDK 10.x installed

Check installed SDKs:

    dotnet --list-sdks

## Project Structure
- backend-csharp/TodoApi
  - Program.cs: Minimal API startup and endpoint mapping
  - MyMath.cs: Utility methods for Add, Subtract, Multiply, Divide
  - appsettings.json and appsettings.Development.json: Runtime configuration
  - Properties/launchSettings.json: Local profile URLs and environment variables
- backend-csharp/TodoApi.Tests
  - MyMathTests.cs: Unit tests for MyMath methods

## Restore and Build
From repository root:

    dotnet restore TodosApp.slnx
    dotnet build TodosApp.slnx

## Run the C# API
From repository root:

    dotnet run --project backend-csharp/TodoApi

Default local URLs are defined in launch settings:
- HTTP: http://localhost:5074
- HTTPS: https://localhost:7044

## API Endpoints
Current endpoint in Program.cs:
- GET /weatherforecast

In Development, OpenAPI is enabled and available at:
- /openapi/v1.json

## Testing
Run all tests from repository root:

    dotnet test TodosApp.slnx

Run only C# tests:

    dotnet test backend-csharp/TodoApi.Tests/TodoApi.Tests.csproj

## Configuration
- Environment name is controlled by ASPNETCORE_ENVIRONMENT.
- Development profile sets ASPNETCORE_ENVIRONMENT=Development.
- Logging levels are configured in appsettings files.

## Code Notes
- Nullable reference types are enabled.
- Implicit global usings are enabled.
- MyMath.Divide throws DivideByZeroException when divisor is zero.

## Known Warnings
Current restore/build output may show NU1903 package vulnerability warnings, including:
- Microsoft.OpenApi 2.0.0
- SQLitePCLRaw.lib.e_sqlite3 2.1.11

These warnings do not currently block build or test execution, but should be tracked and remediated as dependency updates become available.

## Common Developer Workflow
1. Pull latest changes.
2. Restore packages.
3. Build solution.
4. Run tests.
5. Run API locally.
6. Validate endpoint behavior.

Commands:

    dotnet restore TodosApp.slnx
    dotnet build TodosApp.slnx
    dotnet test TodosApp.slnx
    dotnet run --project backend-csharp/TodoApi

## Troubleshooting
- Build fails with missing SDK:
  - Install .NET 10 SDK.
- Port conflict on run:
  - Stop process using the port or change launchSettings applicationUrl.
- Test failures after code changes:
  - Rebuild, rerun tests, and inspect MyMathTests.cs for expected behavior updates.