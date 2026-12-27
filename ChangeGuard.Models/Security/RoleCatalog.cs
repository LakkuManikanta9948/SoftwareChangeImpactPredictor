using ChangeGuard.Models;
namespace ChangeGuard.Models.Security;

public static class RoleCatalog
{
    public const string SuperAdmin = "SuperAdmin";
    public const string PlatformAdmin = "PlatformAdmin";
    public const string OrganisationOwner = OrganisationRoles.Owner;
    public const string OrganisationAdmin = OrganisationRoles.Admin;
    public const string ProjectManager = "ProjectManager";
    public const string Developer = OrganisationRoles.Developer;
    public const string SeniorDeveloper = "SeniorDeveloper";
    public const string CodeReviewer = OrganisationRoles.Reviewer;
    public const string QaEngineer = OrganisationRoles.QaEngineer;
    public const string QaLead = "QaLead";
    public const string ReleaseManager = "ReleaseManager";
    public const string DevOpsEngineer = "DevOpsEngineer";
    public const string Auditor = "Auditor";
    public const string ClientStakeholder = "ClientStakeholder";
    public const string ReadOnlyUser = OrganisationRoles.ReadOnlyUser;

    public static readonly (string Key, string Name, RoleScope Scope)[] All =
    [
        (SuperAdmin, "Super Admin", RoleScope.Platform),
        (PlatformAdmin, "Platform Admin", RoleScope.Platform),
        (OrganisationOwner, "Organisation Owner", RoleScope.Organisation),
        (OrganisationAdmin, "Organisation Admin", RoleScope.Organisation),
        (ProjectManager, "Project Manager", RoleScope.Project),
        (Developer, "Developer", RoleScope.Project),
        (SeniorDeveloper, "Senior Developer / Technical Lead", RoleScope.Project),
        (CodeReviewer, "Code Reviewer", RoleScope.Project),
        (QaEngineer, "QA Engineer", RoleScope.Project),
        (QaLead, "QA Lead", RoleScope.Project),
        (ReleaseManager, "Release Manager", RoleScope.Project),
        (DevOpsEngineer, "DevOps Engineer", RoleScope.Project),
        (Auditor, "Auditor", RoleScope.Organisation),
        (ClientStakeholder, "Client / Stakeholder", RoleScope.Project),
        (ReadOnlyUser, "ReadOnly User", RoleScope.Project)
    ];
}