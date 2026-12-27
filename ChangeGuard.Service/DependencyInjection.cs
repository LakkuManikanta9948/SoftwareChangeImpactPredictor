using ChangeGuard.Service.Organisations;
using Microsoft.Extensions.DependencyInjection;
namespace ChangeGuard.Service;
public static class DependencyInjection
{
    public static IServiceCollection AddChangeGuardServices(this IServiceCollection services)
    {
        services.AddScoped<IOrganisationService, OrganisationService>();
        return services;
    }
}