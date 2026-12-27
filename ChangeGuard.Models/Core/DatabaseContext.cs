using ChangeGuard.Models;
using ChangeGuard.Models.Security;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ChangeGuard.Models.Core;
public sealed class DatabaseContext(DbContextOptions<DatabaseContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<OrganisationMember> OrganisationMembers => Set<OrganisationMember>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RoleDefinition> RoleDefinitions => Set<RoleDefinition>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMembership> ProjectMemberships => Set<ProjectMembership>();
    public DbSet<PermissionOverride> PermissionOverrides => Set<PermissionOverride>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ApprovalWorkflow> ApprovalWorkflows => Set<ApprovalWorkflow>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Organisation>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
        });
        builder.Entity<OrganisationMember>(entity =>
        {
            entity.Property(x => x.Role).HasMaxLength(40).IsRequired();
            entity.HasIndex(x => new { x.OrganisationId, x.UserId }).IsUnique();
            entity.HasIndex(x => new { x.UserId, x.OrganisationId });
            entity.HasOne(x => x.Organisation).WithMany(x => x.Members).HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User).WithMany(x => x.OrganisationMemberships).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Permission>(e => { e.HasIndex(x => x.Key).IsUnique(); e.Property(x => x.Key).HasMaxLength(120).IsRequired(); });
        builder.Entity<RoleDefinition>(e =>
        {
            e.HasIndex(x => new { x.OrganisationId, x.Key }).IsUnique();
            e.Property(x => x.Key).HasMaxLength(80).IsRequired();
            e.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
        });
        builder.Entity<RolePermission>(e =>
        {
            e.HasKey(x => new { x.RoleId, x.PermissionId });
            e.HasOne(x => x.Role).WithMany(x => x.Permissions).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Permission).WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Project>(e =>
        {
            e.HasIndex(x => new { x.OrganisationId, x.Slug }).IsUnique();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
        });
        builder.Entity<ProjectMembership>(e =>
        {
            e.HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique();
            e.HasIndex(x => new { x.OrganisationId, x.UserId });
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<RoleDefinition>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PermissionOverride>(e =>
        {
            e.Property(x => x.PermissionKey).HasMaxLength(120).IsRequired();
            e.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            e.HasIndex(x => new { x.UserId, x.PermissionKey, x.ExpiresAtUtc });
        });
        builder.Entity<AuditLog>(e =>
        {
            e.Property(x => x.Action).HasMaxLength(120).IsRequired();
            e.Property(x => x.ResourceType).HasMaxLength(100).IsRequired();
            e.Property(x => x.Outcome).HasMaxLength(40).IsRequired();
            e.HasIndex(x => new { x.OrganisationId, x.OccurredAtUtc });
            e.HasIndex(x => new { x.ActorUserId, x.OccurredAtUtc });
        });
        builder.Entity<ApprovalWorkflow>(e => e.Property(x => x.Name).HasMaxLength(160).IsRequired());
        builder.Entity<ApprovalStep>(e =>
        {
            e.HasIndex(x => new { x.WorkflowId, x.Sequence }).IsUnique();
            e.Property(x => x.RequiredPermission).HasMaxLength(120).IsRequired();
            e.Property(x => x.Status).HasMaxLength(30).IsRequired();
            e.Property(x => x.Decision).HasMaxLength(40);
        });
    }
}