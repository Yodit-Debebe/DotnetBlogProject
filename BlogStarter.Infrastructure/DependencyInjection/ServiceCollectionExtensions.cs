using Microsoft.Extensions.DependencyInjection;

namespace BlogStarter.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // register services later
        return services;
    }
}