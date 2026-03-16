namespace ConsulDemo;
public interface IServiceClient
{
    Task<List<string>> GetServicesAsync(string serviceName);


}
