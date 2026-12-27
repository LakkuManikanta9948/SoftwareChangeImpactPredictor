namespace ChangeGuard.Service.Security;

public interface IPermissionService
{
    Task<bool> HasPermissionAsync(Guid userId, string permissionKey, Guid? organisationId = null,
        Guid? projectId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetPermissionsAsync(Guid userId, Guid? organisationId = null,
        Guid? projectId = null, CancellationToken cancellationToken = default);
}