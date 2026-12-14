using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;
using AgriConnect.Shared.Contracts;

namespace OfficerService.Services;

public record DashboardDto(int Pending, int Approved, int Rejected, int FailedChecks);
public record RuleCount(string Rule, int Count);
public record ApprovalRate(string Name, double Rate);
public record ComplianceReport(List<RuleCount> FailedByRule, List<ApprovalRate> ByRegion, List<ApprovalRate> ByOfficer);

public interface IReportService
{
    Task<DashboardDto> GetDashboardAsync(int officerId);
    Task<ComplianceReport> GetComplianceAsync();
    Task<List<Recommendation>> GetRecommendationsAsync();
    Task<Recommendation> AddRecommendationAsync(Recommendation recommendation);
}

public class ReportService : IReportService
{
    private readonly OfficerDbContext _db;
    private readonly ICaseService _cases;

    public ReportService(OfficerDbContext db, ICaseService cases)
    {
        _db = db;
        _cases = cases;
    }

    public async Task<DashboardDto> GetDashboardAsync(int officerId)
    {
        var open = await _cases.GetPendingAsync(officerId);
        var done = await _cases.GetDecidedAsync(officerId);
        return new DashboardDto(
            open.Count,
            done.Count(c => c.Status == RequestStatus.Approved),
            done.Count(c => c.Status == RequestStatus.Rejected),
            open.Sum(c => c.Checks.Count(k => !k.Passed)));
    }

    public async Task<ComplianceReport> GetComplianceAsync()
    {
        var all = await _db.Cases.Include(c => c.Checks).ToListAsync();
        var officers = await _db.Officers.ToDictionaryAsync(o => o.Id, o => o.FullName);
        var done = all.Where(c => c.IsDecided).ToList();

        var failed = all.SelectMany(c => c.Checks).Where(k => !k.Passed)
            .GroupBy(k => k.Rule).Select(g => new RuleCount(g.Key, g.Count())).ToList();
        var byRegion = done.GroupBy(c => c.Region)
            .Select(g => new ApprovalRate(g.Key, Rate(g))).ToList();
        var byOfficer = done.GroupBy(c => c.AssignedOfficerId)
            .Select(g => new ApprovalRate(officers.GetValueOrDefault(g.Key, "Unknown"), Rate(g))).ToList();

        return new ComplianceReport(failed, byRegion, byOfficer);
    }

    private static double Rate(IEnumerable<VerificationCase> cases) =>
        Math.Round(100.0 * cases.Count(c => c.Status == RequestStatus.Approved) / cases.Count(), 1);

    public Task<List<Recommendation>> GetRecommendationsAsync() =>
        _db.Recommendations.OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<Recommendation> AddRecommendationAsync(Recommendation recommendation)
    {
        _db.Recommendations.Add(recommendation);
        await _db.SaveChangesAsync();
        return recommendation;
    }
}
