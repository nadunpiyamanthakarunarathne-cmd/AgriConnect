using AgriConnect.Shared.Contracts;

namespace AgriConnect.AdminService.Models;

public class AdminUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Registry entry for a Farmer / Supplier / Officer account owned by another service.</summary>
public class UserAccount
{
    public int Id { get; set; }
    public string ExternalUserId { get; set; } = "";
    public UserRole Role { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Region { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? StatusChangedAt { get; set; }
    public string? SuspensionReason { get; set; }
}

/// <summary>One platform event / transaction reported by another service.</summary>
public class PlatformEvent
{
    public int Id { get; set; }
    public string EventType { get; set; } = "";
    public string SourceService { get; set; } = "";
    public string? ActorUserId { get; set; }
    public string? EntityId { get; set; }
    public double? Amount { get; set; }
    public string? PayloadJson { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Immutable record of an action performed by an administrator.</summary>
public class AuditLog
{
    public int Id { get; set; }
    public int AdminUserId { get; set; }
    public string AdminUsername { get; set; } = "";
    public string Action { get; set; } = "";
    public string TargetType { get; set; } = "";
    public string TargetId { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
