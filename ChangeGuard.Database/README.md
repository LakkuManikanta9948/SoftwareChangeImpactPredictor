# ChangeGuard Database

This folder mirrors Portfolio.Database for reviewed SQL scripts and database operations. EF Core migrations and the model snapshot are maintained in ChangeGuard.Models/Migrations.

Create and apply migrations from the repository root:

    dotnet ef migrations add InitialIdentityAndOrganisations --project ChangeGuard.Models/ChangeGuard.Models.csproj --startup-project ChangeGuard.UI/ChangeGuard.UI.csproj --context ChangeGuard.Models.Core.DatabaseContext --output-dir Migrations
    dotnet ef database update --project ChangeGuard.Models/ChangeGuard.Models.csproj --startup-project ChangeGuard.UI/ChangeGuard.UI.csproj --context ChangeGuard.Models.Core.DatabaseContext

Never commit credentials or production data.