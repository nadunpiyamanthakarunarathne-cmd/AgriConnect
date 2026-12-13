using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Controllers;

[ApiController]
[Route("api/admin")]
public class AuthController(AdminDbContext db, JwtSettings jwt, IAuditService audit) : ControllerBase
{
    /// <summary>Administrator login. Returns a JWT with role = Admin.</summary>
    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var admin = await db.AdminUsers.SingleOrDefaultAsync(a => a.Username == request.Username);
        if (admin is null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            return Unauthorized(new { error = "Invalid username or password." });

        var (token, expires) = TokenFactory.Create(jwt, admin.Id.ToString(), admin.FullName, UserRole.Admin);

        audit.Record(admin.Id, admin.Username, "AdminLogin", "AdminUser", admin.Id.ToString(),
            "Administrator logged in");
        await db.SaveChangesAsync();

        return new LoginResponse(token, expires, admin.FullName);
    }
}
