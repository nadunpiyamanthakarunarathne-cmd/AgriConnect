using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AgriConnect.Shared.Contracts.Messaging;

/// <summary>
/// Used by Farmer/Supplier/Officer services to (1) report platform events to the
/// AdminService and (2) ask whether an account is still allowed to act.
/// Publishing never throws: a failure in monitoring must not break a business operation.
/// </summary>
public interface IAdminEventPublisher
{
    Task PublishAsync(PlatformEventDto evt, CancellationToken ct = default);

    /// <summary>False only if the AdminService says the account is Suspended.
    /// Fail-open: if AdminService is unreachable the account is treated as active.</summary>
    Task<bool> IsAccountActiveAsync(UserRole role, string externalUserId, CancellationToken ct = default);
}

public sealed class AdminEventPublisher(HttpClient http, ILogger<AdminEventPublisher> logger) : IAdminEventPublisher
{
    public async Task PublishAsync(PlatformEventDto evt, CancellationToken ct = default)
    {
        try
        {
            using var res = await http.PostAsJsonAsync("api/events", evt, ct);
            if (!res.IsSuccessStatusCode)
                logger.LogWarning("AdminService rejected event {Type}: {Status}", evt.EventType, res.StatusCode);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not publish event {Type} to AdminService", evt.EventType);
        }
    }

    public async Task<bool> IsAccountActiveAsync(UserRole role, string externalUserId, CancellationToken ct = default)
    {
        try
        {
            var url = $"api/users/status-check?role={role}&externalId={Uri.EscapeDataString(externalUserId)}";
            var result = await http.GetFromJsonAsync<StatusCheckResponse>(url, ct);
            return result is null || !result.Exists || result.Status == AccountStatus.Active;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Status check failed; assuming account is active");
            return true;
        }
    }
}

public static class AdminEventPublisherExtensions
{
    /// <summary>Config needed: "AdminService:BaseUrl" and "AdminService:ServiceKey".</summary>
    public static IServiceCollection AddAdminEventPublisher(this IServiceCollection services, IConfiguration config)
    {
        var baseUrl = config["AdminService:BaseUrl"] ?? "http://localhost:5004/";
        var key = config["AdminService:ServiceKey"] ?? "";
        services.AddHttpClient<IAdminEventPublisher, AdminEventPublisher>(c =>
        {
            c.BaseAddress = new Uri(baseUrl);
            c.DefaultRequestHeaders.Add(ServiceHeaders.ServiceKey, key);
            c.Timeout = TimeSpan.FromSeconds(5);
        });
        return services;
    }
}
