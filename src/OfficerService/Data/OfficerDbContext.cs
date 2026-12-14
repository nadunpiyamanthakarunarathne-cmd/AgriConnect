using Microsoft.EntityFrameworkCore;
using OfficerService.Models;

namespace OfficerService.Data;

public class OfficerDbContext : DbContext
{
    public OfficerDbContext(DbContextOptions<OfficerDbContext> options) : base(options) { }

    public DbSet<Officer> Officers => Set<Officer>();
    public DbSet<VerificationCase> Cases => Set<VerificationCase>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Officer>().HasIndex(o => o.Email).IsUnique();
        model.Entity<VerificationCase>().HasIndex(c => c.RequestId).IsUnique();
        // stops two officers deciding the same case at the same time
        model.Entity<VerificationCase>().Property(c => c.Status).IsConcurrencyToken();
        model.Entity<VerificationCase>().HasMany(c => c.Quotations).WithOne().HasForeignKey(q => q.CaseId);
        model.Entity<VerificationCase>().HasMany(c => c.Checks).WithOne().HasForeignKey(k => k.CaseId);
    }
}
