using AgriConnect.AdminService.Data;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Services;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetSummaryAsync();
}

public class AnalyticsService(AdminDbContext db) : IAnalyticsService
{
    public async Task<AnalyticsSummaryDto> GetSummaryAsync()
    {
        // ---- users ----
        var users = await db.UserAccounts.AsNoTracking()
            .Select(u => new { u.Role, u.Status, u.Region }).ToListAsync();

        var usersByRole = users.GroupBy(u => u.Role.ToString()).ToDictionary(g => g.Key, g => g.Count());
        var usersByRegion = users.Where(u => !string.IsNullOrWhiteSpace(u.Region))
            .GroupBy(u => u.Region!).OrderByDescending(g => g.Count()).Take(8)
            .ToDictionary(g => g.Key, g => g.Count());

        // ---- events ----
        var byType = await db.PlatformEvents.AsNoTracking()
            .GroupBy(e => e.EventType).Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count);

        int Count(string type) => byType.TryGetValue(type, out var c) ? c : 0;

        // SQLite cannot SUM decimals, so the amount is stored as double and summed here.
        var orderAmounts = await db.PlatformEvents.AsNoTracking()
            .Where(e => e.EventType == EventTypes.OrderConfirmed && e.Amount != null)
            .Select(e => e.Amount!.Value).ToListAsync();

        var approved = Count(EventTypes.RequestApproved);
        var rejected = Count(EventTypes.RequestRejected);

        // ---- last 7 days activity ----
        var since = DateTime.UtcNow.Date.AddDays(-6);
        var recent = await db.PlatformEvents.AsNoTracking()
            .Where(e => e.OccurredAt >= since).Select(e => e.OccurredAt).ToListAsync();
        var perDay = Enumerable.Range(0, 7).Select(i => since.AddDays(i))
            .Select(d => new DailyCountDto(d.ToString("MMM dd"), recent.Count(t => t.Date == d)))
            .ToList();

        return new AnalyticsSummaryDto(
            TotalUsers: users.Count,
            UsersByRole: usersByRole,
            SuspendedUsers: users.Count(u => u.Status == AccountStatus.Suspended),
            TotalRequests: Count(EventTypes.RequestSubmitted),
            QuotationsCreated: Count(EventTypes.QuotationCreated),
            RequestsApproved: approved,
            RequestsRejected: rejected,
            ApprovalRate: approved + rejected == 0 ? 0 : approved / (double)(approved + rejected),
            OrdersConfirmed: Count(EventTypes.OrderConfirmed),
            TotalOrderValue: orderAmounts.Sum(),
            CropListings: Count(EventTypes.CropListed),
            EventsPerDay: perDay,
            EventsByType: byType,
            UsersByRegion: usersByRegion,
            GeneratedAt: DateTime.UtcNow);
    }
}
