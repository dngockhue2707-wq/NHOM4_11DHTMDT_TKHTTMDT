using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDanhGiaController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminDanhGiaController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.DanhGias
                .Include(x => x.TaiKhoan)
                .Include(x => x.Sach)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToListAsync();

            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Xoa(int id)
        {
            var dg = await _context.DanhGias.FirstOrDefaultAsync(x => x.Id == id);
            if (dg == null) return NotFound();

            _context.DanhGias.Remove(dg);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
