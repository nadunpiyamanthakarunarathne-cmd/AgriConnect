using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;
using AgriConnect.Shared.Contracts.Security;

namespace OfficerService.Controllers;

[ApiController, Route("api/officers")]
public class OfficersController : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request,
        [FromServices] IAuthService auth, [FromServices] IAdminEventPublisher admin,
        [FromServices] JwtSettings jwtSettings)
    {
        var officer = await auth.ValidateAsync(request.Username, request.Password);
        if (officer == null) return Unauthorized();
        if (!await admin.IsAccountActiveAsync(UserRole.Officer, officer.Id.ToString())) return StatusCode(403);

        var (token, expires) = TokenFactory.Create(jwtSettings, officer.Id.ToString(),
            officer.FullName, UserRole.Officer);
        return new LoginResponse(token, expires, officer.FullName);
    }

    [HttpGet("me/dashboard"), Authorize(Roles = "Officer")]
    public async Task<IActionResult> Dashboard([FromServices] IReportService reports) =>
        Ok(await reports.GetDashboardAsync(int.Parse(User.FindFirst("sub")!.Value)));
}
