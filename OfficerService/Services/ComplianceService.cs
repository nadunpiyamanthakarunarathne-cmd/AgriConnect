using OfficerService.Models;

namespace OfficerService.Services;

// values come from appsettings.json, so rules change without changing code
public class ComplianceOptions
{
    public int DefaultCap { get; set; } = 500;
    public Dictionary<string, int> RegionalCaps { get; set; } = new();
    public List<string> RestrictedItems { get; set; } = new();
    public Dictionary<string, decimal> ReferencePrices { get; set; } = new();
}

public interface IComplianceService
{
    List<ComplianceCheck> Evaluate(VerificationCase c);
}

public class ComplianceService : IComplianceService
{
    private readonly ComplianceOptions _options;
    public ComplianceService(ComplianceOptions options) => _options = options;

    public List<ComplianceCheck> Evaluate(VerificationCase c)
    {
        var cap = _options.RegionalCaps.GetValueOrDefault(c.Region, _options.DefaultCap);
        var restricted = _options.RestrictedItems.Contains(c.ItemName, StringComparer.OrdinalIgnoreCase);
        var hasPrice = _options.ReferencePrices.TryGetValue(c.ItemName, out var reference);
        var priceOk = hasPrice && c.Quotations.All(q =>
            q.UnitPrice >= reference * 0.7m && q.UnitPrice <= reference * 1.3m);
        var stockOk = c.Quotations.All(q => q.StockQuantity >= c.Quantity);

        return new List<ComplianceCheck>
        {
            Check("Quantity cap", c.Quantity <= cap, $"Requested {c.Quantity}, limit {cap}"),
            Check("Restricted item", !restricted, restricted ? "Item is restricted" : "Item is allowed"),
            Check("Price within 30%", priceOk, hasPrice ? $"Reference price Rs {reference}" : "No reference price"),
            Check("Supplier stock", stockOk, $"Needs {c.Quantity}")
        };
    }

    private static ComplianceCheck Check(string rule, bool passed, string notes) =>
        new() { Rule = rule, Passed = passed, Notes = notes };
}
