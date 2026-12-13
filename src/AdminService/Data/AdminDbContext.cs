using AgriConnect.AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Data;

public class AdminDbContext(DbContextOptions<AdminDbContext> options) : DbContext(options)
{
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<PlatformEvent> PlatformEvents => Set<PlatformEvent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AdminUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
        });

        b.Entity<UserAccount>(e =>
        {
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ExternalUserId).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.Role, x.ExternalUserId }).IsUnique();
        });

        b.Entity<PlatformEvent>(e =>
        {
            e.Property(x => x.EventType).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.OccurredAt);
            e.HasIndex(x => x.EventType);
        });

        b.Entity<AuditLog>(e => e.HasIndex(x => x.Timestamp));
    }
}
