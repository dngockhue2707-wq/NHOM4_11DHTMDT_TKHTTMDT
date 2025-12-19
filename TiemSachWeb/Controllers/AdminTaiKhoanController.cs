using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminTaiKhoanController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminTaiKhoanController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, string? role, bool? khoa)
        {
            var query = _context.TaiKhoans.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => (x.HoTen ?? "").Contains(q) || (x.Email ?? "").Contains(q));

            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(x => x.VaiTro == role);

            if (khoa.HasValue)
                query = query.Where(x => x.IsKhoa == khoa.Value);

            var list = await query.OrderByDescending(x => x.Id).ToListAsync();

            ViewBag.Q = q;
            ViewBag.Role = role;
            ViewBag.Khoa = khoa;

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiRole(int id)
        {
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Id == id);
            if (tk == null) return NotFound();

            if (tk.IdNguoiGiaoHang != null)
            {
                tk.VaiTro = tk.VaiTro == "Shipper" ? "User" : "Shipper";
            }
            else
            {
                if (tk.VaiTro == "Admin") tk.VaiTro = "User";
                else if (tk.VaiTro == "User") tk.VaiTro = "Shipper";
                else tk.VaiTro = "Admin";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiKhoa(int id)
        {
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Id == id);
            if (tk == null) return NotFound();

            tk.IsKhoa = !tk.IsKhoa;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Id == id);
            if (tk == null) return NotFound();

            if (tk.IdNguoiGiaoHang != null)
            {
                var dangGanDon = await _context.DonHangs
                    .AnyAsync(x => x.IdNguoiGiaoHang == tk.IdNguoiGiaoHang && x.TrangThai != "Hoàn thành" && x.TrangThai != "Đã hủy");

                if (dangGanDon)
                {
                    TempData["Err"] = "Không thể xóa: Shipper đang được gán cho đơn hàng.";
                    return RedirectToAction(nameof(Index));
                }
            }

            _context.TaiKhoans.Remove(tk);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
