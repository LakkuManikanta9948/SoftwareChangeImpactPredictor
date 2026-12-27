using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ChangeGuard.Models.Core;
namespace ChangeGuard.Models;
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("CHANGEGUARD_CONNECTION_STRING")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=ChangeGuardAI;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        var options = new DbContextOptionsBuilder<DatabaseContext>().UseSqlServer(connection).Options;
        return new DatabaseContext(options);
    }
}