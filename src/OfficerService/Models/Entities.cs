using AgriConnect.Shared.Contracts;

namespace OfficerService.Models;

public class Officer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Region { get; set; } = "";
    public string Department { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class VerificationCase
{
    public int Id { get; set; }
    public string RequestId { get; set; } = "";
    public string FarmerId { get; set; } = "";
    public string ItemName { get; set; } = "";
    public int Quantity { get; set; }
    public string Region { get; set; } = "";
    public RequestStatus Status { get; set; } = RequestStatus.Quoted;   // waiting for the officer
    public int AssignedOfficerId { get; set; }
    public string? Comment { get; set; }
    public DateTime? DecidedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<CaseQuotation> Quotations { get; set; } = new();
    public List<ComplianceCheck> Checks { get; set; } = new();

    public bool IsDecided => Status is RequestStatus.Approved or RequestStatus.Rejected;
}

public class CaseQuotation
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public string QuotationId { get; set; } = "";
    public string SupplierId { get; set; } = "";
    public string SupplierName { get; set; } = "";
    public double UnitPrice { get; set; }
    public double TotalPrice { get; set; }
    public int StockQuantity { get; set; }
    public int DeliveryEstimateDays { get; set; }
}

public class ComplianceCheck
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public string Rule { get; set; } = "";
    public bool Passed { get; set; }
    public string Notes { get; set; } = "";
}

public class Recommendation
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public string? FarmerId { get; set; }
    public string Title { get; set; } = "";
    public string Advice { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
