using ChangeGuard.Models;
using ChangeGuard.Models.Core;
using ChangeGuard.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace ChangeGuard.Service.Security;

public sealed class PermissionService(DatabaseContext db) : IPermissionService
{
    public async Task<bool> HasPermissionAsync(Guid userId, string permissionKey, Guid? organisationId = null,
        Guid? projectId = null, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var overrides = db.PermissionOverrides.AsNoTracking().Where(x => x.UserId == userId &&
            x.PermissionKey == permissionKey && (!x.ExpiresAtUtc.HasValue || x.ExpiresAtUtc > now) &&
            (x.OrganisationId == null || x.OrganisationId == organisationId) &&
            (x.ProjectId == null || x.ProjectId == projectId));
        var explicitOverride = await overrides.OrderByDescending(x => x.ProjectId != null)
            .ThenByDescending(x => x.OrganisationId != null).FirstOrDefaultAsync(cancellationToken);
        if (explicitOverride is not null) return explicitOverride.Effect == PermissionEffect.Allow;

        var platformAllowed = await (
            from ur in db.UserRoles
            join identityRole in db.Roles on ur.RoleId equals identityRole.Id
            join role in db.RoleDefinitions on identityRole.Name equals role.Key
            join rp in db.RolePermissions on role.Id equals rp.RoleId
            join permission in db.Permissions on rp.PermissionId equals permission.Id
            where ur.UserId == userId && permission.Key == permissionKey &&
                  (identityRole.Name == RoleCatalog.SuperAdmin || identityRole.Name == RoleCatalog.PlatformAdmin)
            select identityRole.Name).AnyAsync(cancellationToken);
        if (platformAllowed) return true;

        if (projectId.HasValue)
        {
            var projectRoleAllowed = await (
                from membership in db.ProjectMemberships
                join project in db.Projects on membership.ProjectId equals project.Id
                join role in db.RoleDefinitions on membership.RoleId equals role.Id
                join rp in db.RolePermissions on role.Id equals rp.RoleId
                join permission in db.Permissions on rp.PermissionId equals permission.Id
                where membership.UserId == userId && membership.ProjectId == projectId &&
                      project.IsActive && membership.OrganisationId == project.OrganisationId &&
                      (!membership.ExpiresAtUtc.HasValue || membership.ExpiresAtUtc > now) &&
                      (!organisationId.HasValue || project.OrganisationId == organisationId) &&
                      role.IsActive && permission.Key == permissionKey
                select role.Id).AnyAsync(cancellationToken);
            if (projectRoleAllowed) return true;
        }

        if (!organisationId.HasValue) return false;
        return await (
            from membership in db.OrganisationMembers
            join role in db.RoleDefinitions on membership.Role equals role.Key
            join rp in db.RolePermissions on role.Id equals rp.RoleId
            join permission in db.Permissions on rp.PermissionId equals permission.Id
            where membership.UserId == userId && membership.OrganisationId == organisationId &&
                  role.IsActive && permission.Key == permissionKey &&
                  role.Scope == RoleScope.Organisation
            select role.Id).AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetPermissionsAsync(Guid userId, Guid? organisationId = null,
        Guid? projectId = null, CancellationToken cancellationToken = default)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var now = DateTimeOffset.UtcNow;
        var platform = await (
            from ur in db.UserRoles join identityRole in db.Roles on ur.RoleId equals identityRole.Id
            join role in db.RoleDefinitions on identityRole.Name equals role.Key
            join rp in db.RolePermissions on role.Id equals rp.RoleId
            join p in db.Permissions on rp.PermissionId equals p.Id
            where ur.UserId == userId && (identityRole.Name == RoleCatalog.SuperAdmin || identityRole.Name == RoleCatalog.PlatformAdmin)
            select p.Key).ToListAsync(cancellationToken);
        keys.UnionWith(platform);

        if (organisationId.HasValue)
        {
            var org = await (
                from m in db.OrganisationMembers join role in db.RoleDefinitions on m.Role equals role.Key
                join rp in db.RolePermissions on role.Id equals rp.RoleId
                join p in db.Permissions on rp.PermissionId equals p.Id
                where m.UserId == userId && m.OrganisationId == organisationId &&
                      role.Scope == RoleScope.Organisation && role.IsActive
                select p.Key).ToListAsync(cancellationToken);
            keys.UnionWith(org);
        }

        if (projectId.HasValue)
        {
            var project = await (
                from m in db.ProjectMemberships join projectEntity in db.Projects on m.ProjectId equals projectEntity.Id
                join role in db.RoleDefinitions on m.RoleId equals role.Id
                join rp in db.RolePermissions on role.Id equals rp.RoleId
                join p in db.Permissions on rp.PermissionId equals p.Id
                where m.UserId == userId && m.ProjectId == projectId && projectEntity.IsActive &&
                      m.OrganisationId == projectEntity.OrganisationId &&
                      (!organisationId.HasValue || projectEntity.OrganisationId == organisationId) &&
                      role.IsActive && (!m.ExpiresAtUtc.HasValue || m.ExpiresAtUtc > now)
                select p.Key).ToListAsync(cancellationToken);
            keys.UnionWith(project);
        }

        var overrides = await db.PermissionOverrides.AsNoTracking().Where(x => x.UserId == userId &&
            (!x.ExpiresAtUtc.HasValue || x.ExpiresAtUtc > now) &&
            (x.OrganisationId == null || x.OrganisationId == organisationId) &&
            (x.ProjectId == null || x.ProjectId == projectId)).ToListAsync(cancellationToken);
        foreach (var item in overrides)
            if (item.Effect == PermissionEffect.Allow) keys.Add(item.PermissionKey);
            else keys.Remove(item.PermissionKey);
        return keys.OrderBy(x => x).ToArray();
    }
}