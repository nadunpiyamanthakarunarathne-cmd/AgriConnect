namespace AgriConnect.Shared.Contracts.Security;

/// <summary>Bound from the "Jwt" configuration section. Same values in every service.</summary>
public sealed class JwtSettings
{
    public string Key { get; set; } = "";          // >= 32 characters (HS256)
    public string Issuer { get; set; } = "AgriConnect";
    public string Audience { get; set; } = "AgriConnectClients";
    public int ExpiryMinutes { get; set; } = 60;
}
