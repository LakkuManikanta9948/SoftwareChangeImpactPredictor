using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ChangeGuard.Models.Core;
public sealed class DatabaseContext(DbContextOptions<DatabaseContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<OrganisationMember> OrganisationMembers => Set<OrganisationMember>();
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
    }
}