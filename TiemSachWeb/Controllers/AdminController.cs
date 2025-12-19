using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TongSach = await _context.Sachs.CountAsync();
            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();
            ViewBag.TongNguoiDung = await _context.TaiKhoans.CountAsync();

            var homNay = DateTime.Today;
            var tuNgay = homNay.AddDays(-29);
            var denNgay = homNay.AddDays(1);

            ViewBag.DonMoi30 = await _context.DonHangs
                .Where(x => x.NgayDat.HasValue && x.NgayDat.Value >= tuNgay && x.NgayDat.Value < denNgay)
                .CountAsync();

            ViewBag.DoanhThu30 = await _context.DonHangs
                .Where(x => x.NgayDat.HasValue && x.NgayDat.Value >= tuNgay && x.NgayDat.Value < denNgay)
                .SumAsync(x => (decimal?)(x.TongTien ?? 0m)) ?? 0m;

            ViewBag.DonDangXuLy = await _context.DonHangs
                .Where(x => x.TrangThai == "Đang xử lý")
                .CountAsync();

            ViewBag.DonDangGiao = await _context.DonHangs
                .Where(x => x.TrangThai == "Đang giao")
                .CountAsync();

            ViewBag.DonHoanThanh = await _context.DonHangs
                .Where(x => x.TrangThai == "Hoàn thành")
                .CountAsync();

            ViewBag.DonHuy = await _context.DonHangs
                .Where(x => x.TrangThai == "Đã hủy" || x.TrangThai == "Hủy")
                .CountAsync();

            ViewBag.DanhGiaMoi7 = await _context.DanhGias
                .Where(x => x.NgayDanhGia.HasValue && x.NgayDanhGia.Value >= homNay.AddDays(-6) && x.NgayDanhGia.Value < denNgay)
                .CountAsync();

            var donTheoTrangThai = await _context.DonHangs
                .Where(x => x.TrangThai != null)
                .GroupBy(x => x.TrangThai!)
                .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
                .OrderByDescending(x => x.SoLuong)
                .ToListAsync();
            ViewBag.DonTheoTrangThai = donTheoTrangThai;

            var doanhThuTheoNgay = await _context.DonHangs
                .Where(x => x.NgayDat.HasValue && x.NgayDat.Value >= tuNgay && x.NgayDat.Value < denNgay)
                .GroupBy(x => x.NgayDat!.Value.Date)
                .Select(g => new { Ngay = g.Key, Tong = g.Sum(x => (decimal?)(x.TongTien ?? 0m)) ?? 0m })
                .OrderBy(x => x.Ngay)
                .ToListAsync();
            ViewBag.DoanhThuTheoNgay = doanhThuTheoNgay;

            var topSach = await _context.ChiTietDonHangs
                .Include(x => x.Sach)
                .GroupBy(x => new { x.IdSach, TenSach = x.Sach!.TenSach })
                .Select(g => new
                {
                    TenSach = g.Key.TenSach,
                    SoLuong = g.Sum(x => (int)(x.SoLuong ?? 0)),
                    DoanhThu = g.Sum(x => (decimal?)(x.Gia ?? 0m) * (x.SoLuong ?? 0)) ?? 0m
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(5)
                .ToListAsync();
            ViewBag.TopSach = topSach;

            var donGanDay = await _context.DonHangs
                .Include(x => x.TaiKhoan)
                .OrderByDescending(x => x.NgayDat)
                .Take(6)
                .ToListAsync();
            ViewBag.DonGanDay = donGanDay;

            return View();
        }

        public IActionResult DonHang()
        {
            return RedirectToAction("Index", "AdminDonHang");
        }
    }
}
