using ChangeGuard.Models;
using Microsoft.EntityFrameworkCore;
namespace ChangeGuard.Service.Organisations;
public interface IOrganisationService
{
    Task<IReadOnlyList<Organisation>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Organisation?> GetForUserAsync(Guid organisationId, Guid userId, CancellationToken cancellationToken = default);
    Task<Organisation> CreateAsync(Guid userId, string name, CancellationToken cancellationToken = default);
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

    private static string Slugify(string value)
    {
        var chars = value.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = string.Join('-', new string(chars).Split('-', StringSplitOptions.RemoveEmptyEntries));
        return slug.Length > 80 ? slug[..80].Trim('-') : slug;
    }
}