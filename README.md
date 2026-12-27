# ChangeGuard AI

**Before changing code, know what could break.**

A multi-tenant SaaS platform for evidence-based software change impact intelligence. The MVP focuses on C#/.NET repositories. Deterministic analysis is the source of truth; AI is an optional explanation layer.

## Portfolio-aligned project structure

The core layout intentionally follows the existing Portfolio repository:

- ChangeGuard.Models — domain entities, Identity and EF Core Core/DatabaseContext.
- ChangeGuard.Service — business services and application use cases.
- ChangeGuard.UI — ASP.NET Core MVC application.
- ChangeGuard.Tests — automated tests.
- ChangeGuard.Database — reviewed SQL scripts and database documentation.

Additional hosts required by this product:
- ChangeGuard.API — ASP.NET Core Web API.
- ChangeGuard.Worker — background repository indexing and analysis jobs.

Dependency direction: UI/API/Worker → Service → Models. Database migrations are maintained with Models, matching Portfolio's EF Core convention.

## Stack
.NET 10, C#, ASP.NET Core MVC/API, SQL Server, EF Core, Roslyn, GitHub API, xUnit, Playwright and Docker.

## Configure local database
Set the connection string using User Secrets (run from ChangeGuard.UI):

    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=ChangeGuardAI;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"

Apply migrations and run:

    dotnet restore ChangeGuard.sln
    dotnet build ChangeGuard.sln
    dotnet ef database update --project ChangeGuard.Models/ChangeGuard.Models.csproj --startup-project ChangeGuard.UI/ChangeGuard.UI.csproj --context ChangeGuard.Models.Core.DatabaseContext
    dotnet run --project ChangeGuard.UI/ChangeGuard.UI.csproj
    dotnet test ChangeGuard.sln

The application intentionally fails fast when no SQL Server connection string is configured. There is no production in-memory database.

## Security
Identity passwords require at least 12 characters with uppercase, lowercase, digit and non-alphanumeric characters. Login lockout is enabled. Organisation queries are scoped by authenticated user membership. Never commit secrets or private source code.
