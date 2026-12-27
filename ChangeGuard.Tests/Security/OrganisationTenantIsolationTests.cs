using ChangeGuard.Models;
using ChangeGuard.Models.Core;
using ChangeGuard.Service.Organisations;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ChangeGuard.Tests.Security;
public sealed class OrganisationTenantIsolationTests
{
    [Fact]
    public async Task User_OnlySeesOrganisationsWhereTheyHaveMembership()
    {
        await using var db = CreateDatabase();
        var userA = new ApplicationUser { Id = Guid.NewGuid(), UserName = "a@example.test", Email = "a@example.test" };
        var userB = new ApplicationUser { Id = Guid.NewGuid(), UserName = "b@example.test", Email = "b@example.test" };
        var orgA = new Organisation { Id = Guid.NewGuid(), Name = "Tenant A", Slug = "tenant-a" };
        var orgB = new Organisation { Id = Guid.NewGuid(), Name = "Tenant B", Slug = "tenant-b" };
        db.Users.AddRange(userA, userB);
        db.Organisations.AddRange(orgA, orgB);
        db.OrganisationMembers.AddRange(
            new OrganisationMember { OrganisationId = orgA.Id, UserId = userA.Id, Role = OrganisationRoles.Owner, Organisation = orgA, User = userA },
            new OrganisationMember { OrganisationId = orgB.Id, UserId = userB.Id, Role = OrganisationRoles.Owner, Organisation = orgB, User = userB });
        await db.SaveChangesAsync();

        var service = new OrganisationService(db);
        var visible = await service.GetForUserAsync(userA.Id);

        var only = Assert.Single(visible);
        Assert.Equal(orgA.Id, only.Id);
    }

    [Fact]
    public async Task User_CannotReadMembersOfAnotherOrganisation()
    {
        await using var db = CreateDatabase();
        var outsider = new ApplicationUser { Id = Guid.NewGuid(), UserName = "outsider@example.test", Email = "outsider@example.test" };
        var tenant = new Organisation { Id = Guid.NewGuid(), Name = "Private Tenant", Slug = "private-tenant" };
        db.Users.Add(outsider);
        db.Organisations.Add(tenant);
        await db.SaveChangesAsync();

        var service = new OrganisationService(db);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.GetMembersAsync(tenant.Id, outsider.Id));
    }

    [Fact]
    public async Task User_CannotAddMembersToAnotherOrganisation()
    {
        await using var db = CreateDatabase();
        var outsider = new ApplicationUser { Id = Guid.NewGuid(), UserName = "outsider2@example.test", Email = "outsider2@example.test" };
        var tenant = new Organisation { Id = Guid.NewGuid(), Name = "Private Tenant", Slug = "private-tenant-2" };
        db.Users.Add(outsider);
        db.Organisations.Add(tenant);
        await db.SaveChangesAsync();

        var service = new OrganisationService(db);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.AddMemberByEmailAsync(tenant.Id, outsider.Id, "new@example.test", OrganisationRoles.Developer));
    }

    private static DatabaseContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        return new DatabaseContext(options);
    }
}