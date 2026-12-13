// TEMPORARY stand-in. Replace with Member 1's Shared.Contracts later.
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Shared.Contracts
{
    public enum UserRole { Admin, Farmer, Supplier, Officer }
    public enum RequestStatus { Pending, UnderReview, Approved, Rejected }
    public enum AccountStatus { Active, Suspended }

    public static class EventTypes
    {
        public const string UserRegistered = "UserRegistered";
        public const string RequestApproved = "RequestApproved";
        public const string RequestRejected = "RequestRejected";
    }

    public record UserRegisteredPayload(UserRole Role, string FullName, string Email, string Region);
    public record PlatformEventDto(string EventType, string ServiceName, int? ActorUserId, int? EntityId,
        decimal? Amount, string? PayloadJson, DateTime OccurredAt);
    public record LoginRequest(string Email, string Password);
    public record LoginResponse(string Token, DateTime ExpiresAt, string FullName);

    public class JwtSettings
    {
        public string Key { get; set; } = "";
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public int ExpiryMinutes { get; set; } = 60;
    }

    public static class TokenFactory
    {
        public static (string Token, DateTime Expires) Create(JwtSettings settings, string userId,
            string fullName, UserRole role)
        {
            var expires = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes);
            var claims = new[]
            {
                new Claim("sub", userId),
                new Claim("name", fullName),
                new Claim("role", role.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
            var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, expires: expires,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }

    // protects /internal endpoints: the caller must send the shared key
    public class ServiceKeyAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            if (context.HttpContext.Request.Headers["X-Service-Key"] != config["ServiceKey"])
                context.Result = new UnauthorizedResult();
        }
    }

    public interface IAdminEventPublisher
    {
        Task PublishAsync(PlatformEventDto platformEvent);
        Task<bool> IsAccountActiveAsync(UserRole role, int userId);
    }

    // until AdminService exists: just write the event in the console
    public class LocalEventPublisher : IAdminEventPublisher
    {
        private readonly ILogger<LocalEventPublisher> _log;
        public LocalEventPublisher(ILogger<LocalEventPublisher> log) => _log = log;

        public Task PublishAsync(PlatformEventDto e)
        {
            _log.LogInformation("Event: {Type} entity {Id}", e.EventType, e.EntityId);
            return Task.CompletedTask;
        }

        public Task<bool> IsAccountActiveAsync(UserRole role, int userId) => Task.FromResult(true);
    }

    public static class SharedExtensions
    {
        public static IServiceCollection AddAgriConnectJwt(this IServiceCollection services, IConfiguration config)
        {
            var settings = config.GetSection("Jwt").Get<JwtSettings>()!;
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    NameClaimType = "name",
                    RoleClaimType = "role"
                };
            });
            return services;
        }

        public static IServiceCollection AddAdminEventPublisher(this IServiceCollection services, IConfiguration config)
        {
            services.AddScoped<IAdminEventPublisher, LocalEventPublisher>();
            return services;
        }

        public static IServiceCollection AddPeerService(this IServiceCollection services, IConfiguration config, string name)
        {
            services.AddHttpClient(name, c => c.BaseAddress = new Uri(config[$"Peers:{name}:BaseUrl"]!));
            return services;
        }
    }
}

namespace Shared.Contracts.Internal
{
    public record QuotationMessage(int QuotationId, int RequestId, int SupplierId, string SupplierName,
        decimal UnitPrice, decimal TotalPrice, int StockQuantity, int DeliveryEstimateDays,
        string ItemName, int Quantity, int FarmerId, string Region);
    public record QuotationSummary(int QuotationId, int SupplierId, string SupplierName, decimal TotalPrice,
        int StockQuantity, int DeliveryEstimateDays);
    public record RequestDecisionMessage(int RequestId, Shared.Contracts.RequestStatus Status, int OfficerId,
        string OfficerName, string? Comment, List<QuotationSummary> Quotations);
}
