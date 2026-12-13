using AgriConnect.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgriConnect.Shared.Contracts.Security;

/// <summary>Protects service-to-service endpoints with the shared X-Service-Key header.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ServiceKeyAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var expected = context.HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()["ServiceKey"];

        var supplied = context.HttpContext.Request.Headers[ServiceHeaders.ServiceKey].FirstOrDefault();
        if (string.IsNullOrEmpty(expected) || supplied != expected)
            context.Result = new UnauthorizedObjectResult(new { error = "Invalid or missing service key." });
    }
}
