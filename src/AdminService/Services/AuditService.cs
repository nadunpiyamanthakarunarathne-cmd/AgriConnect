using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Models;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Services;

public interface IAuditService
{
    /// <summary>Adds an audit entry to the current unit of work (caller calls SaveChanges).</summary>
    void Record(int adminId, string adminName, string action, string targetType, string targetId, string details);
    Task<PagedResult<AuditLogDto>> GetAsync(string? action, int page, int pageSize);
}

public class AuditService(AdminDbContext db) : IAuditService
{
    public void Record(int adminId, string adminName, string action, string targetType, string targetId, string details) =>
        db.AuditLogs.Add(new AuditLog
        {
            AdminUserId = adminId, AdminUsername = adminName, Action = action,
            TargetType = targetType, TargetId = targetId, Details = details, Timestamp = DateTime.UtcNow
        });

    public async Task<PagedResult<AuditLogDto>> GetAsync(string? action, int page, int pageSize)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var q = db.AuditLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(action)) q = q.Where(a => a.Action == action);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new AuditLogDto(a.Id, a.AdminUserId, a.AdminUsername, a.Action,
                a.TargetType, a.TargetId, a.Details, a.Timestamp))
            .ToListAsync();
        return new PagedResult<AuditLogDto>(items, total, page, pageSize);
    }
}

public static class Paging
{
    public static (int Page, int PageSize) Normalize(int page, int pageSize) =>
        (Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));
}
