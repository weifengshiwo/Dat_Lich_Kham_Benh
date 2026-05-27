using DatLichKhamBenh.Models;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ChuyenKhoa> ChuyenKhoas => Set<ChuyenKhoa>();
    public DbSet<CoSoYTe> CoSoYTes => Set<CoSoYTe>();
    public DbSet<BacSi> BacSis => Set<BacSi>();
    public DbSet<LichHen> LichHens => Set<LichHen>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BacSi>()
            .HasOne(b => b.ChuyenKhoa)
            .WithMany(c => c.BacSis)
            .HasForeignKey(b => b.ChuyenKhoaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BacSi>()
            .HasOne(b => b.CoSoYTe)
            .WithMany(c => c.BacSis)
            .HasForeignKey(b => b.CoSoYTeId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LichHen>()
            .HasOne(l => l.BacSi)
            .WithMany(b => b.LichHens)
            .HasForeignKey(l => l.BacSiId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
