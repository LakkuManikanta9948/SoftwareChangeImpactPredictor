# ChangeGuard AI

**Before changing code, know what could break.**

A multi-tenant SaaS platform for evidence-based software change impact intelligence. The MVP focuses on C#/.NET repositories. Deterministic static analysis is the source of truth; AI is an optional explanation layer and must never invent dependencies or test results.

## Portfolio-style layered architecture

- ChangeGuard.Models — domain entities, Identity types, EF Core DbContext and migrations.
- ChangeGuard.Service — application use cases, interfaces, validation and analysis orchestration.
- ChangeGuard.UI — ASP.NET Core MVC SaaS interface.
- ChangeGuard.API — ASP.NET Core Web API for integrations and external clients.
- ChangeGuard.Worker — background indexing and analysis jobs.
- ChangeGuard.Tests — unit, integration, security and architecture tests.

Dependency direction: UI/API/Worker → Service → Models.

## Stack
.NET 10, C#, ASP.NET Core MVC, ASP.NET Core Web API, SQL Server, EF Core, Roslyn, GitHub API, xUnit, Playwright and Docker.

## Build
Install the .NET 10 SDK and SQL Server, configure ConnectionStrings:DefaultConnection using User Secrets or environment variables, then run:

    dotnet restore ChangeGuard.sln
    dotnet build ChangeGuard.sln
    dotnet test ChangeGuard.sln
    dotnet run --project src/ChangeGuard.UI

Never commit credentials. Production uses SQL Server; no production in-memory database is configured.

See docs/ARCHITECTURE.md and docs/IMPLEMENTATION-PLAN.md. Features are complete only after implementation, build and relevant tests have actually executed.
