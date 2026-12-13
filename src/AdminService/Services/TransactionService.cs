using AgriConnect.AdminService.Data;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Services;

public interface ITransactionService
{
    Task<PagedResult<TransactionDto>> SearchAsync(
        string? eventType, string? source, DateTime? from, DateTime? to, int page, int pageSize);
}

public class TransactionService(AdminDbContext db) : ITransactionService
{
    public async Task<PagedResult<TransactionDto>> SearchAsync(
        string? eventType, string? source, DateTime? from, DateTime? to, int page, int pageSize)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var q = db.PlatformEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(eventType)) q = q.Where(e => e.EventType == eventType);
        if (!string.IsNullOrWhiteSpace(source)) q = q.Where(e => e.SourceService == source);
        if (from.HasValue) { var f = from.Value.ToUniversalTime(); q = q.Where(e => e.OccurredAt >= f); }
        if (to.HasValue) { var t = to.Value.ToUniversalTime(); q = q.Where(e => e.OccurredAt <= t); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(e => e.OccurredAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new TransactionDto(e.Id, e.EventType, e.SourceService, e.ActorUserId,
                e.EntityId, e.Amount, e.OccurredAt))
            .ToListAsync();
        return new PagedResult<TransactionDto>(items, total, page, pageSize);
    }
}
