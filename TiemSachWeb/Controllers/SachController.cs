using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    public class SachController : Controller
    {
        private readonly TiemSachContext _context;

        public SachController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? theLoai, string? sort, int page = 1, int pageSize = 12)
        {
            var query = _context.Sachs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => EF.Functions.Like(x.TenSach, $"%{search}%"));
            }

            if (!string.IsNullOrWhiteSpace(theLoai))
            {
                theLoai = theLoai.Trim();
                query = query.Where(x => x.TheLoai == theLoai);
            }

            query = sort switch
            {
                "price_asc" => query.OrderBy(x => x.Gia ?? 0),
                "price_desc" => query.OrderByDescending(x => x.Gia ?? 0),
                "name_asc" => query.OrderBy(x => x.TenSach),
                "name_desc" => query.OrderByDescending(x => x.TenSach),
                _ => query.OrderByDescending(x => x.NgayTao)
            };

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 12;

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var theLoaiList = await _context.Sachs
                .AsNoTracking()
                .Where(x => x.TheLoai != null && x.TheLoai != "")
                .Select(x => x.TheLoai!)
                .Distinct()
                .ToListAsync();

            ViewBag.TheLoaiList = theLoaiList;
            ViewBag.Search = search;
            ViewBag.TheLoai = theLoai;
            ViewBag.Sort = sort;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = totalPages;

            return View(data);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var sach = await _context.Sachs
                .Include(x => x.DanhGias)
                .ThenInclude(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sach == null) return NotFound();

            var danhGias = sach.DanhGias?.ToList() ?? new List<DanhGia>();
            int soDanhGia = danhGias.Count;
            double diemTrungBinh = soDanhGia > 0 ? (danhGias.Average(x => (double?)x.SoSao) ?? 0) : 0;

            int soLuongDaBan = await _context.ChiTietDonHangs
                .Where(x => x.IdSach == id)
                .SumAsync(x => (int?)x.SoLuong) ?? 0;

            ViewBag.SoDanhGia = soDanhGia;
            ViewBag.DiemTrungBinh = diemTrungBinh;
            ViewBag.SoLuongDaBan = soLuongDaBan;

            return View(sach);
        }
    }
}
