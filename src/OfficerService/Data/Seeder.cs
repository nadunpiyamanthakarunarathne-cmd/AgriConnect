using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OfficerService.Models;
using OfficerService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;

namespace OfficerService.Data;

public static class Seeder
{
    public static async Task SeedAsync(OfficerDbContext db, IComplianceService rules, IAdminEventPublisher admin)
    {
        db.Database.EnsureCreated();
        if (!db.Officers.Any()) await AddDemoDataAsync(db, rules);

        // tell the Admin service about each officer on every start-up (safe to repeat)
        foreach (var o in await db.Officers.ToListAsync())
        {
            var payload = JsonSerializer.Serialize(
                new UserRegisteredPayload(UserRole.Officer, o.FullName, o.Email, o.Region));
            await admin.PublishAsync(new PlatformEventDto(EventTypes.UserRegistered, "OfficerService",
                o.Id.ToString(), o.Id.ToString(), null, payload, DateTime.UtcNow));
        }
    }

    private static async Task AddDemoDataAsync(OfficerDbContext db, IComplianceService rules)
    {
        var north = NewOfficer("Kasun Fernando", "kasun@agri.lk", "Anuradhapura", "Crop Production");
        var south = NewOfficer("Zahra Nazeer", "zahra@agri.lk", "Kandy", "Farm Inputs");
        db.Officers.AddRange(north, south);
        await db.SaveChangesAsync();

        // demo cases, so the screens are not empty
        db.Cases.AddRange(
            DemoCase(rules, 9001, "Urea", 100, north, 260, RequestStatus.Quoted),
            DemoCase(rules, 9002, "Paraquat", 50, north, 920, RequestStatus.Quoted),
            DemoCase(rules, 9003, "Paddy Seed", 200, north, 185, RequestStatus.Approved),
            DemoCase(rules, 9004, "Compost", 900, south, 95, RequestStatus.Rejected));

        db.Recommendations.Add(new Recommendation
        {
            OfficerId = north.Id,
            Title = "Test soil before adding fertiliser",
            Advice = "A soil test shows what your field needs and avoids wasting money."
        });
        await db.SaveChangesAsync();
    }

    private static Officer NewOfficer(string name, string email, string region, string department) => new()
    {
        FullName = name,
        Email = email,
        Region = region,
        Department = department,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Officer@123")
    };

    private static VerificationCase DemoCase(IComplianceService rules, int requestId, string item,
        int quantity, Officer officer, double price, RequestStatus status)
    {
        var c = new VerificationCase
        {
            RequestId = requestId.ToString(),
            FarmerId = "1",
            ItemName = item,
            Quantity = quantity,
            Region = officer.Region,
            AssignedOfficerId = officer.Id,
            Status = status
        };
        c.Quotations.Add(new CaseQuotation
        {
            QuotationId = requestId.ToString(),
            SupplierId = "1",
            SupplierName = "Green Agro Supplies",
            UnitPrice = price,
            TotalPrice = price * quantity,
            StockQuantity = 1000,
            DeliveryEstimateDays = 3
        });
        c.Checks = rules.Evaluate(c);
        if (c.IsDecided)
        {
            c.DecidedAt = DateTime.UtcNow;
            c.Comment = status == RequestStatus.Approved ? "All checks passed" : "Quantity and price too high";
        }
        return c;
    }
}