namespace ChangeGuard.Models;
public sealed class OrganisationMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = OrganisationRoles.ReadOnlyUser;
    public DateTimeOffset JoinedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Organisation Organisation { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}