using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminSachController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminSachController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Sachs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenSach.Contains(search));

            var list = await query
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();

            return View(list);
        }

        [HttpGet]
        public IActionResult TaoMoi()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TaoMoi(Sach model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.NgayTao = DateTime.Now;
            _context.Sachs.Add(model);
            await _context.SaveChangesAsync();

            var ton = new TonKho
            {
                IdSach = model.Id,
                SoLuongTon = 0
            };
            _context.TonKhos.Add(ton);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var sach = await _context.Sachs.FirstOrDefaultAsync(x => x.Id == id);
            if (sach == null)
                return NotFound();

            return View(sach);
        }

        [HttpPost]
        public async Task<IActionResult> ChinhSua(Sach model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var sach = await _context.Sachs.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (sach == null)
                return NotFound();

            sach.TenSach = model.TenSach;
            sach.TacGia = model.TacGia;
            sach.TheLoai = model.TheLoai;
            sach.MoTa = model.MoTa;
            sach.Gia = model.Gia;
            sach.LoaiSach = model.LoaiSach;
            sach.AnhBia = model.AnhBia;

            _context.Sachs.Update(sach);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Xoa(int id)
        {
            var sach = await _context.Sachs.FirstOrDefaultAsync(x => x.Id == id);
            if (sach == null)
                return NotFound();

            return View(sach);
        }

        [HttpPost, ActionName("Xoa")]
        public async Task<IActionResult> XacNhanXoa(int id)
        {
            var sach = await _context.Sachs
                .Include(x => x.ChiTietDonHangs)
                .Include(x => x.ChiTietPhieuNhaps)
                .Include(x => x.DanhGias)
                .Include(x => x.GioHangChiTiets)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sach == null)
                return NotFound();

            if (sach.ChiTietDonHangs.Any() || sach.ChiTietPhieuNhaps.Any())
            {
                ModelState.AddModelError(string.Empty, "Không thể xóa sách đã có giao dịch");
                return View("Xoa", sach);
            }

            var ton = await _context.TonKhos.FirstOrDefaultAsync(x => x.IdSach == id);
            if (ton != null)
                _context.TonKhos.Remove(ton);

            _context.DanhGias.RemoveRange(sach.DanhGias);
            _context.GioHangChiTiets.RemoveRange(sach.GioHangChiTiets);
            _context.Sachs.Remove(sach);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
