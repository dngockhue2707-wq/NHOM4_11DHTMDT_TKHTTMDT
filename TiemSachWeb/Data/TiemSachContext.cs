using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Models;

namespace TiemSachWeb.Data
{
    public class TiemSachContext : DbContext
    {
        public TiemSachContext(DbContextOptions<TiemSachContext> options) : base(options) { }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<Sach> Sachs { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<GioHangChiTiet> GioHangChiTiets { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<TonKho> TonKhos { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<NguoiGiaoHang> NguoiGiaoHangs { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<ThanhToan> ThanhToans { get; set; }
        public DbSet<LichSuDonHang> LichSuDonHangs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan");
            modelBuilder.Entity<Sach>().ToTable("Sach");
            modelBuilder.Entity<GioHang>().ToTable("GioHang");
            modelBuilder.Entity<GioHangChiTiet>().ToTable("GioHangChiTiet");
            modelBuilder.Entity<DonHang>().ToTable("DonHang");
            modelBuilder.Entity<ChiTietDonHang>().ToTable("ChiTietDonHang");
            modelBuilder.Entity<TonKho>().ToTable("TonKho");
            modelBuilder.Entity<DanhGia>().ToTable("DanhGia");
            modelBuilder.Entity<NguoiGiaoHang>().ToTable("NguoiGiaoHang");
            modelBuilder.Entity<NhaCungCap>().ToTable("NhaCungCap");
            modelBuilder.Entity<PhieuNhap>().ToTable("PhieuNhap");
            modelBuilder.Entity<ChiTietPhieuNhap>().ToTable("ChiTietPhieuNhap");
            modelBuilder.Entity<ThanhToan>().ToTable("ThanhToan");
            modelBuilder.Entity<LichSuDonHang>().ToTable("LichSuDonHang");

            modelBuilder.Entity<TaiKhoan>().HasKey(x => x.Id);
            modelBuilder.Entity<Sach>().HasKey(x => x.Id);
            modelBuilder.Entity<GioHang>().HasKey(x => x.Id);
            modelBuilder.Entity<GioHangChiTiet>().HasKey(x => x.Id);
            modelBuilder.Entity<DonHang>().HasKey(x => x.Id);
            modelBuilder.Entity<ChiTietDonHang>().HasKey(x => x.Id);
            modelBuilder.Entity<TonKho>().HasKey(x => x.Id);
            modelBuilder.Entity<DanhGia>().HasKey(x => x.Id);
            modelBuilder.Entity<NguoiGiaoHang>().HasKey(x => x.Id);
            modelBuilder.Entity<NhaCungCap>().HasKey(x => x.Id);
            modelBuilder.Entity<PhieuNhap>().HasKey(x => x.Id);
            modelBuilder.Entity<ChiTietPhieuNhap>().HasKey(x => x.Id);
            modelBuilder.Entity<ThanhToan>().HasKey(x => x.Id);
            modelBuilder.Entity<LichSuDonHang>().HasKey(x => x.Id);

            modelBuilder.Entity<GioHang>()
                .HasOne(g => g.TaiKhoan)
                .WithOne(t => t.GioHang)
                .HasForeignKey<GioHang>(g => g.IdTaiKhoan);

            modelBuilder.Entity<GioHang>().Ignore("TaiKhoanId");

            modelBuilder.Entity<GioHangChiTiet>()
                .HasOne(ct => ct.GioHang)
                .WithMany(g => g.GioHangChiTiets)
                .HasForeignKey(ct => ct.IdGioHang);

            modelBuilder.Entity<GioHangChiTiet>()
                .HasOne(ct => ct.Sach)
                .WithMany(s => s.GioHangChiTiets)
                .HasForeignKey(ct => ct.IdSach);

            modelBuilder.Entity<DonHang>()
                .HasOne(d => d.TaiKhoan)
                .WithMany(t => t.DonHangs)
                .HasForeignKey(d => d.IdTaiKhoan);

            modelBuilder.Entity<DonHang>()
                .HasOne(d => d.NguoiGiaoHang)
                .WithMany(g => g.DonHangs)
                .HasForeignKey(d => d.IdNguoiGiaoHang);

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(ct => ct.DonHang)
                .WithMany(d => d.ChiTietDonHangs)
                .HasForeignKey(ct => ct.IdDonHang);

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(ct => ct.Sach)
                .WithMany(s => s.ChiTietDonHangs)
                .HasForeignKey(ct => ct.IdSach);

            modelBuilder.Entity<DanhGia>()
                .HasOne(dg => dg.Sach)
                .WithMany(s => s.DanhGias)
                .HasForeignKey(dg => dg.IdSach);

            modelBuilder.Entity<DanhGia>()
                .HasOne(dg => dg.TaiKhoan)
                .WithMany(t => t.DanhGias)
                .HasForeignKey(dg => dg.IdTaiKhoan);

            modelBuilder.Entity<DanhGia>().Ignore("SachId");
            modelBuilder.Entity<DanhGia>().Ignore("TaiKhoanId");

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(p => p.NhaCungCap)
                .WithMany(n => n.PhieuNhaps)
                .HasForeignKey(p => p.IdNhaCungCap);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(ct => ct.PhieuNhap)
                .WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(ct => ct.IdPhieuNhap);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(ct => ct.Sach)
                .WithMany(s => s.ChiTietPhieuNhaps)
                .HasForeignKey(ct => ct.IdSach);

            modelBuilder.Entity<LichSuDonHang>()
                .HasOne(ls => ls.DonHang)
                .WithMany(d => d.LichSuDonHangs)
                .HasForeignKey(ls => ls.IdDonHang);

            modelBuilder.Entity<TonKho>()
                .HasOne(t => t.Sach)
                .WithMany(s => s.TonKhos)
                .HasForeignKey(t => t.IdSach);

            modelBuilder.Entity<ThanhToan>()
                .HasOne(t => t.DonHang)
                .WithOne(d => d.ThanhToan)
                .HasForeignKey<ThanhToan>(t => t.IdDonHang);
        
            modelBuilder.Entity<DonHang>()
                .HasOne(d => d.NguoiGiaoHang)
                .WithMany(g => g.DonHangs)
                .HasForeignKey(d => d.IdNguoiGiaoHang)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TaiKhoan>()
                .HasOne(t => t.NguoiGiaoHang)
                .WithMany()
                .HasForeignKey(t => t.IdNguoiGiaoHang)
                .OnDelete(DeleteBehavior.SetNull);


        }
    }
}
