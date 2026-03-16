namespace ConsulDemo;

public class ServiceConfiguration
{
    /// <summary>
    /// 服务名称
    /// </summary>
    public string ServiceName { get; set; }=AppDomain.CurrentDomain.FriendlyName;
    //服务id
    public string ServiceId { get; set; }=Guid.NewGuid().ToString();
    //服务地址
    public Uri ServiceAddress { get; set; } = null ;

}