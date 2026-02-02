using Microsoft.EntityFrameworkCore;
using NetOcr.Models;

namespace NetOcr.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();

    public DbSet<FunctionRow> FunctionRows => Set<FunctionRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ImportJob>(entity =>
        {
            entity.Property(job => job.Status)
                .HasConversion<string>()
                .HasMaxLength(32);
        });

        modelBuilder.Entity<FunctionRow>(entity =>
        {
            entity.HasIndex(row => new { row.OrganizationCode, row.StructuralUnitCode });
            entity.HasIndex(row => row.ImportJobId);
        });
    }
}
