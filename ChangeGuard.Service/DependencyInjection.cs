using ChangeGuard.Service.Organisations;
using ChangeGuard.Models.Security;
using ChangeGuard.Service.Security;
using Microsoft.Extensions.DependencyInjection;
namespace ChangeGuard.Service;
public static class DependencyInjection
{
    public static IServiceCollection AddChangeGuardServices(this IServiceCollection services)
    {
        services.AddScoped<IOrganisationService, OrganisationService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<RbacSeeder>();
        return services;
    }
}