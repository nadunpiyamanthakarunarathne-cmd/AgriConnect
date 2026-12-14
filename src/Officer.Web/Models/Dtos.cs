namespace Officer.Web.Models;

// shapes of the JSON that the API sends back
public record LoginDto(string Token, string FullName);
public record Quote(string SupplierName, double UnitPrice, double TotalPrice, int StockQuantity, int DeliveryEstimateDays);
public record Check(string Rule, bool Passed, string Notes);
public record Case(string RequestId, string FarmerId, string ItemName, int Quantity, string Region, string Status,
    string? Comment, List<Quote> Quotations, List<Check> Checks);
public record Dashboard(int Pending, int Approved, int Rejected, int FailedChecks);
public record RecommendationItem(string? FarmerId, string Title, string Advice, DateTime CreatedAt);
public record RuleCount(string Rule, int Count);
public record ApprovalRate(string Name, double Rate);
public record Report(List<RuleCount> FailedByRule, List<ApprovalRate> ByRegion, List<ApprovalRate> ByOfficer);
