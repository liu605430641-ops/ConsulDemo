using Microsoft.Extensions.DependencyInjection;

namespace ConsulDemo;

public static class ConsulServiceDiscoveryExtension
{
    public static IServiceCollection AddConsulClient(this IServiceCollection services)
    {
        services.AddSingleton<IServiceClient, ConsulServiceClient>();
        return services;
    }
}
