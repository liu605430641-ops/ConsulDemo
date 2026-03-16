using Consul;
using Consul.AspNetCore;
using ConsulDemo;
using Microsoft.Extensions.DependencyInjection;


namespace ConsulDemo;


public static class ConsulRegistrationExtensions
{
    public static IServiceCollection AddConsulService(this IServiceCollection services,
        Action<ServiceConfiguration> serviceConfigure,
        ServiceCheckConfiguration serviceCheckConfiguration)
    {
        //代码注释: 创建一个 ServiceConfiguration 实例，并通过 serviceConfigure 委托配置它。
        var serviceConfiguration = new ServiceConfiguration();
        serviceConfigure.Invoke(serviceConfiguration);

        var healthCheckUri = new UriBuilder(serviceConfiguration.ServiceAddress)
        {
            Path = serviceCheckConfiguration.Path
        };

        services.AddConsulServiceRegistration(serviceRegistration =>
        {
            serviceRegistration.ID = serviceConfiguration.ServiceId;
            serviceRegistration.Name = serviceConfiguration.ServiceName;
            serviceRegistration.Address = serviceConfiguration.ServiceAddress.Host;
            serviceRegistration.Port = serviceConfiguration.ServiceAddress.Port;
            serviceRegistration.Check = new AgentServiceCheck
            {
                HTTP = healthCheckUri.ToString(),
                Interval = TimeSpan.FromMilliseconds(serviceCheckConfiguration.Interval),
                Timeout = TimeSpan.FromMilliseconds(serviceCheckConfiguration.Timeout),
                DeregisterCriticalServiceAfter = TimeSpan.FromMilliseconds(serviceCheckConfiguration.Deregister),
            };
        });

        return services;
    }
}
