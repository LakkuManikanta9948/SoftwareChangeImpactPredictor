using ChangeGuard.Models;
using ChangeGuard.Models.Core;
using Microsoft.EntityFrameworkCore;
namespace ChangeGuard.Service.Organisations;
public interface IOrganisationService
{
    Task<IReadOnlyList<Organisation>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Organisation?> GetForUserAsync(Guid organisationId, Guid userId, CancellationToken cancellationToken = default);
    Task<Organisation> CreateAsync(Guid userId, string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrganisationMember>> GetMembersAsync(Guid organisationId, Guid actorUserId, CancellationToken cancellationToken = default);
    Task AddMemberByEmailAsync(Guid organisationId, Guid actorUserId, string email, string role, CancellationToken cancellationToken = default);
}
public sealed class OrganisationService(DatabaseContext db) : IOrganisationService
{
    public async Task<IReadOnlyList<Organisation>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await db.OrganisationMembers.AsNoTracking().Where(m => m.UserId == userId && m.Organisation.IsActive)
            .Select(m => m.Organisation).OrderBy(o => o.Name).ToListAsync(cancellationToken);

    public Task<Organisation?> GetForUserAsync(Guid organisationId, Guid userId, CancellationToken cancellationToken = default) =>
        db.Organisations.AsNoTracking().Where(o => o.Id == organisationId && o.IsActive && o.Members.Any(m => m.UserId == userId))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<Organisation> CreateAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim();
        if (normalized.Length is < 2 or > 160) throw new ArgumentException("Organisation name must contain between 2 and 160 characters.", nameof(name));
        var baseSlug = Slugify(normalized);
        if (string.IsNullOrWhiteSpace(baseSlug)) throw new ArgumentException("Organisation name must contain letters or numbers.", nameof(name));
        var slug = baseSlug;
        var suffix = 2;
        while (await db.Organisations.AnyAsync(x => x.Slug == slug, cancellationToken)) slug = $"{baseSlug}-{suffix++}";
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var organisation = new Organisation { Name = normalized, Slug = slug };
        db.Organisations.Add(organisation);
        db.OrganisationMembers.Add(new OrganisationMember { OrganisationId = organisation.Id, UserId = userId, Role = OrganisationRoles.Owner });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return organisation;
    }

    public async Task<IReadOnlyList<OrganisationMember>> GetMembersAsync(Guid organisationId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var isMember = await db.OrganisationMembers.AnyAsync(m => m.OrganisationId == organisationId && m.UserId == actorUserId, cancellationToken);
        if (!isMember) throw new UnauthorizedAccessException("You are not a member of this organisation.");
        return await db.OrganisationMembers.AsNoTracking().Include(m => m.User)
            .Where(m => m.OrganisationId == organisationId).OrderBy(m => m.JoinedAtUtc).ToListAsync(cancellationToken);
    }

    public async Task AddMemberByEmailAsync(Guid organisationId, Guid actorUserId, string email, string role, CancellationToken cancellationToken = default)
    {
        var actor = await db.OrganisationMembers.SingleOrDefaultAsync(m => m.OrganisationId == organisationId && m.UserId == actorUserId, cancellationToken);
        if (actor is null) throw new UnauthorizedAccessException("You are not a member of this organisation.");
        if (actor.Role is not (OrganisationRoles.Owner or OrganisationRoles.Admin))
            throw new UnauthorizedAccessException("Only an Owner or Admin can manage organisation members.");
        if (!OrganisationRoles.All.Contains(role, StringComparer.Ordinal))
            throw new ArgumentException("Select a valid organisation role.", nameof(role));
        if (role == OrganisationRoles.Owner)
            throw new ArgumentException("An Owner role can only be assigned through an ownership transfer.", nameof(role));
        if (role == OrganisationRoles.Admin && actor.Role != OrganisationRoles.Owner)
            throw new UnauthorizedAccessException("Only the Owner can assign the Admin role.");

        var user = await db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == email.Trim().ToUpper(), cancellationToken);
        if (user is null) throw new ArgumentException("No registered user was found with that email address.", nameof(email));
        if (await db.OrganisationMembers.AnyAsync(m => m.OrganisationId == organisationId && m.UserId == user.Id, cancellationToken))
            throw new ArgumentException("This user is already a member of the organisation.", nameof(email));

        db.OrganisationMembers.Add(new OrganisationMember { OrganisationId = organisationId, UserId = user.Id, Role = role });
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string Slugify(string value)
    {
        var chars = value.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = string.Join('-', new string(chars).Split('-', StringSplitOptions.RemoveEmptyEntries));
        return slug.Length > 80 ? slug[..80].Trim('-') : slug;
    }
}