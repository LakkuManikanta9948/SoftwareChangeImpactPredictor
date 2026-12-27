using ChangeGuard.Models.Security;
using Xunit;

namespace ChangeGuard.Tests.Security;

public sealed class RoleCatalogTests
{
    [Fact]
    public void Catalog_contains_all_fifteen_requested_roles()
    {
        Assert.Equal(15, RoleCatalog.All.Length);
        Assert.Equal(15, RoleCatalog.All.Select(x => x.Key).Distinct().Count());
    }

    [Fact]
    public void Platform_roles_are_not_organisation_or_project_roles()
    {
        Assert.Equal(RoleScope.Platform, RoleCatalog.All.Single(x => x.Key == RoleCatalog.SuperAdmin).Scope);
        Assert.Equal(RoleScope.Platform, RoleCatalog.All.Single(x => x.Key == RoleCatalog.PlatformAdmin).Scope);
    }

    [Fact]
    public void Permission_catalog_has_unique_keys()
    {
        Assert.Equal(PermissionCatalog.All.Length, PermissionCatalog.All.Distinct(StringComparer.Ordinal).Count());
    }
}