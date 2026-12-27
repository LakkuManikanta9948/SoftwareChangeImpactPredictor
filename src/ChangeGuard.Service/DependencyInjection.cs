using Microsoft.Extensions.DependencyInjection;

namespace ChangeGuard.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddChangeGuardServices(this IServiceCollection services)
    {
        // Register application use cases here as implementation phases are delivered.
        return services;
    }
}
