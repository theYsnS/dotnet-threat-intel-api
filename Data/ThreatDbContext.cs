using Microsoft.EntityFrameworkCore;
using ThreatIntel.Models;

public class ThreatDbContext : DbContext
{
    public ThreatDbContext(DbContextOptions<ThreatDbContext> options) : base(options) { }
    public DbSet<Indicator> Indicators => Set<Indicator>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Indicator>().HasIndex(i => i.Value);
        modelBuilder.Entity<Indicator>().HasIndex(i => i.Type);
        modelBuilder.Entity<Indicator>()
            .Property(i => i.Tags)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList()
            );
    }
}
