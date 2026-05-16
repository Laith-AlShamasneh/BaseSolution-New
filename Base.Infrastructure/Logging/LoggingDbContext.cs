using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Logging;

public class LoggingDbContext : DbContext
{
    public LoggingDbContext(DbContextOptions<LoggingDbContext> options)
        : base(options) { }

    public DbSet<AppLog> Logs => Set<AppLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppLog>(entity =>
        {
            entity.ToTable("SystemLogs");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Level).HasMaxLength(50);
            entity.Property(x => x.Message).HasMaxLength(4000);

            entity.Property(x => x.Exception).HasColumnType("nvarchar(max)");
            entity.Property(x => x.PropertiesJson).HasColumnType("nvarchar(max)");
        });
    }
}
