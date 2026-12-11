using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    public partial class DatLichSuaXeEntities : DbContext
    {
        public DatLichSuaXeEntities()
            : base("name=DatLichSuaXeEntities")
        {
        }

        public virtual DbSet<ChiTietPhieu> ChiTietPhieu { get; set; }
        public virtual DbSet<HangMuc> HangMuc { get; set; }
        public virtual DbSet<HoaDon> HoaDon { get; set; }
        public virtual DbSet<KhachHang> KhachHang { get; set; }
        public virtual DbSet<LichHen> LichHen { get; set; }
        public virtual DbSet<NhanVien> NhanVien { get; set; }
        public virtual DbSet<PhieuSuaChua> PhieuSuaChua { get; set; }
        public virtual DbSet<XeMay> XeMay { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTietPhieu>()
                .Property(e => e.MaCT)
                .IsUnicode(false);

            modelBuilder.Entity<ChiTietPhieu>()
                .Property(e => e.MaPhieu)
                .IsUnicode(false);

            modelBuilder.Entity<ChiTietPhieu>()
                .Property(e => e.MaHM)
                .IsUnicode(false);

            modelBuilder.Entity<ChiTietPhieu>()
                .Property(e => e.DonGia)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HangMuc>()
                .Property(e => e.MaHM)
                .IsUnicode(false);

            modelBuilder.Entity<HangMuc>()
                .Property(e => e.DonGia)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HangMuc>()
                .HasMany(e => e.ChiTietPhieu)
                .WithRequired(e => e.HangMuc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HangMuc>()
                .HasMany(e => e.LichHen)
                .WithRequired(e => e.HangMuc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<HoaDon>()
                .Property(e => e.MaHD)
                .IsUnicode(false);

            modelBuilder.Entity<HoaDon>()
                .Property(e => e.MaPhieu)
                .IsUnicode(false);

            modelBuilder.Entity<HoaDon>()
                .Property(e => e.MaNVLap)
                .IsUnicode(false);

            modelBuilder.Entity<HoaDon>()
                .Property(e => e.TongTien)
                .HasPrecision(18, 0);

            modelBuilder.Entity<KhachHang>()
                .Property(e => e.MaKH)
                .IsUnicode(false);

            modelBuilder.Entity<KhachHang>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<KhachHang>()
                .HasMany(e => e.XeMay)
                .WithRequired(e => e.KhachHang)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LichHen>()
                .Property(e => e.MaLH)
                .IsUnicode(false);

            modelBuilder.Entity<LichHen>()
                .Property(e => e.MaXe)
                .IsUnicode(false);

            modelBuilder.Entity<LichHen>()
                .Property(e => e.MaHM)
                .IsUnicode(false);

            modelBuilder.Entity<LichHen>()
                .HasMany(e => e.PhieuSuaChua)
                .WithRequired(e => e.LichHen)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NhanVien>()
                .Property(e => e.MaNV)
                .IsUnicode(false);

            modelBuilder.Entity<NhanVien>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<NhanVien>()
                .Property(e => e.MatKhauHash)
                .IsUnicode(false);

            modelBuilder.Entity<NhanVien>()
                .HasMany(e => e.HoaDon)
                .WithRequired(e => e.NhanVien)
                .HasForeignKey(e => e.MaNVLap)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NhanVien>()
                .HasMany(e => e.PhieuSuaChua)
                .WithRequired(e => e.NhanVien)
                .HasForeignKey(e => e.MaNVPhuTrach)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PhieuSuaChua>()
                .Property(e => e.MaPhieu)
                .IsUnicode(false);

            modelBuilder.Entity<PhieuSuaChua>()
                .Property(e => e.MaLH)
                .IsUnicode(false);

            modelBuilder.Entity<PhieuSuaChua>()
                .Property(e => e.MaNVPhuTrach)
                .IsUnicode(false);

            modelBuilder.Entity<PhieuSuaChua>()
                .HasMany(e => e.HoaDon)
                .WithRequired(e => e.PhieuSuaChua)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<XeMay>()
                .Property(e => e.MaXe)
                .IsUnicode(false);

            modelBuilder.Entity<XeMay>()
                .Property(e => e.BienSo)
                .IsUnicode(false);

            modelBuilder.Entity<XeMay>()
                .Property(e => e.MaKH)
                .IsUnicode(false);

            modelBuilder.Entity<XeMay>()
                .HasMany(e => e.LichHen)
                .WithRequired(e => e.XeMay)
                .WillCascadeOnDelete(false);
        }
    }
}
