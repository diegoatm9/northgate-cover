using Microsoft.EntityFrameworkCore;
using NorthgateCover.Api.Domain;

namespace NorthgateCover.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<PolicyVersion> PolicyVersions => Set<PolicyVersion>();
    public DbSet<PremiumMovement> PremiumMovements => Set<PremiumMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quote>().HasIndex(x => x.QuoteNumber).IsUnique();
        modelBuilder.Entity<Policy>().HasIndex(x => x.PolicyNumber).IsUnique();
        modelBuilder.Entity<Policy>().HasIndex(x => x.QuoteId).IsUnique();
        modelBuilder.Entity<Policy>().HasMany(x => x.Versions).WithOne().HasForeignKey(x => x.PolicyId);
        modelBuilder.Entity<Policy>().HasMany(x => x.Movements).WithOne().HasForeignKey(x => x.PolicyId);
        modelBuilder.Entity<Quote>().Property(x => x.AnnualPremium).HasPrecision(18, 2);
        modelBuilder.Entity<Quote>().Property(x => x.InsuredValue).HasPrecision(18, 2);
        modelBuilder.Entity<Policy>().Property(x => x.AnnualPremium).HasPrecision(18, 2);
        modelBuilder.Entity<Policy>().Property(x => x.InsuredValue).HasPrecision(18, 2);
        modelBuilder.Entity<PolicyVersion>().Property(x => x.AnnualPremium).HasPrecision(18, 2);
        modelBuilder.Entity<PolicyVersion>().Property(x => x.InsuredValue).HasPrecision(18, 2);
        modelBuilder.Entity<PremiumMovement>().Property(x => x.Amount).HasPrecision(18, 2);
    }
}
