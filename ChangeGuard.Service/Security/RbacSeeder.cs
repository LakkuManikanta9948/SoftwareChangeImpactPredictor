using ChangeGuard.Models;
using ChangeGuard.Models.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChangeGuard.Models.Security;

public sealed class RbacSeeder(DatabaseContext db, RoleManager<ApplicationRole> roleManager)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        foreach (var key in PermissionCatalog.All)
            if (!await db.Permissions.AnyAsync(x => x.Key == key, cancellationToken))
                db.Permissions.Add(new Permission { Key = key, Category = key.Split('.')[0], Description = key.Replace('.', ' ') });
        await db.SaveChangesAsync(cancellationToken);

        foreach (var role in RoleCatalog.All)
        {
            var definition = await db.RoleDefinitions.SingleOrDefaultAsync(x => x.OrganisationId == null && x.Key == role.Key, cancellationToken);
            if (definition is null)
            {
                definition = new RoleDefinition { Key = role.Key, DisplayName = role.Name, Scope = role.Scope, IsSystemRole = true };
                db.RoleDefinitions.Add(definition);
                await db.SaveChangesAsync(cancellationToken);
            }
            var grants = Grants(role.Key);
            var permissionIds = await db.Permissions.Where(x => grants.Contains(x.Key)).Select(x => x.Id).ToListAsync(cancellationToken);
            var existing = await db.RolePermissions.Where(x => x.RoleId == definition.Id).Select(x => x.PermissionId).ToListAsync(cancellationToken);
            foreach (var permissionId in permissionIds.Except(existing))
                db.RolePermissions.Add(new RolePermission { RoleId = definition.Id, PermissionId = permissionId });
        }

        foreach (var platformRole in new[] { RoleCatalog.SuperAdmin, RoleCatalog.PlatformAdmin })
            if (!await roleManager.RoleExistsAsync(platformRole))
                await roleManager.CreateAsync(new ApplicationRole { Name = platformRole, NormalizedName = platformRole.ToUpperInvariant() });
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string[] Grants(string role) => role switch
    {
        RoleCatalog.SuperAdmin => PermissionCatalog.All,
        RoleCatalog.PlatformAdmin => [PermissionCatalog.OrganisationView, PermissionCatalog.OrganisationUpdate,
            PermissionCatalog.BillingView, PermissionCatalog.AuditView, PermissionCatalog.JobsView,
            PermissionCatalog.IntegrationManage, PermissionCatalog.SupportAccessRequest],
        RoleCatalog.OrganisationOwner => [PermissionCatalog.OrganisationView, PermissionCatalog.OrganisationUpdate,
            PermissionCatalog.OrganisationManageUsers, PermissionCatalog.OrganisationManageRoles,
            PermissionCatalog.ProjectCreate, PermissionCatalog.ProjectView, PermissionCatalog.ProjectUpdate,
            PermissionCatalog.ProjectDelete, PermissionCatalog.RepositoryConnect, PermissionCatalog.RepositoryDisconnect,
            PermissionCatalog.RepositoryView, PermissionCatalog.RepositoryAnalyse, PermissionCatalog.CodeViewEvidence,
            PermissionCatalog.ImpactRequest, PermissionCatalog.ImpactView, PermissionCatalog.ImpactReview,
            PermissionCatalog.ImpactExport, PermissionCatalog.DependencyView, PermissionCatalog.TestResultsView,
            PermissionCatalog.ReleaseCreate, PermissionCatalog.ReleaseApprove, PermissionCatalog.AuditView,
            PermissionCatalog.BillingView, PermissionCatalog.BillingManage, PermissionCatalog.IntegrationManage],
        RoleCatalog.OrganisationAdmin => [PermissionCatalog.OrganisationView, PermissionCatalog.OrganisationUpdate,
            PermissionCatalog.OrganisationManageUsers, PermissionCatalog.ProjectCreate, PermissionCatalog.ProjectView,
            PermissionCatalog.ProjectUpdate, PermissionCatalog.RepositoryConnect, PermissionCatalog.RepositoryDisconnect,
            PermissionCatalog.RepositoryView, PermissionCatalog.RepositoryAnalyse, PermissionCatalog.ImpactRequest,
            PermissionCatalog.ImpactView, PermissionCatalog.ImpactExport, PermissionCatalog.AuditView,
            PermissionCatalog.IntegrationManage],
        RoleCatalog.ProjectManager => [PermissionCatalog.ProjectView, PermissionCatalog.ProjectUpdate,
            PermissionCatalog.RepositoryView, PermissionCatalog.ImpactRequest, PermissionCatalog.ImpactView,
            PermissionCatalog.ImpactReview, PermissionCatalog.ImpactExport, PermissionCatalog.DependencyView,
            PermissionCatalog.ReleaseCreate, PermissionCatalog.TestResultsView],
        RoleCatalog.Developer => [PermissionCatalog.ProjectView, PermissionCatalog.RepositoryView,
            PermissionCatalog.RepositoryAnalyse, PermissionCatalog.CodeViewEvidence, PermissionCatalog.ImpactRequest,
            PermissionCatalog.ImpactView, PermissionCatalog.DependencyView, PermissionCatalog.TestResultsView],
        RoleCatalog.SeniorDeveloper => [PermissionCatalog.ProjectView, PermissionCatalog.RepositoryView,
            PermissionCatalog.RepositoryAnalyse, PermissionCatalog.CodeViewEvidence, PermissionCatalog.ImpactRequest,
            PermissionCatalog.ImpactView, PermissionCatalog.ImpactReview, PermissionCatalog.DependencyView,
            PermissionCatalog.TestResultsView, PermissionCatalog.TechnicalReviewApprove],
        RoleCatalog.CodeReviewer => [PermissionCatalog.ProjectView, PermissionCatalog.RepositoryView,
            PermissionCatalog.ImpactView, PermissionCatalog.ImpactReview, PermissionCatalog.ReviewSubmit,
            PermissionCatalog.CodeViewEvidence, PermissionCatalog.DependencyView, PermissionCatalog.TestResultsView],
        RoleCatalog.QaEngineer => [PermissionCatalog.ProjectView, PermissionCatalog.ImpactView,
            PermissionCatalog.TestCaseCreate, PermissionCatalog.TestCaseUpdate, PermissionCatalog.TestExecute,
            PermissionCatalog.TestResultsView, PermissionCatalog.ImpactExport],
        RoleCatalog.QaLead => [PermissionCatalog.ProjectView, PermissionCatalog.ImpactView,
            PermissionCatalog.TestCaseCreate, PermissionCatalog.TestCaseUpdate, PermissionCatalog.TestExecute,
            PermissionCatalog.TestResultsView, PermissionCatalog.ImpactExport, PermissionCatalog.QaSignoff],
        RoleCatalog.ReleaseManager => [PermissionCatalog.ProjectView, PermissionCatalog.ImpactView,
            PermissionCatalog.TestResultsView, PermissionCatalog.ReleaseCreate, PermissionCatalog.ReleaseApprove,
            PermissionCatalog.ImpactExport],
        RoleCatalog.DevOpsEngineer => [PermissionCatalog.ProjectView, PermissionCatalog.RepositoryView,
            PermissionCatalog.JobsView, PermissionCatalog.JobsRetry, PermissionCatalog.TestResultsView,
            PermissionCatalog.IntegrationManage],
        RoleCatalog.Auditor => [PermissionCatalog.OrganisationView, PermissionCatalog.ProjectView,
            PermissionCatalog.ImpactView, PermissionCatalog.ImpactExport, PermissionCatalog.AuditView,
            PermissionCatalog.TestResultsView],
        RoleCatalog.ClientStakeholder => [PermissionCatalog.ProjectView, PermissionCatalog.ImpactView,
            PermissionCatalog.ReleaseCreate, PermissionCatalog.StakeholderComment, PermissionCatalog.ImpactExport],
        RoleCatalog.ReadOnlyUser => [PermissionCatalog.ProjectView, PermissionCatalog.RepositoryView,
            PermissionCatalog.ImpactView, PermissionCatalog.TestResultsView, PermissionCatalog.ImpactExport],
        _ => []
    };
}