using AgriConnect.Shared.Contracts.Security;
using AgriConnect.AdminService.Services;
using AgriConnect.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.AdminService.Controllers;

/// <summary>Service-to-service endpoints. NOT exposed through the API Gateway.</summary>
[ApiController]
[Route("api")]
[ServiceKeyAuthorize]
public class InternalController(IEventIngestionService ingestion, IUserAccountService users) : ControllerBase
{
    /// <summary>Other services report platform events here.</summary>
    [HttpPost("events")]
    public async Task<IActionResult> Ingest(PlatformEventDto dto)
    {
        try
        {
            await ingestion.IngestAsync(dto);
            return Accepted();
        }
        catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>Lets other services check whether an account has been suspended.</summary>
    [HttpGet("users/status-check")]
    public async Task<ActionResult<StatusCheckResponse>> StatusCheck(
        [FromQuery] UserRole role, [FromQuery] string externalId) =>
        await users.CheckStatusAsync(role, externalId);
}
