using AgriConnect.AdminService.Services;
using AgriConnect.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.AdminService.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class MonitoringController(
    ITransactionService transactions, IAuditService audit, IAnalyticsService analytics) : ControllerBase
{
    [HttpGet("transactions")]
    public async Task<ActionResult<PagedResult<TransactionDto>>> Transactions(
        [FromQuery] string? eventType, [FromQuery] string? source,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        await transactions.SearchAsync(eventType, source, from, to, page, pageSize);

    [HttpGet("audit-logs")]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> AuditLogs(
        [FromQuery(Name = "action")] string? actionName, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        await audit.GetAsync(actionName, page, pageSize);

    [HttpGet("analytics/summary")]
    public async Task<ActionResult<AnalyticsSummaryDto>> Summary() => await analytics.GetSummaryAsync();
}
