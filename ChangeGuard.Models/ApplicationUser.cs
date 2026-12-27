using Microsoft.AspNetCore.Identity;
namespace ChangeGuard.Models;
public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<OrganisationMember> OrganisationMemberships { get; set; } = new List<OrganisationMember>();
}