using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;

namespace OfficerService.Controllers;

public record DecisionBody(string? Comment);

[ApiController, Route("api/verifications"), Authorize(Roles = "Officer")]
public class VerificationsController : ControllerBase
{
    private readonly ICaseService _cases;
    private readonly IAdminEventPublisher _admin;

    public VerificationsController(ICaseService cases, IAdminEventPublisher admin)
    {
        _cases = cases;
        _admin = admin;
    }

    private int OfficerId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet("pending")]
    public async Task<IActionResult> Pending() => Ok(await _cases.GetPendingAsync(OfficerId));

    [HttpGet("decided")]
    public async Task<IActionResult> Decided() => Ok(await _cases.GetDecidedAsync(OfficerId));

    [HttpGet("{requestId}")]
    public async Task<IActionResult> Details(string requestId)
    {
        var c = await _cases.OpenAsync(requestId);
        return c == null ? NotFound() : Ok(c);
    }

    [HttpPost("{requestId}/approve")]
    public Task<IActionResult> Approve(string requestId, DecisionBody body) => Decide(requestId, true, body.Comment);

    [HttpPost("{requestId}/reject")]
    public Task<IActionResult> Reject(string requestId, DecisionBody body) => Decide(requestId, false, body.Comment);

    private async Task<IActionResult> Decide(string requestId, bool approve, string? comment)
    {
        if (!await _admin.IsAccountActiveAsync(UserRole.Officer, OfficerId.ToString())) return Forbid();

        var result = await _cases.DecideAsync(requestId, OfficerId, approve, comment);
        return result switch
        {
            DecisionResult.Ok => Ok(),
            DecisionResult.NotFound => NotFound(),
            DecisionResult.WrongRegion => Forbid(),
            DecisionResult.AlreadyDecided => Conflict("This case is already decided"),
            DecisionResult.NoQuotation => BadRequest("No quotation yet"),
            _ => BadRequest("A comment is required to reject")
        };
    }
}
