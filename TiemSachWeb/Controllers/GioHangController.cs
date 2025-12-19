using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    public class GioHangController : Controller
    {
        private readonly TiemSachContext _context;

        public GioHangController(TiemSachContext context)
        {
            _context = context;
        }

        private int? LayUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        private async Task<GioHang> LayHoacTaoGioHang(int userId)
        {
            var gioHang = await _context.GioHangs
                .Include(x => x.GioHangChiTiets)
                .ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.IdTaiKhoan == userId);

            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    IdTaiKhoan = userId,
                    GioHangChiTiets = new List<GioHangChiTiet>()
                };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync();
            }

            return gioHang;
        }

        public async Task<IActionResult> Index()
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gioHang = await _context.GioHangs
                .Include(x => x.GioHangChiTiets)
                .ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.IdTaiKhoan == userId.Value);

            return View(gioHang);
        }

        public async Task<IActionResult> Them(int idSach, int soLuong = 1, string? returnUrl = null)
        {
            if (soLuong <= 0) soLuong = 1;

            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var sach = await _context.Sachs.FindAsync(idSach);
            if (sach == null)
                return NotFound();

            var gioHang = await LayHoacTaoGioHang(userId.Value);

            var item = gioHang.GioHangChiTiets.FirstOrDefault(x => x.IdSach == idSach);
            if (item == null)
            {
                item = new GioHangChiTiet
                {
                    IdGioHang = gioHang.Id,
                    IdSach = idSach,
                    SoLuong = soLuong
                };
                _context.GioHangChiTiets.Add(item);
            }
            else
            {
                item.SoLuong = (item.SoLuong ?? 0) + soLuong;
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrWhiteSpace(referer))
                return Redirect(referer);

            return RedirectToAction("Index", "Sach");
        }

        [HttpPost]
        public async Task<IActionResult> CapNhat(int idChiTiet, int soLuong)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var item = await _context.GioHangChiTiets
                .Include(x => x.GioHang)
                .FirstOrDefaultAsync(x =>
                    x.Id == idChiTiet &&
                    _context.GioHangs.Any(g => g.Id == x.IdGioHang && g.IdTaiKhoan == userId.Value));

            if (item == null)
                return NotFound();

            if (soLuong <= 0)
            {
                _context.GioHangChiTiets.Remove(item);
            }
            else
            {
                item.SoLuong = soLuong;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Xoa(int idChiTiet)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var item = await _context.GioHangChiTiets
                .Include(x => x.GioHang)
                .FirstOrDefaultAsync(x => x.Id == idChiTiet && x.GioHang != null && x.GioHang.IdTaiKhoan == userId.Value);

            if (item == null)
                return NotFound();

            _context.GioHangChiTiets.Remove(item);
            await _context.SaveChangesAsync();

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrWhiteSpace(referer))
                return Redirect(referer);

            return RedirectToAction("Index");
        }
    }
}
