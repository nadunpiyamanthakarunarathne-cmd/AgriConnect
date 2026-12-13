using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgriConnect.Shared.Contracts.Messaging;

public static class PeerServiceExtensions
{
    /// <summary>
    /// Registers a named HttpClient for calling another service directly.
    /// Config read: "Peers:{name}:BaseUrl" (e.g. Peers:SupplierService:BaseUrl = http://localhost:5002/)
    /// and the shared "ServiceKey". Use: factory.CreateClient("SupplierService").
    /// </summary>
    public static IServiceCollection AddPeerService(this IServiceCollection services, IConfiguration config, string name)
    {
        var baseUrl = config[$"Peers:{name}:BaseUrl"]
            ?? throw new InvalidOperationException($"Missing configuration 'Peers:{name}:BaseUrl'.");
        var key = config["ServiceKey"] ?? "";
        services.AddHttpClient(name, c =>
        {
            c.BaseAddress = new Uri(baseUrl);
            c.DefaultRequestHeaders.Add(ServiceHeaders.ServiceKey, key);
            c.Timeout = TimeSpan.FromSeconds(10);
        });
        return services;
    }
}
