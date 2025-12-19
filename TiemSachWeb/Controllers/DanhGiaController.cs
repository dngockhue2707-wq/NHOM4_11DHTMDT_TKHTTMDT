using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize]
    public class DanhGiaController : Controller
    {
        private readonly TiemSachContext _context;

        public DanhGiaController(TiemSachContext context)
        {
            _context = context;
        }

        private int? LayUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        [HttpPost]
        public async Task<IActionResult> TaoMoi(int idSach, int soSao, string? binhLuan)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var sach = await _context.Sachs.FirstOrDefaultAsync(x => x.Id == idSach);
            if (sach == null)
                return NotFound();

            if (soSao < 1) soSao = 1;
            if (soSao > 5) soSao = 5;

            var danhGia = new DanhGia
            {
                IdTaiKhoan = userId.Value,
                IdSach = idSach,
                SoSao = soSao,
                BinhLuan = binhLuan?? string.Empty,
                NgayDanhGia = DateTime.Now
            };

            _context.DanhGias.Add(danhGia);
            await _context.SaveChangesAsync();

            return RedirectToAction("ChiTiet", "Sach", new { id = idSach });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> XoaAdmin(int id)
        {
            var dg = await _context.DanhGias.FirstOrDefaultAsync(x => x.Id == id);
            if (dg == null)
                return NotFound();

            var idSach = dg.IdSach;

            _context.DanhGias.Remove(dg);
            await _context.SaveChangesAsync();

            if (idSach.HasValue)
                return RedirectToAction("ChiTiet", "Sach", new { id = idSach.Value });

            return RedirectToAction("Index", "Home");
        }
    }
}
