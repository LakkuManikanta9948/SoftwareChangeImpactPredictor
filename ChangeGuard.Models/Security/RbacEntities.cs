namespace ChangeGuard.Models.Security;

public enum RoleScope { Platform = 1, Organisation = 2, Project = 3 }
public enum PermissionEffect { Allow = 1, Deny = 2 }

public sealed class Permission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Key { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public sealed class RoleDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public RoleScope Scope { get; set; }
    public bool IsSystemRole { get; set; } = true;
    public Guid? OrganisationId { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<RolePermission> Permissions { get; set; } = new List<RolePermission>();
}

public sealed class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public RoleDefinition Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public sealed class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ProjectMembership
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid OrganisationId { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}

public sealed class PermissionOverride
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? OrganisationId { get; set; }
    public Guid? ProjectId { get; set; }
    public string PermissionKey { get; set; } = string.Empty;
    public PermissionEffect Effect { get; set; }
    public Guid GrantedByUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}

public sealed class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? OrganisationId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string? ResourceId { get; set; }
    public string Outcome { get; set; } = "Succeeded";
    public string? Reason { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ApprovalWorkflow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = "Change approval";
    public bool IsActive { get; set; } = true;
}

public sealed class ApprovalStep
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkflowId { get; set; }
    public int Sequence { get; set; }
    public string RequiredPermission { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public Guid? ActorUserId { get; set; }
    public DateTimeOffset? DecidedAtUtc { get; set; }
    public string? Decision { get; set; }
    public string? Comments { get; set; }
    public string? EvidenceJson { get; set; }
}