using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDonHangController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminDonHangController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? trangThai)
        {
            var query = _context.DonHangs
                .Include(x => x.TaiKhoan)
                .Include(x => x.NguoiGiaoHang)
                .OrderByDescending(x => x.NgayDat)
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.TrangThai == trangThai);

            var list = await query.ToListAsync();

            var trangThaiList = await _context.DonHangs
                .Where(x => x.TrangThai != null)
                .Select(x => x.TrangThai!)
                .Distinct()
                .ToListAsync();

            ViewBag.TrangThaiList = trangThaiList;
            ViewBag.TrangThai = trangThai;

            return View(list);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var don = await _context.DonHangs
                .Include(x => x.TaiKhoan)
                .Include(x => x.NguoiGiaoHang)
                .Include(x => x.ChiTietDonHangs).ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (don == null) return NotFound();

            ViewBag.TrangThaiList = new List<string>
            {
                "Chờ xác nhận",
                "Đang xử lý",
                "Đang giao",
                "Hoàn thành",
                "Đã hủy",
                "Giao thất bại"
            };

            var shipperQuery = _context.NguoiGiaoHangs.AsQueryable();
            shipperQuery = shipperQuery.Where(s => s.TrangThai == "Rảnh" || s.Id == don.IdNguoiGiaoHang);

            ViewBag.ShipperList = await shipperQuery
                .OrderBy(x => x.KhuVuc)
                .ThenBy(x => x.HoTen)
                .ToListAsync();

            return View(don);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai, int? idNguoiGiaoHang, string? ghiChu)
        {
            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Id == id);
            if (don == null) return NotFound();

            if (don.TrangThai == "Hoàn thành" || don.TrangThai == "Đã hủy")
            {
                TempData["Err"] = "Đơn đã kết thúc, không thể phân công/đổi shipper.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            var oldTrangThai = don.TrangThai;
            var oldShipperId = don.IdNguoiGiaoHang;

            if (idNguoiGiaoHang.HasValue)
            {
                var newShipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == idNguoiGiaoHang.Value);
                if (newShipper == null)
                {
                    TempData["Err"] = "Shipper không tồn tại.";
                    return RedirectToAction(nameof(ChiTiet), new { id });
                }

                if (newShipper.TrangThai != "Rảnh" && newShipper.Id != oldShipperId)
                {
                    TempData["Err"] = "Shipper này đang bận, vui lòng chọn người khác.";
                    return RedirectToAction(nameof(ChiTiet), new { id });
                }

                if (oldShipperId.HasValue && oldShipperId.Value != newShipper.Id)
                {
                    var oldShipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == oldShipperId.Value);
                    if (oldShipper != null) oldShipper.TrangThai = "Rảnh";
                }

                don.IdNguoiGiaoHang = newShipper.Id;
                newShipper.TrangThai = "Đang giao";

                if (don.TrangThai == "Chờ xác nhận" || don.TrangThai == "Đang xử lý")
                    don.TrangThai = "Đang giao";
                else
                    don.TrangThai = trangThai;
            }
            else
            {
                if (oldShipperId.HasValue)
                {
                    var oldShipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == oldShipperId.Value);
                    if (oldShipper != null) oldShipper.TrangThai = "Rảnh";
                }

                don.IdNguoiGiaoHang = null;
                don.TrangThai = trangThai == "Đang giao" ? "Đang xử lý" : trangThai;
            }

            if (don.TrangThai == "Hoàn thành" || don.TrangThai == "Đã hủy" || don.TrangThai == "Giao thất bại")
            {
                if (don.IdNguoiGiaoHang.HasValue)
                {
                    var s = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == don.IdNguoiGiaoHang.Value);
                    if (s != null) s.TrangThai = "Rảnh";
                }
            }

            _context.LichSuDonHangs.Add(new LichSuDonHang
            {
                IdDonHang = id,
                TrangThai = don.TrangThai,
                GhiChu = TaoGhiChu(ghiChu, oldShipperId, don.IdNguoiGiaoHang, oldTrangThai, don.TrangThai),
                NgayCapNhat = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["Ok"] = "Cập nhật thành công.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        public async Task<IActionResult> LichSu(int id)
        {
            var don = await _context.DonHangs
                .Include(x => x.TaiKhoan)
                .Include(x => x.NguoiGiaoHang)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (don == null) return NotFound();

            var list = await _context.LichSuDonHangs
                .Where(x => x.IdDonHang == id)
                .OrderByDescending(x => x.NgayCapNhat)
                .ToListAsync();

            ViewBag.DonHang = don;
            return View(list);
        }

        private string? TaoGhiChu(string? ghiChu, int? oldShipperId, int? newShipperId, string? oldTrangThai, string? newTrangThai)
        {
            var a = (ghiChu ?? "").Trim();

            string? p = null;

            if (oldShipperId != newShipperId)
            {
                if (newShipperId == null) p = $"Hủy phân công shipper #{oldShipperId}";
                else if (oldShipperId == null) p = $"Phân công shipper #{newShipperId}";
                else p = $"Đổi shipper #{oldShipperId} → #{newShipperId}";
            }

            if (oldTrangThai != newTrangThai)
            {
                var st = $"Trạng thái: {oldTrangThai} → {newTrangThai}";
                p = p == null ? st : (p + " | " + st);
            }

            if (string.IsNullOrWhiteSpace(p)) return string.IsNullOrWhiteSpace(a) ? null : a;
            if (string.IsNullOrWhiteSpace(a)) return p;
            return p + " | " + a;
        }
    }
}
