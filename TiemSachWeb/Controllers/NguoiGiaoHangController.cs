using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Shipper")]
    public class NguoiGiaoHangController : Controller
    {
        private readonly TiemSachContext _context;

        public NguoiGiaoHangController(TiemSachContext context)
        {
            _context = context;
        }

        private int? GetTaiKhoanId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(idStr)) return null;
            if (!int.TryParse(idStr, out var id)) return null;
            return id;
        }

        private async Task<int?> GetNguoiGiaoHangId()
        {
            var tkId = GetTaiKhoanId();
            if (tkId == null) return null;

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Id == tkId);
            return tk?.IdNguoiGiaoHang;
        }

        public async Task<IActionResult> Dashboard()
        {
            var ngId = await GetNguoiGiaoHangId();
            if (ngId == null) return Forbid();

            var choNhan = await _context.DonHangs.CountAsync(x => x.IdNguoiGiaoHang == ngId && x.TrangThai == "Chờ nhận");
            var dangGiao = await _context.DonHangs.CountAsync(x => x.IdNguoiGiaoHang == ngId && x.TrangThai == "Đang giao");
            var hoanThanh = await _context.DonHangs.CountAsync(x => x.IdNguoiGiaoHang == ngId && x.TrangThai == "Hoàn thành");
            var thatBai = await _context.DonHangs.CountAsync(x => x.IdNguoiGiaoHang == ngId && x.TrangThai == "Giao thất bại");

            ViewBag.ChoNhan = choNhan;
            ViewBag.DangGiao = dangGiao;
            ViewBag.HoanThanh = hoanThanh;
            ViewBag.ThatBai = thatBai;

            var donGanDay = await _context.DonHangs
                .Where(x => x.IdNguoiGiaoHang == ngId)
                .OrderByDescending(x => x.NgayDat)
                .Take(10)
                .ToListAsync();

            return View(donGanDay);
        }

        public async Task<IActionResult> Don(string? trangThai)
        {
            var ngId = await GetNguoiGiaoHangId();
            if (ngId == null) return Forbid();

            var q = _context.DonHangs
                .Where(x => x.IdNguoiGiaoHang == ngId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
                q = q.Where(x => x.TrangThai == trangThai);

            ViewBag.TrangThai = trangThai;

            var list = await q.OrderByDescending(x => x.NgayDat).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var ngId = await GetNguoiGiaoHangId();
            if (ngId == null) return Forbid();

            var don = await _context.DonHangs
                .Include(x => x.ChiTietDonHangs).ThenInclude(x => x.Sach)
                .Include(x => x.LichSuDonHangs)
                .FirstOrDefaultAsync(x => x.Id == id && x.IdNguoiGiaoHang == ngId);

            if (don == null) return NotFound();
            return View(don);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhanDon(int id)
        {
            var ngId = await GetNguoiGiaoHangId();
            if (ngId == null) return Forbid();

            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Id == id && x.IdNguoiGiaoHang == ngId);
            if (don == null) return NotFound();

            if (don.TrangThai != "Chờ nhận")
            {
                TempData["Err"] = "Đơn không ở trạng thái Chờ nhận.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            don.TrangThai = "Đang giao";

            var shipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == ngId);
            if (shipper != null) shipper.TrangThai = "Đang giao";

            _context.LichSuDonHangs.Add(new LichSuDonHang
            {
                IdDonHang = don.Id,
                TrangThai = "Đang giao",
                GhiChu = "Người giao hàng nhận đơn",
                NgayCapNhat = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["Ok"] = "Đã nhận đơn.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai, string? ghiChu)
        {
            var ngId = await GetNguoiGiaoHangId();
            if (ngId == null) return Forbid();

            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Id == id && x.IdNguoiGiaoHang == ngId);
            if (don == null) return NotFound();

            var hopLe = trangThai == "Đang giao" || trangThai == "Hoàn thành" || trangThai == "Giao thất bại";
            if (!hopLe)
            {
                TempData["Err"] = "Trạng thái không hợp lệ.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            if (don.TrangThai == "Hoàn thành" || don.TrangThai == "Đã hủy")
            {
                TempData["Err"] = "Đơn đã kết thúc, không thể cập nhật.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            don.TrangThai = trangThai;

            var shipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == ngId);
            if (shipper != null)
            {
                if (trangThai == "Hoàn thành" || trangThai == "Giao thất bại")
                    shipper.TrangThai = "Rảnh";
                else
                    shipper.TrangThai = "Đang giao";
            }

            _context.LichSuDonHangs.Add(new LichSuDonHang
            {
                IdDonHang = don.Id,
                TrangThai = trangThai,
                GhiChu = ghiChu,
                NgayCapNhat = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["Ok"] = "Cập nhật trạng thái thành công.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
