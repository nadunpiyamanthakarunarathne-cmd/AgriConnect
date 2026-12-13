namespace AgriConnect.Shared.Contracts.Internal;

// ---------------------------------------------------------------------------
// Service-to-service messages (sent with header X-Service-Key, NOT via the gateway).
//   Farmer   -> Supplier : POST {Supplier}/internal/requests
//   Supplier -> Officer  : POST {Officer}/internal/quotations
//   Officer  -> Farmer   : POST {Farmer}/internal/requests/{requestId}/decision
//   Farmer   -> Supplier : POST {Supplier}/internal/orders
//   Supplier -> Farmer   : POST {Farmer}/internal/orders/{orderId}/delivery
// ---------------------------------------------------------------------------

public enum DeliveryStatus { Pending, Dispatched, InTransit, Delivered }

/// <summary>Farmer -> Supplier: a new supply request is open for quotation.</summary>
public sealed record SupplyRequestMessage(
    string RequestId, string FarmerId, string FarmerName, string ItemName, int Quantity,
    string DeliveryLocation, string? Region, DateTime PreferredDate);

/// <summary>Supplier -> Officer: a quotation (with request context) to verify.</summary>
public sealed record QuotationMessage(
    string QuotationId, string RequestId, string SupplierId, string SupplierName,
    double UnitPrice, double TotalPrice, int StockQuantity, int DeliveryEstimateDays,
    string ItemName, int RequestedQuantity, string FarmerId, string? Region);

public sealed record QuotationSummary(
    string QuotationId, string SupplierId, string SupplierName,
    double TotalPrice, int StockQuantity, int DeliveryEstimateDays);

/// <summary>Officer -> Farmer: decision on a request. Decision must be Approved or Rejected.
/// When Approved, Quotations lists the quotations the farmer may choose from.</summary>
public sealed record RequestDecisionMessage(
    string RequestId, RequestStatus Decision, string OfficerId, string OfficerName,
    string? Comment, IReadOnlyList<QuotationSummary> Quotations);

/// <summary>Farmer -> Supplier: the farmer confirmed an order with this supplier.</summary>
public sealed record OrderMessage(
    string OrderId, string RequestId, string QuotationId, string FarmerId, string FarmerName,
    string ItemName, int Quantity, string DeliveryLocation, double TotalPrice);

/// <summary>Supplier -> Farmer: delivery progress of an order.</summary>
public sealed record DeliveryStatusMessage(string OrderId, DeliveryStatus Status, string? Note);
