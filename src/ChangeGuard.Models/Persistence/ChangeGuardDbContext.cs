using ChangeGuard.Models.Identity;
using ChangeGuard.Models.Organisations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChangeGuard.Models.Persistence;

public sealed class ChangeGuardDbContext(DbContextOptions<ChangeGuardDbContext> options)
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
            entity.HasOne(x => x.Organisation).WithMany(x => x.Members)
                .HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
