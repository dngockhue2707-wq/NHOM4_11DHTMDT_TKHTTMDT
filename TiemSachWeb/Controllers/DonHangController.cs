using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    public class DonHangController : Controller
    {
        private readonly TiemSachContext _context;

        public DonHangController(TiemSachContext context)
        {
            _context = context;
        }

        private int? LayUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        [HttpGet]
        public async Task<IActionResult> ThanhToan()
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gioHang = await _context.GioHangs
                .Include(x => x.GioHangChiTiets)
                .ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.IdTaiKhoan == userId.Value);

            if (gioHang == null || gioHang.GioHangChiTiets.Count == 0)
                return RedirectToAction("Index", "GioHang");

            return View(gioHang);
        }

        [HttpPost]
        public async Task<IActionResult> ThanhToan(string diaChiGiao, string hinhThucThanhToan)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gioHang = await _context.GioHangs
                .Include(x => x.GioHangChiTiets)
                .ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.IdTaiKhoan == userId.Value);

            if (gioHang == null || gioHang.GioHangChiTiets.Count == 0)
                return RedirectToAction("Index", "GioHang");

            bool IsEbook(Sach? s) =>
                s != null && (s.LoaiSach ?? "").Trim().Equals("Ebook", StringComparison.OrdinalIgnoreCase);

            var coEbook = gioHang.GioHangChiTiets.Any(x => IsEbook(x.Sach));
            var coSachGiay = gioHang.GioHangChiTiets.Any(x => !IsEbook(x.Sach));

            if (coEbook)
                hinhThucThanhToan = "Chuyển khoản";

            if (coSachGiay && string.IsNullOrWhiteSpace(diaChiGiao))
            {
                ModelState.AddModelError("diaChiGiao", "Địa chỉ giao hàng không được để trống.");
                return View(gioHang);
            }

            decimal tongTien = 0;
            foreach (var item in gioHang.GioHangChiTiets)
            {
                var gia = item.Sach?.Gia ?? 0m;
                var sl = item.SoLuong ?? 0;
                tongTien += gia * sl;
            }

            var don = new DonHang
            {
                IdTaiKhoan = userId.Value,
                NgayDat = DateTime.Now,
                TongTien = tongTien,
                TrangThai = "Đã thanh toán",
                DiaChiGiao = coSachGiay ? diaChiGiao : null,
                HinhThucThanhToan = hinhThucThanhToan
            };

            _context.DonHangs.Add(don);
            await _context.SaveChangesAsync();

            foreach (var item in gioHang.GioHangChiTiets)
            {
                var gia = item.Sach?.Gia ?? 0m;
                var sl = item.SoLuong ?? 0;

                var ct = new ChiTietDonHang
                {
                    IdDonHang = don.Id,
                    IdSach = item.IdSach,
                    SoLuong = sl,
                    Gia = gia
                };
                _context.ChiTietDonHangs.Add(ct);

                if (!IsEbook(item.Sach))
                {
                    var ton = await _context.TonKhos.FirstOrDefaultAsync(x => x.IdSach == item.IdSach);
                    if (ton != null)
                    {
                        ton.SoLuongTon -= sl;
                        if (ton.SoLuongTon < 0) ton.SoLuongTon = 0;
                        _context.TonKhos.Update(ton);
                    }
                }
            }

            _context.GioHangChiTiets.RemoveRange(gioHang.GioHangChiTiets);
            await _context.SaveChangesAsync();

            return RedirectToAction("ChiTiet", new { id = don.Id });
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var don = await _context.DonHangs
                .Include(x => x.TaiKhoan)
                .Include(x => x.NguoiGiaoHang)
                .Include(x => x.ChiTietDonHangs).ThenInclude(x => x.Sach)
                .Include(x => x.LichSuDonHangs)
                .FirstOrDefaultAsync(x => x.Id == id && x.IdTaiKhoan == userId.Value);

            if (don == null)
                return NotFound();

            return View(don);
        }

        public async Task<IActionResult> LichSu()
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var list = await _context.DonHangs
                .Where(x => x.IdTaiKhoan == userId.Value)
                .Include(x => x.NguoiGiaoHang)
                .OrderByDescending(x => x.NgayDat)
                .ToListAsync();

            return View(list);
        }
    }
}
