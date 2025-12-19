using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminNguoiGiaoHangController : Controller
    {
        private readonly TiemSachContext _context;

        public AdminNguoiGiaoHangController(TiemSachContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? trangThai)
        {
            var q = _context.NguoiGiaoHangs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => (x.HoTen ?? "").Contains(search) || (x.SoDienThoai ?? "").Contains(search) || (x.BienSoXe ?? "").Contains(search));

            if (!string.IsNullOrWhiteSpace(trangThai))
                q = q.Where(x => x.TrangThai == trangThai);

            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var list = await q.OrderByDescending(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult TaoMoi()
        {
            return View(new NguoiGiaoHang { TrangThai = "Rảnh" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(NguoiGiaoHang model)
        {
            if (!ModelState.IsValid) return View(model);

            var phone = NormalizePhone(model.SoDienThoai);
            if (string.IsNullOrWhiteSpace(phone))
            {
                ModelState.AddModelError("SoDienThoai", "SĐT không hợp lệ.");
                return View(model);
            }

            var existPhone = await _context.NguoiGiaoHangs.AnyAsync(x => x.SoDienThoai == model.SoDienThoai);
            if (existPhone)
            {
                ModelState.AddModelError("SoDienThoai", "SĐT đã tồn tại.");
                return View(model);
            }

            _context.NguoiGiaoHangs.Add(model);
            await _context.SaveChangesAsync();

            var login = await BuildUniqueLogin(phone);
            var matKhau = GeneratePassword(8);

            var tk = new TaiKhoan
            {
                HoTen = model.HoTen,
                Email = login,
                MatKhau = matKhau,
                VaiTro = "Shipper",
                NgayTao = DateTime.Now,
                IsKhoa = false,
                IdNguoiGiaoHang = model.Id
            };

            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();

            TempData["Ok"] = $"Tạo shipper thành công | TK: {login} | MK: {matKhau}";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sua(int id)
        {
            var shipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == id);
            if (shipper == null) return NotFound();
            return View(shipper);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, NguoiGiaoHang model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var shipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == id);
            if (shipper == null) return NotFound();

            var phone = NormalizePhone(model.SoDienThoai);
            if (string.IsNullOrWhiteSpace(phone))
            {
                ModelState.AddModelError("SoDienThoai", "SĐT không hợp lệ.");
                return View(model);
            }

            var trungPhone = await _context.NguoiGiaoHangs.AnyAsync(x => x.Id != id && x.SoDienThoai == model.SoDienThoai);
            if (trungPhone)
            {
                ModelState.AddModelError("SoDienThoai", "SĐT đã tồn tại.");
                return View(model);
            }

            shipper.HoTen = model.HoTen;
            shipper.SoDienThoai = model.SoDienThoai;
            shipper.BienSoXe = model.BienSoXe;
            shipper.KhuVuc = model.KhuVuc;
            shipper.TrangThai = model.TrangThai;

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.IdNguoiGiaoHang == id && x.VaiTro == "Shipper");
            if (tk != null)
            {
                tk.HoTen = model.HoTen;
                tk.Email = await BuildUniqueLogin(phone, tk.Id);
            }

            await _context.SaveChangesAsync();
            TempData["Ok"] = "Cập nhật shipper thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var shipper = await _context.NguoiGiaoHangs.FirstOrDefaultAsync(x => x.Id == id);
            if (shipper == null) return NotFound();

            var dangGanDon = await _context.DonHangs.AnyAsync(x => x.IdNguoiGiaoHang == id && x.TrangThai != "Hoàn thành" && x.TrangThai != "Đã hủy");
            if (dangGanDon)
            {
                TempData["Err"] = "Không thể xóa: Shipper đang được gán cho đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.IdNguoiGiaoHang == id && x.VaiTro == "Shipper");
            if (tk != null) _context.TaiKhoans.Remove(tk);

            _context.NguoiGiaoHangs.Remove(shipper);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Đã xóa shipper.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetMatKhau(int id)
        {
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.IdNguoiGiaoHang == id && x.VaiTro == "Shipper");
            if (tk == null)
            {
                TempData["Err"] = "Không tìm thấy tài khoản shipper.";
                return RedirectToAction(nameof(Index));
            }

            var matKhau = GeneratePassword(8);
            tk.MatKhau = matKhau;

            await _context.SaveChangesAsync();
            TempData["Ok"] = $"Reset mật khẩu thành công | TK: {tk.Email} | MK mới: {matKhau}";
            return RedirectToAction(nameof(Index));
        }

        private static string NormalizePhone(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var t = s.Trim();
            t = t.Replace(" ", "").Replace(".", "").Replace("-", "");
            if (t.StartsWith("+84")) t = "0" + t.Substring(3);
            return t;
        }

        private async Task<string> BuildUniqueLogin(string phone, int? ignoreTaiKhoanId = null)
        {
            var login = phone;
            var i = 1;

            while (await _context.TaiKhoans.AnyAsync(x => x.Email == login && (ignoreTaiKhoanId == null || x.Id != ignoreTaiKhoanId.Value)))
            {
                i++;
                login = phone + i.ToString();
            }

            return login;
        }

        private static string GeneratePassword(int len)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
            var bytes = RandomNumberGenerator.GetBytes(len);
            var sb = new StringBuilder();
            for (int i = 0; i < len; i++) sb.Append(chars[bytes[i] % chars.Length]);
            return sb.ToString();
        }
    }
}
