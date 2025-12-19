using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminNhapKhoController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminNhapKhoController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.PhieuNhaps
                .Include(x => x.NhaCungCap)
                .Include(x => x.ChiTietPhieuNhaps)
                .OrderByDescending(x => x.NgayNhap)
                .ToListAsync();

            foreach (var p in list)
            {
                p.TongTien = p.ChiTietPhieuNhaps.Sum(ct => (ct.SoLuong ?? 0) * (ct.DonGia ?? 0m));
            }

            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> TaoMoi()
        {
            ViewBag.NhaCungCap = await _context.NhaCungCaps.ToListAsync();
            ViewBag.Sachs = await _context.Sachs.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TaoMoi(int idNhaCungCap, List<int> idSach, List<int> soLuong, List<decimal> donGia)
        {
            if (idSach.Count != soLuong.Count || idSach.Count != donGia.Count || idSach.Count == 0)
            {
                ViewBag.Loi = "Dữ liệu không hợp lệ";
                ViewBag.NhaCungCap = await _context.NhaCungCaps.ToListAsync();
                ViewBag.Sachs = await _context.Sachs.ToListAsync();
                return View();
            }

            var phieu = new PhieuNhap
            {
                IdNhaCungCap = idNhaCungCap,
                NgayNhap = DateTime.Now,
                TongTien = 0
            };
            _context.PhieuNhaps.Add(phieu);
            await _context.SaveChangesAsync();

            decimal tongTien = 0;

            for (int i = 0; i < idSach.Count; i++)
            {
                var ct = new ChiTietPhieuNhap
                {
                    IdPhieuNhap = phieu.Id,
                    IdSach = idSach[i],
                    SoLuong = soLuong[i],
                    DonGia = donGia[i]
                };
                _context.ChiTietPhieuNhaps.Add(ct);

                tongTien += soLuong[i] * donGia[i];

                var ton = await _context.TonKhos.FirstOrDefaultAsync(x => x.IdSach == idSach[i]);
                if (ton != null)
                {
                    ton.SoLuongTon += soLuong[i];
                    _context.TonKhos.Update(ton);
                }
                else
                {
                    var tk = new TonKho
                    {
                        IdSach = idSach[i],
                        SoLuongTon = soLuong[i]
                    };
                    _context.TonKhos.Add(tk);
                }
            }

            phieu.TongTien = tongTien;
            _context.PhieuNhaps.Update(phieu);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var phieu = await _context.PhieuNhaps
                .Include(x => x.NhaCungCap)
                .Include(x => x.ChiTietPhieuNhaps)
                    .ThenInclude(x => x.Sach)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (phieu == null)
                return NotFound();

            return View(phieu);
        }
    }
}
