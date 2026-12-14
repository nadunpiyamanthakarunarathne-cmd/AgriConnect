using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Internal;

namespace OfficerService.Services;

public enum DecisionResult { Ok, NotFound, WrongRegion, AlreadyDecided, NoQuotation, CommentRequired }

public interface ICaseService
{
    Task AddQuotationAsync(QuotationMessage message);
    Task<List<VerificationCase>> GetPendingAsync(int officerId);
    Task<List<VerificationCase>> GetDecidedAsync(int officerId);
    Task<VerificationCase?> OpenAsync(string requestId);
    Task<DecisionResult> DecideAsync(string requestId, int officerId, bool approve, string? comment);
}

public class CaseService : ICaseService
{
    private readonly OfficerDbContext _db;
    private readonly IComplianceService _rules;
    private readonly IDecisionNotifier _notifier;

    public CaseService(OfficerDbContext db, IComplianceService rules, IDecisionNotifier notifier)
    {
        _db = db;
        _rules = rules;
        _notifier = notifier;
    }

    private IQueryable<VerificationCase> Cases => _db.Cases.Include(c => c.Quotations).Include(c => c.Checks);

    private Task<VerificationCase?> FindAsync(string requestId) =>
        Cases.FirstOrDefaultAsync(c => c.RequestId == requestId);

    public async Task AddQuotationAsync(QuotationMessage m)
    {
        var c = await FindAsync(m.RequestId);
        if (c == null)
        {
            // first quotation creates the case: officer of same region, else any officer
            var officer = await _db.Officers.FirstOrDefaultAsync(o => o.Region == m.Region)
                          ?? await _db.Officers.FirstAsync();
            c = new VerificationCase
            {
                RequestId = m.RequestId, FarmerId = m.FarmerId, ItemName = m.ItemName,
                Quantity = m.RequestedQuantity, Region = m.Region ?? "", AssignedOfficerId = officer.Id
            };
            _db.Cases.Add(c);
        }

        if (c.IsDecided || c.Quotations.Any(q => q.QuotationId == m.QuotationId)) return;

        c.Quotations.Add(new CaseQuotation
        {
            QuotationId = m.QuotationId, SupplierId = m.SupplierId, SupplierName = m.SupplierName,
            UnitPrice = m.UnitPrice, TotalPrice = m.TotalPrice, StockQuantity = m.StockQuantity,
            DeliveryEstimateDays = m.DeliveryEstimateDays
        });
        _db.RemoveRange(c.Checks);      // run the checks again with the new quotation
        c.Checks = _rules.Evaluate(c);
        await _db.SaveChangesAsync();
    }

    public async Task<List<VerificationCase>> GetPendingAsync(int officerId) =>
        (await ForOfficerAsync(officerId)).Where(c => !c.IsDecided).ToList();

    public async Task<List<VerificationCase>> GetDecidedAsync(int officerId) =>
        (await ForOfficerAsync(officerId)).Where(c => c.IsDecided).ToList();

    private async Task<List<VerificationCase>> ForOfficerAsync(int officerId)
    {
        var officer = await _db.Officers.FindAsync(officerId);
        if (officer == null) return new List<VerificationCase>();
        return await Cases.Where(c => c.Region == officer.Region || c.AssignedOfficerId == officer.Id)
            .OrderBy(c => c.CreatedAt).ToListAsync();
    }

    public async Task<VerificationCase?> OpenAsync(string requestId)
    {
        var c = await FindAsync(requestId);
        if (c != null && c.Status == RequestStatus.Quoted)
        {
            c.Status = RequestStatus.UnderReview;
            await _db.SaveChangesAsync();
        }
        return c;
    }

    public async Task<DecisionResult> DecideAsync(string requestId, int officerId, bool approve, string? comment)
    {
        var c = await FindAsync(requestId);
        var officer = await _db.Officers.FindAsync(officerId);

        if (c == null || officer == null) return DecisionResult.NotFound;
        if (c.Region != officer.Region && c.AssignedOfficerId != officer.Id) return DecisionResult.WrongRegion;
        if (c.IsDecided) return DecisionResult.AlreadyDecided;
        if (approve && c.Quotations.Count == 0) return DecisionResult.NoQuotation;
        if (!approve && string.IsNullOrWhiteSpace(comment)) return DecisionResult.CommentRequired;

        c.Status = approve ? RequestStatus.Approved : RequestStatus.Rejected;
        c.Comment = comment;
        c.DecidedAt = DateTime.UtcNow;
        c.AssignedOfficerId = officer.Id;

        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return DecisionResult.AlreadyDecided; }

        await _notifier.NotifyAsync(c, officer);
        return DecisionResult.Ok;
    }
}
