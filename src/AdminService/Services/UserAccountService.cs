using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Models;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Services;

public interface IUserAccountService
{
    Task<PagedResult<UserDto>> SearchAsync(UserRole? role, AccountStatus? status, string? search, int page, int pageSize);
    Task<UserDto?> GetAsync(int id);
    /// <exception cref="KeyNotFoundException">account does not exist</exception>
    /// <exception cref="InvalidOperationException">business rule violated (e.g. no reason given)</exception>
    Task<UserDto> ChangeStatusAsync(int id, AccountStatus status, string? reason, int adminId, string adminName);
    Task<StatusCheckResponse> CheckStatusAsync(UserRole role, string externalUserId);
    Task UpsertFromRegistrationAsync(string externalUserId, UserRegisteredPayload payload, DateTime occurredAt);
}

public class UserAccountService(AdminDbContext db, IAuditService audit) : IUserAccountService
{
    public async Task<PagedResult<UserDto>> SearchAsync(
        UserRole? role, AccountStatus? status, string? search, int page, int pageSize)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var q = db.UserAccounts.AsNoTracking().AsQueryable();
        if (role.HasValue) q = q.Where(u => u.Role == role.Value);
        if (status.HasValue) q = q.Where(u => u.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(u => u.FullName.ToLower().Contains(s) || u.Email.ToLower().Contains(s)
                          || (u.Region != null && u.Region.ToLower().Contains(s)));
        }

        var total = await q.CountAsync();
        var rows = await q.OrderBy(u => u.FullName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<UserDto>(rows.Select(ToDto).ToList(), total, page, pageSize);
    }

    public async Task<UserDto?> GetAsync(int id)
    {
        var u = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return u is null ? null : ToDto(u);
    }

    public async Task<UserDto> ChangeStatusAsync(int id, AccountStatus status, string? reason, int adminId, string adminName)
    {
        var user = await db.UserAccounts.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException($"User account {id} was not found.");

        if (status == AccountStatus.Suspended && string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("A reason is required to suspend an account.");

        if (user.Status == status) return ToDto(user);   // idempotent: nothing to change

        var previous = user.Status;
        user.Status = status;
        user.StatusChangedAt = DateTime.UtcNow;
        user.SuspensionReason = status == AccountStatus.Suspended ? reason!.Trim() : null;

        audit.Record(adminId, adminName,
            status == AccountStatus.Suspended ? "SuspendUser" : "ActivateUser",
            "UserAccount", user.Id.ToString(),
            $"{user.Role} '{user.FullName}' {previous} -> {status}" +
            (status == AccountStatus.Suspended ? $". Reason: {user.SuspensionReason}" : ""));

        await db.SaveChangesAsync();   // status change + audit entry saved atomically
        return ToDto(user);
    }

    public async Task<StatusCheckResponse> CheckStatusAsync(UserRole role, string externalUserId)
    {
        var u = await db.UserAccounts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Role == role && x.ExternalUserId == externalUserId);
        return u is null ? new StatusCheckResponse(false, AccountStatus.Active)
                         : new StatusCheckResponse(true, u.Status);
    }

    public async Task UpsertFromRegistrationAsync(string externalUserId, UserRegisteredPayload p, DateTime occurredAt)
    {
        var existing = await db.UserAccounts
            .FirstOrDefaultAsync(x => x.Role == p.Role && x.ExternalUserId == externalUserId);
        if (existing is null)
        {
            db.UserAccounts.Add(new UserAccount
            {
                ExternalUserId = externalUserId, Role = p.Role, FullName = p.FullName,
                Email = p.Email, Region = p.Region, RegisteredAt = occurredAt, Status = AccountStatus.Active
            });
        }
        else
        {
            existing.FullName = p.FullName; existing.Email = p.Email; existing.Region = p.Region;
        }
        // caller saves
    }

    private static UserDto ToDto(UserAccount u) => new(
        u.Id, u.ExternalUserId, u.Role, u.FullName, u.Email, u.Region,
        u.Status, u.RegisteredAt, u.StatusChangedAt, u.SuspensionReason);
}
