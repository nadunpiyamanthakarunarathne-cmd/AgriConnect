using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Shared.Contracts;

public sealed class LoginRequest
{
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, StringLength(100)] public string Password { get; set; } = "";
}

public sealed record LoginResponse(string Token, DateTime ExpiresAt, string FullName);

public sealed class UpdateStatusRequest
{
    [Required] public AccountStatus Status { get; set; }
    /// <summary>Mandatory when suspending an account.</summary>
    [StringLength(250)] public string? Reason { get; set; }
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);
}

public sealed record UserDto(
    int Id, string ExternalUserId, UserRole Role, string FullName, string Email,
    string? Region, AccountStatus Status, DateTime RegisteredAt,
    DateTime? StatusChangedAt, string? SuspensionReason);

public sealed record TransactionDto(
    int Id, string EventType, string SourceService, string? ActorUserId,
    string? EntityId, double? Amount, DateTime OccurredAt);

public sealed record AuditLogDto(
    int Id, int AdminUserId, string AdminUsername, string Action,
    string TargetType, string TargetId, string Details, DateTime Timestamp);

public sealed record DailyCountDto(string Date, int Count);

public sealed record AnalyticsSummaryDto(
    int TotalUsers,
    Dictionary<string, int> UsersByRole,
    int SuspendedUsers,
    int TotalRequests,
    int QuotationsCreated,
    int RequestsApproved,
    int RequestsRejected,
    double ApprovalRate,           // approved / (approved + rejected), 0..1
    int OrdersConfirmed,
    double TotalOrderValue,
    int CropListings,
    List<DailyCountDto> EventsPerDay,
    Dictionary<string, int> EventsByType,
    Dictionary<string, int> UsersByRegion,
    DateTime GeneratedAt);
