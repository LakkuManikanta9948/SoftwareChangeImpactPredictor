using ChangeGuard.Models;
using Xunit;
namespace ChangeGuard.Tests.Architecture;
public sealed class OrganisationRolesTests
{
    [Fact]
    public void AllSixOrganisationRoles_AreDefined()
    {
        Assert.Equal(6, OrganisationRoles.All.Length);
        Assert.Contains(OrganisationRoles.Owner, OrganisationRoles.All);
        Assert.Contains(OrganisationRoles.Admin, OrganisationRoles.All);
        Assert.Contains(OrganisationRoles.Developer, OrganisationRoles.All);
        Assert.Contains(OrganisationRoles.Reviewer, OrganisationRoles.All);
        Assert.Contains(OrganisationRoles.QaEngineer, OrganisationRoles.All);
        Assert.Contains(OrganisationRoles.ReadOnlyUser, OrganisationRoles.All);
    }
}
