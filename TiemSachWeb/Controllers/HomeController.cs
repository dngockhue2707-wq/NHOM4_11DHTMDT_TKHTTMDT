using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.ViewModels;

namespace TiemSachWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly TiemSachContext _context;

        public HomeController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sachMoi = await _context.Sachs
                .OrderByDescending(x => x.NgayTao)
                .Take(8)
                .ToListAsync();

            var sachTheoTheLoai = await _context.Sachs
                .GroupBy(x => x.TheLoai)
                .Select(g => new SachTheoTheLoaiVm
                {
                    TheLoai = g.Key,
                    Sachs = g.OrderByDescending(x => x.NgayTao).Take(12).ToList()
                })
                .ToListAsync();

            var vm = new HomeIndexViewModel
            {
                SachMoiCapNhat = sachMoi,
                SachTheoTheLoai = sachTheoTheLoai
            };

            return View(vm);
        }
    }
}
