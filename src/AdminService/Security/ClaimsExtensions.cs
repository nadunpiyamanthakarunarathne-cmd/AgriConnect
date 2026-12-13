using System.Security.Claims;

namespace AgriConnect.AdminService.Security;

public static class ClaimsExtensions
{
    public static int GetAdminId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirst("sub")?.Value ?? throw new InvalidOperationException("Missing 'sub' claim."));

    public static string GetAdminName(this ClaimsPrincipal user) =>
        user.FindFirst("name")?.Value ?? "unknown";
}
