namespace AgriConnect.Shared.Contracts;

/// <summary>The four stakeholder roles of the AgriConnect platform.</summary>
public enum UserRole { Farmer, Supplier, Officer, Admin }

/// <summary>Account state controlled by the Administrator.</summary>
public enum AccountStatus { Active, Suspended }

/// <summary>
/// Life-cycle of a supply request. EVERY service must use these exact values.
/// Submitted -> Quoted -> UnderReview -> Approved | Rejected -> Confirmed
/// </summary>
public enum RequestStatus { Submitted, Quoted, UnderReview, Approved, Rejected, Confirmed }

/// <summary>Well-known event names sent to the AdminService (single source of truth).</summary>
public static class EventTypes
{
    public const string UserRegistered = "UserRegistered";
    public const string RequestSubmitted = "RequestSubmitted";
    public const string QuotationCreated = "QuotationCreated";
    public const string RequestApproved = "RequestApproved";
    public const string RequestRejected = "RequestRejected";
    public const string OrderConfirmed = "OrderConfirmed";
    public const string CropListed = "CropListed";
    public const string DeliveryStatusUpdated = "DeliveryStatusUpdated";

    public static readonly IReadOnlyList<string> All = new[]
    {
        UserRegistered, RequestSubmitted, QuotationCreated, RequestApproved,
        RequestRejected, OrderConfirmed, CropListed, DeliveryStatusUpdated
    };
}

public static class ServiceHeaders
{
    /// <summary>Header carrying the shared secret for service-to-service calls.</summary>
    public const string ServiceKey = "X-Service-Key";
}
