using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;
using OfficerService.Services;
using AgriConnect.Shared.Contracts.Internal;
using Xunit;

namespace OfficerService.Tests;

// stands in for the real Farmer and Admin services during tests
public class FakeNotifier : IDecisionNotifier
{
    public Task NotifyAsync(VerificationCase c, Officer officer) => Task.CompletedTask;
}

public class CaseTests
{
    private static ComplianceService Rules() => new(new ComplianceOptions
    {
        RestrictedItems = new() { "DDT" },
        ReferencePrices = new() { ["Urea"] = 250 }
    });

    // builds an in-memory database with one officer and one case
    private static async Task<(CaseService service, int officerId)> SetUpAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var db = new OfficerDbContext(new DbContextOptionsBuilder<OfficerDbContext>()
            .UseSqlite(connection).Options);
        db.Database.EnsureCreated();

        var officer = new Officer { Email = "test@agri.lk", Region = "North" };
        db.Officers.Add(officer);
        await db.SaveChangesAsync();

        var service = new CaseService(db, Rules(), new FakeNotifier());
        var message = JsonSerializer.Deserialize<QuotationMessage>("""
            { "quotationId": "1", "requestId": "101", "supplierId": "1", "supplierName": "Test",
              "unitPrice": 260, "totalPrice": 26000, "stockQuantity": 500, "deliveryEstimateDays": 3,
              "itemName": "Urea", "requestedQuantity": 100, "farmerId": "1", "region": "North" }
            """, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        await service.AddQuotationAsync(message);
        return (service, officer.Id);
    }

    [Fact]
    public async Task Second_decision_is_refused()
    {
        var (service, officerId) = await SetUpAsync();

        Assert.Equal(DecisionResult.Ok, await service.DecideAsync("101", officerId, true, null));
        Assert.Equal(DecisionResult.AlreadyDecided, await service.DecideAsync("101", officerId, false, "No"));
    }

    [Fact]
    public async Task Reject_needs_a_comment()
    {
        var (service, officerId) = await SetUpAsync();

        Assert.Equal(DecisionResult.CommentRequired, await service.DecideAsync("101", officerId, false, " "));
    }

    [Fact]
    public void Restricted_item_fails_the_check()
    {
        var checks = Rules().Evaluate(new VerificationCase { ItemName = "DDT", Quantity = 10 });

        Assert.False(checks.Single(k => k.Rule == "Restricted item").Passed);
    }

    [Fact]
    public void Quantity_over_the_cap_fails_the_check()
    {
        var checks = Rules().Evaluate(new VerificationCase { ItemName = "Urea", Quantity = 9999 });

        Assert.False(checks.Single(k => k.Rule == "Quantity cap").Passed);
    }
}
