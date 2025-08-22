using Microsoft.EntityFrameworkCore;
using BareskrimApp.Models;

namespace BareskrimApp.Data;

public class BareskrimDbContext : DbContext
{
    public BareskrimDbContext(DbContextOptions<BareskrimDbContext> options)
        : base(options)
    {
    }

    public DbSet<Laporan> Laporan { get; set; }
    public DbSet<Kasus> Kasus { get; set; }
    public DbSet<Dokumen> Dokumen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<Laporan>()
            .HasOne(l => l.Kasus)
            .WithOne(k => k.Laporan)
            .HasForeignKey<Kasus>(k => k.LaporanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Kasus>()
            .HasMany(k => k.Dokumen)
            .WithOne(d => d.Kasus)
            .HasForeignKey(d => d.KasusId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure indexes
        modelBuilder.Entity<Laporan>()
            .HasIndex(l => l.Status);

        modelBuilder.Entity<Kasus>()
            .HasIndex(k => k.Status);

        modelBuilder.Entity<Kasus>()
            .HasIndex(k => k.NomorKasus)
            .IsUnique();
    }
}
