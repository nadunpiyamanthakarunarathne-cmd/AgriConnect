namespace AgriConnect.Shared.Contracts;

/// <summary>
/// Envelope every service POSTs to AdminService (POST /api/events) so the
/// administrator can monitor transactions and platform activity.
/// </summary>
public sealed record PlatformEventDto(
    string EventType,
    string SourceService,      // "FarmerService" | "SupplierService" | "OfficerService"
    string? ActorUserId,       // id of the user who triggered the event (in the source service)
    string? EntityId,          // id of the request / quotation / order / listing concerned
    double? Amount,            // money value, if any (quotation price, order total)
    string? PayloadJson,       // extra details (optional JSON text)
    DateTime? OccurredAt);     // UTC; defaults to "now" on the server

/// <summary>PayloadJson content for the UserRegistered event.</summary>
public sealed record UserRegisteredPayload(
    UserRole Role, string FullName, string Email, string? Region);

/// <summary>Answer to GET /api/users/status-check.</summary>
public sealed record StatusCheckResponse(bool Exists, AccountStatus Status);
