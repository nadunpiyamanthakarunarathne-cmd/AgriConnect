using System.Text.Json;
using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Models;
using AgriConnect.AdminService.Services;
using AgriConnect.Shared.Contracts;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AgriConnect.AdminService.Tests;

public class AdminServiceTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly AdminDbContext _db;
    private readonly AuditService _audit;
    private readonly UserAccountService _users;
    private readonly EventIngestionService _ingestion;

    public AdminServiceTests()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        _db = new AdminDbContext(new DbContextOptionsBuilder<AdminDbContext>().UseSqlite(_conn).Options);
        _db.Database.EnsureCreated();
        _audit = new AuditService(_db);
        _users = new UserAccountService(_db, _audit);
        _ingestion = new EventIngestionService(_db, _users);
    }

    private static string RegistrationPayload(UserRole role = UserRole.Farmer) =>
        JsonSerializer.Serialize(new { role = role.ToString(), fullName = "Test Farmer", email = "t@agri.lk", region = "Jaffna" });

    private async Task<int> RegisterFarmerAsync()
    {
        await _ingestion.IngestAsync(new PlatformEventDto(EventTypes.UserRegistered, "FarmerService",
            "F-1", null, null, RegistrationPayload(), null));
        return (await _db.UserAccounts.SingleAsync()).Id;
    }

    [Fact]
    public async Task UserRegisteredEvent_CreatesActiveAccount()
    {
        await RegisterFarmerAsync();
        var acc = await _db.UserAccounts.SingleAsync();
        Assert.Equal("F-1", acc.ExternalUserId);
        Assert.Equal(AccountStatus.Active, acc.Status);
        Assert.Equal(1, await _db.PlatformEvents.CountAsync());
    }

    [Fact]
    public async Task UnknownEventType_IsRejected()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _ingestion.IngestAsync(
            new PlatformEventDto("Nonsense", "FarmerService", null, null, null, null, null)));
    }

    [Fact]
    public async Task Suspend_RequiresReason()
    {
        var id = await RegisterFarmerAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _users.ChangeStatusAsync(id, AccountStatus.Suspended, "  ", 1, "admin"));
    }

    [Fact]
    public async Task Suspend_UpdatesStatus_WritesAuditLog_AndStatusCheckReflectsIt()
    {
        var id = await RegisterFarmerAsync();

        var dto = await _users.ChangeStatusAsync(id, AccountStatus.Suspended, "Fraud", 1, "admin");

        Assert.Equal(AccountStatus.Suspended, dto.Status);
        var log = await _db.AuditLogs.SingleAsync();
        Assert.Equal("SuspendUser", log.Action);
        var check = await _users.CheckStatusAsync(UserRole.Farmer, "F-1");
        Assert.True(check.Exists);
        Assert.Equal(AccountStatus.Suspended, check.Status);
    }

    [Fact]
    public async Task Analytics_ComputesApprovalRateAndOrderValue()
    {
        void Ev(string type, double? amount = null) =>
            _db.PlatformEvents.Add(new PlatformEvent { EventType = type, SourceService = "X", Amount = amount, OccurredAt = DateTime.UtcNow });
        Ev(EventTypes.RequestSubmitted); Ev(EventTypes.RequestSubmitted);
        Ev(EventTypes.RequestApproved); Ev(EventTypes.RequestApproved); Ev(EventTypes.RequestApproved);
        Ev(EventTypes.RequestRejected);
        Ev(EventTypes.OrderConfirmed, 1000); Ev(EventTypes.OrderConfirmed, 500);
        await _db.SaveChangesAsync();

        var s = await new AnalyticsService(_db).GetSummaryAsync();

        Assert.Equal(2, s.TotalRequests);
        Assert.Equal(0.75, s.ApprovalRate, 3);
        Assert.Equal(1500, s.TotalOrderValue);
        Assert.Equal(7, s.EventsPerDay.Count);
    }

    public void Dispose() { _db.Dispose(); _conn.Dispose(); }
}
