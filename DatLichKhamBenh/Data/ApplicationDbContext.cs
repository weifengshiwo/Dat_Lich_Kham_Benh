using DatLichKhamBenh.Models;
using Microsoft.EntityFrameworkCore;

namespace DatLichKhamBenh.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ChuyenKhoa> ChuyenKhoa => Set<ChuyenKhoa>();
    public DbSet<CoSoYTe> CoSoYTe => Set<CoSoYTe>();
    public DbSet<BacSi> BacSi => Set<BacSi>();
    public DbSet<LichHen> LichHen => Set<LichHen>();
    public DbSet<ThanhToan> ThanhToan => Set<ThanhToan>();
    public DbSet<TinNhanHoTro> TinNhanHoTro => Set<TinNhanHoTro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChuyenKhoa>().ToTable("ChuyenKhoa");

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

        modelBuilder.Entity<LichHen>()
            .HasOne(l => l.CoSoYTe)
            .WithMany()
            .HasForeignKey(l => l.CoSoYTeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LichHen>()
            .Property(l => l.TongTien)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ThanhToan>()
            .Property(t => t.SoTien)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ThanhToan>()
            .HasOne(t => t.LichHen)
            .WithMany(l => l.ThanhToans)
            .HasForeignKey(t => t.LichHenId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LichHen>()
            .HasIndex(l => new { l.BacSiId, l.NgayKham, l.GioKham })
            .IsUnique();
    }
}
