using AgriConnect.AdminService.Security;
using AgriConnect.AdminService.Services;
using AgriConnect.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.AdminService.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class UsersController(IUserAccountService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> Search(
        [FromQuery] UserRole? role, [FromQuery] AccountStatus? status, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        await users.SearchAsync(role, status, search, page, pageSize);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> Get(int id)
    {
        var user = await users.GetAsync(id);
        return user is null ? NotFound() : user;
    }

    /// <summary>Suspend or re-activate an account (suspension requires a reason).</summary>
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<UserDto>> ChangeStatus(int id, UpdateStatusRequest request)
    {
        try
        {
            return await users.ChangeStatusAsync(id, request.Status, request.Reason,
                User.GetAdminId(), User.GetAdminName());
        }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }
}
