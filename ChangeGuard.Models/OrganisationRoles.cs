namespace ChangeGuard.Models;
public static class OrganisationRoles
{
    public const string Owner = "Owner";
    public const string Admin = "Admin";
    public const string Developer = "Developer";
    public const string Reviewer = "Reviewer";
    public const string QaEngineer = "QA Engineer";
    public const string ReadOnlyUser = "ReadOnly User";
    public static readonly string[] All = [Owner, Admin, Developer, Reviewer, QaEngineer, ReadOnlyUser];
}