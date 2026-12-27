namespace ChangeGuard.Models.Security;

public static class PermissionCatalog
{
    public const string OrganisationView = "organisation.view";
    public const string OrganisationUpdate = "organisation.update";
    public const string OrganisationManageUsers = "organisation.manage_users";
    public const string OrganisationManageRoles = "organisation.manage_roles";
    public const string ProjectCreate = "project.create";
    public const string ProjectView = "project.view";
    public const string ProjectUpdate = "project.update";
    public const string ProjectDelete = "project.delete";
    public const string RepositoryConnect = "repository.connect";
    public const string RepositoryDisconnect = "repository.disconnect";
    public const string RepositoryView = "repository.view";
    public const string RepositoryAnalyse = "repository.analyse";
    public const string CodeViewEvidence = "code.view_evidence";
    public const string ImpactRequest = "impact.request";
    public const string ImpactView = "impact.view";
    public const string ImpactReview = "impact.review";
    public const string ImpactExport = "impact.export";
    public const string DependencyView = "dependency.view";
    public const string TestCaseCreate = "testcase.create";
    public const string TestCaseUpdate = "testcase.update";
    public const string TestExecute = "test.execute";
    public const string TestResultsView = "test.results.view";
    public const string ReviewSubmit = "review.submit";
    public const string ReleaseCreate = "release.create";
    public const string ReleaseApprove = "release.approve";
    public const string AuditView = "audit.view";
    public const string BillingView = "billing.view";
    public const string BillingManage = "billing.manage";
    public const string IntegrationManage = "integration.manage";
    public const string PlatformManage = "platform.manage";
    public const string PlatformUsersManage = "platform.users.manage";
    public const string SupportAccessRequest = "support.access.request";
    public const string SupportAccessApprove = "support.access.approve";
    public const string JobsView = "jobs.view";
    public const string JobsRetry = "jobs.retry";
    public const string QaSignoff = "qa.signoff";
    public const string TechnicalReviewApprove = "technical_review.approve";
    public const string StakeholderComment = "stakeholder.comment";

    public static readonly string[] All =
    [
        OrganisationView, OrganisationUpdate, OrganisationManageUsers, OrganisationManageRoles,
        ProjectCreate, ProjectView, ProjectUpdate, ProjectDelete, RepositoryConnect, RepositoryDisconnect,
        RepositoryView, RepositoryAnalyse, CodeViewEvidence, ImpactRequest, ImpactView, ImpactReview,
        ImpactExport, DependencyView, TestCaseCreate, TestCaseUpdate, TestExecute, TestResultsView,
        ReviewSubmit, ReleaseCreate, ReleaseApprove, AuditView, BillingView, BillingManage,
        IntegrationManage, PlatformManage, PlatformUsersManage, SupportAccessRequest, SupportAccessApprove,
        JobsView, JobsRetry, QaSignoff, TechnicalReviewApprove, StakeholderComment
    ];
}