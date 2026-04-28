using Microsoft.EntityFrameworkCore;
using QLThuVien.Models;

namespace QLThuVien.Data
{
    public class QLThuVienContext : DbContext
    {
        public QLThuVienContext(DbContextOptions<QLThuVienContext> options) : base(options) { }

        public DbSet<Bangcap> Bangcaps { get; set; }
        public DbSet<Nhaxuatban> Nhaxuatbans { get; set; }
        public DbSet<Sach> Sachs { get; set; }
        public DbSet<Docgia> Docgias { get; set; }
        public DbSet<Nhanvien> Nhanviens { get; set; }
        public DbSet<Phieumuonsach> Phieumuonsachs { get; set; }
        public DbSet<Chitietphieumuon> Chitietphieumuons { get; set; }
        public DbSet<Phieuthutien> Phieuthutiens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite PK for CHITIETPHIEUMUON
            modelBuilder.Entity<Chitietphieumuon>()
                .HasKey(c => new { c.MaSach, c.MaPhieuMuon });

            // CHITIETPHIEUMUON -> SACH (cascade delete)
            modelBuilder.Entity<Chitietphieumuon>()
                .HasOne(c => c.Sach)
                .WithMany(s => s.Chitietphieumuons)
                .HasForeignKey(c => c.MaSach)
                .OnDelete(DeleteBehavior.Cascade);

            // CHITIETPHIEUMUON -> PHIEUMUONSACH
            modelBuilder.Entity<Chitietphieumuon>()
                .HasOne(c => c.Phieumuonsach)
                .WithMany(p => p.Chitietphieumuons)
                .HasForeignKey(c => c.MaPhieuMuon)
                .OnDelete(DeleteBehavior.Restrict);

            // PHIEUMUONSACH -> DOCGIA (cascade delete)
            modelBuilder.Entity<Phieumuonsach>()
                .HasOne(p => p.Docgia)
                .WithMany(d => d.Phieumuonsachs)
                .HasForeignKey(p => p.MaDocGia)
                .OnDelete(DeleteBehavior.Cascade);

            // PHIEUTHUTIEN -> DOCGIA
            modelBuilder.Entity<Phieuthutien>()
                .HasOne(p => p.Docgia)
                .WithMany(d => d.Phieuthutiens)
                .HasForeignKey(p => p.MaDocGia)
                .OnDelete(DeleteBehavior.Restrict);

            // PHIEUTHUTIEN -> NHANVIEN (cascade delete)
            modelBuilder.Entity<Phieuthutien>()
                .HasOne(p => p.Nhanvien)
                .WithMany(n => n.Phieuthutiens)
                .HasForeignKey(p => p.MaNhanVien)
                .OnDelete(DeleteBehavior.Cascade);

            // NHANVIEN -> BANGCAP (cascade delete)
            modelBuilder.Entity<Nhanvien>()
                .HasOne(n => n.Bangcap)
                .WithMany(b => b.Nhanviens)
                .HasForeignKey(n => n.MaBangCap)
                .OnDelete(DeleteBehavior.Cascade);

            // SACH -> NHAXUATBAN (set null on delete)
            modelBuilder.Entity<Sach>()
                .HasOne(s => s.Nhaxuatban)
                .WithMany(n => n.Sachs)
                .HasForeignKey(s => s.MaNXB)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
