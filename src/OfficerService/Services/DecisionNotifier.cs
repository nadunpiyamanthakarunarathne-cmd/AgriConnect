using System.Net.Http.Json;
using OfficerService.Models;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;
using AgriConnect.Shared.Contracts.Internal;

namespace OfficerService.Services;

public interface IDecisionNotifier
{
    Task NotifyAsync(VerificationCase c, Officer officer);
}

public class DecisionNotifier : IDecisionNotifier
{
    private readonly IHttpClientFactory _factory;
    private readonly IAdminEventPublisher _admin;
    private readonly ILogger<DecisionNotifier> _log;

    public DecisionNotifier(IHttpClientFactory factory, IAdminEventPublisher admin, ILogger<DecisionNotifier> log)
    {
        _factory = factory;
        _admin = admin;
        _log = log;
    }

    public async Task NotifyAsync(VerificationCase c, Officer officer)
    {
        // 1. tell the Farmer service
        try
        {
            var quotations = c.Quotations.Select(q => new QuotationSummary(q.QuotationId, q.SupplierId,
                q.SupplierName, q.TotalPrice, q.StockQuantity, q.DeliveryEstimateDays)).ToList();
            var client = _factory.CreateClient("FarmerService");
            var response = await client.PostAsJsonAsync($"internal/requests/{Uri.EscapeDataString(c.RequestId)}/decision",
                new RequestDecisionMessage(c.RequestId, c.Status, officer.Id.ToString(), officer.FullName,
                    c.Comment, quotations));
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Farmer service could not be reached");
        }

        // 2. tell the Admin service
        var type = c.Status == RequestStatus.Approved ? EventTypes.RequestApproved : EventTypes.RequestRejected;
        await _admin.PublishAsync(new PlatformEventDto(type, "OfficerService",
            officer.Id.ToString(), c.RequestId, null, null, DateTime.UtcNow));
    }
}
