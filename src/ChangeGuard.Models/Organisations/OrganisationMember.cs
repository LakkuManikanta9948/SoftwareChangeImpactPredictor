namespace ChangeGuard.Models.Organisations;

public sealed class OrganisationMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "ReadOnlyUser";
    public DateTimeOffset JoinedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Organisation Organisation { get; set; } = null!;
}
