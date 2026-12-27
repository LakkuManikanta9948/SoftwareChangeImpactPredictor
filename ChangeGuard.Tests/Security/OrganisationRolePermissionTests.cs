using ChangeGuard.Models;
using ChangeGuard.Models.Core;
using ChangeGuard.Service.Organisations;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ChangeGuard.Tests.Security;
public sealed class OrganisationRolePermissionTests
{
    [Fact]
    public async Task ReadOnlyMember_CannotInviteUsers()
    {
        await using var db = CreateDatabase();
        var actor = new ApplicationUser { Id = Guid.NewGuid(), UserName = "reader@example.test" };
        var org = new Organisation { Id = Guid.NewGuid(), Name = "Team", Slug = "team-reader" };
        db.Users.Add(actor);
        db.Organisations.Add(org);
        db.OrganisationMembers.Add(new OrganisationMember { OrganisationId = org.Id, UserId = actor.Id, Role = OrganisationRoles.ReadOnlyUser, Organisation = org, User = actor });
        await db.SaveChangesAsync();

        var service = new OrganisationService(db);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.AddMemberByEmailAsync(org.Id, actor.Id, "new@example.test", OrganisationRoles.Developer));
    }

    [Fact]
    public async Task Admin_CannotGrantAdminRole()
    {
        await using var db = CreateDatabase();
        var actor = new ApplicationUser { Id = Guid.NewGuid(), UserName = "admin@example.test" };
        var org = new Organisation { Id = Guid.NewGuid(), Name = "Team", Slug = "team-admin" };
        db.Users.Add(actor);
        db.Organisations.Add(org);
        db.OrganisationMembers.Add(new OrganisationMember { OrganisationId = org.Id, UserId = actor.Id, Role = OrganisationRoles.Admin, Organisation = org, User = actor });
        await db.SaveChangesAsync();

        var service = new OrganisationService(db);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.AddMemberByEmailAsync(org.Id, actor.Id, "new@example.test", OrganisationRoles.Admin));
    }

    private static DatabaseContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>().UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options;
        return new DatabaseContext(options);
    }
}