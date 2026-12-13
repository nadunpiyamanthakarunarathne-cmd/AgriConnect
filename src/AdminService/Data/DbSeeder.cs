using AgriConnect.AdminService.Models;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Data;

/// <summary>Creates the default administrator and (optionally) realistic demo data.</summary>
public static class DbSeeder
{
    public const string DefaultUsername = "admin";
    public const string DefaultPassword = "Admin@123";   // change before any real deployment

    public static void Seed(AdminDbContext db, bool demoData)
    {
        if (!db.AdminUsers.Any())
        {
            db.AdminUsers.Add(new AdminUser
            {
                Username = DefaultUsername,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword),
                FullName = "System Administrator"
            });
            db.SaveChanges();
        }

        if (demoData && !db.UserAccounts.Any()) SeedDemo(db);
    }

    private static void SeedDemo(AdminDbContext db)
    {
        var rnd = new Random(2026);          // fixed seed => same demo data every time
        var now = DateTime.UtcNow;

        (string id, UserRole role, string name, string email, string region)[] people =
        {
            ("F-001", UserRole.Farmer,   "Kumar Selvam",     "kumar@agri.lk",     "Mullaitivu"),
            ("F-002", UserRole.Farmer,   "Nimali Perera",    "nimali@agri.lk",    "Anuradhapura"),
            ("F-003", UserRole.Farmer,   "Rasiah Thevan",    "rasiah@agri.lk",    "Kilinochchi"),
            ("F-004", UserRole.Farmer,   "Sunil Bandara",    "sunil@agri.lk",     "Kandy"),
            ("F-005", UserRole.Farmer,   "Fathima Rizna",    "fathima@agri.lk",   "Ampara"),
            ("F-006", UserRole.Farmer,   "Dinesh Kumara",    "dinesh@agri.lk",    "Mullaitivu"),
            ("S-001", UserRole.Supplier, "GreenGrow Supplies","greengrow@agri.lk","Jaffna"),
            ("S-002", UserRole.Supplier, "Lanka Seeds & Fertilizer","lankaseeds@agri.lk","Anuradhapura"),
            ("S-003", UserRole.Supplier, "Northern Agro Mart","northagro@agri.lk","Vavuniya"),
            ("O-001", UserRole.Officer,  "Dr. Anura Silva",   "anura@agri.gov.lk","Anuradhapura"),
            ("O-002", UserRole.Officer,  "Ms. Priya Nadesan", "priya@agri.gov.lk","Mullaitivu"),
        };

        foreach (var p in people)
        {
            var registered = now.AddDays(-rnd.Next(8, 40));
            db.UserAccounts.Add(new UserAccount
            {
                ExternalUserId = p.id, Role = p.role, FullName = p.name, Email = p.email,
                Region = p.region, RegisteredAt = registered, Status = AccountStatus.Active
            });
            db.PlatformEvents.Add(new PlatformEvent
            {
                EventType = EventTypes.UserRegistered, ActorUserId = p.id, OccurredAt = registered,
                SourceService = p.role switch
                {
                    UserRole.Farmer => "FarmerService", UserRole.Supplier => "SupplierService", _ => "OfficerService"
                }
            });
        }

        // one suspended account so the demo can show both states
        var suspended = db.UserAccounts.Local.First(u => u.ExternalUserId == "F-005");
        suspended.Status = AccountStatus.Suspended;
        suspended.StatusChangedAt = now.AddDays(-2);
        suspended.SuspensionReason = "Repeated fake crop listings reported by buyers";

        string[] items = { "Urea Fertilizer 50kg", "Paddy Seeds BG-300", "Drip Irrigation Kit", "Pesticide (Organic)", "Tractor Spare Parts" };
        var farmers = people.Where(p => p.role == UserRole.Farmer && p.id != "F-005").Select(p => p.id).ToArray();

        for (int i = 1; i <= 24; i++)
        {
            var farmer = farmers[i % farmers.Length];
            var requestId = $"REQ-{1000 + i}";
            var t = now.AddDays(-rnd.Next(0, 7)).AddHours(-rnd.Next(0, 10));
            var price = Math.Round(rnd.Next(15, 120) * 1000.0, 2);

            void Add(string type, string source, string actor, DateTime at, double? amount = null) =>
                db.PlatformEvents.Add(new PlatformEvent
                {
                    EventType = type, SourceService = source, ActorUserId = actor, EntityId = requestId,
                    Amount = amount, OccurredAt = at, PayloadJson = $"{{\"item\":\"{items[i % items.Length]}\"}}"
                });

            Add(EventTypes.RequestSubmitted, "FarmerService", farmer, t);
            if (i % 6 == 0) continue;                                              // still waiting for quotes
            Add(EventTypes.QuotationCreated, "SupplierService", $"S-00{1 + i % 3}", t.AddHours(2), price);
            if (i % 5 == 0) continue;                                              // waiting for officer
            var rejected = i % 7 == 0;
            Add(rejected ? EventTypes.RequestRejected : EventTypes.RequestApproved,
                "OfficerService", $"O-00{1 + i % 2}", t.AddHours(5));
            if (!rejected && i % 2 == 0)
                Add(EventTypes.OrderConfirmed, "FarmerService", farmer, t.AddHours(9), price);
        }

        for (int i = 0; i < 8; i++)
            db.PlatformEvents.Add(new PlatformEvent
            {
                EventType = EventTypes.CropListed, SourceService = "FarmerService",
                ActorUserId = farmers[i % farmers.Length], EntityId = $"CROP-{200 + i}",
                Amount = rnd.Next(80, 400) * 100.0, OccurredAt = now.AddDays(-rnd.Next(0, 7))
            });

        db.AuditLogs.Add(new AuditLog
        {
            AdminUserId = 1, AdminUsername = DefaultUsername, Action = "SuspendUser",
            TargetType = "UserAccount", TargetId = "5",
            Details = "Farmer 'Fathima Rizna' Active -> Suspended. Reason: Repeated fake crop listings reported by buyers",
            Timestamp = now.AddDays(-2)
        });
        db.SaveChanges();
    }
}
