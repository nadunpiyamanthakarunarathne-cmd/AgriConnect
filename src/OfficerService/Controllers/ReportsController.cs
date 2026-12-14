using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.Models;
using OfficerService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;

namespace OfficerService.Controllers;

public record RecommendationBody(string? FarmerId, string Title, string Advice);

[ApiController, Authorize(Roles = "Officer")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;
    public ReportsController(IReportService reports) => _reports = reports;

    [HttpGet("api/compliance/report")]
    public async Task<IActionResult> Compliance() => Ok(await _reports.GetComplianceAsync());

    [HttpGet("api/recommendations")]
    public async Task<IActionResult> List() => Ok(await _reports.GetRecommendationsAsync());

    [HttpPost("api/recommendations")]
    public async Task<IActionResult> Add(RecommendationBody body, [FromServices] IAdminEventPublisher admin)
    {
        var officerId = int.Parse(User.FindFirst("sub")!.Value);
        if (!await admin.IsAccountActiveAsync(UserRole.Officer, officerId.ToString())) return Forbid();

        var saved = await _reports.AddRecommendationAsync(new Recommendation
        {
            OfficerId = officerId, FarmerId = body.FarmerId, Title = body.Title, Advice = body.Advice
        });
        return Ok(saved);
    }
}
