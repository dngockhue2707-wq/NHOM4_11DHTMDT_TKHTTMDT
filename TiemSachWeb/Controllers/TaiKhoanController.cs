using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;
using TiemSachWeb.Models;

namespace TiemSachWeb.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TiemSachContext _context;

        public TaiKhoanController(TiemSachContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult DangNhap()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DangNhap(string email, string matKhau)
        {
            email = (email ?? "").Trim();
            matKhau = (matKhau ?? "").Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(x => x.Email == email && x.MatKhau == matKhau);

            if (user == null)
            {
                ViewBag.Loi = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            if (user.IsKhoa)
            {
                ViewBag.Loi = "Tài khoản đã bị khóa";
                return View();
            }

            var role = string.IsNullOrWhiteSpace(user.VaiTro) ? "User" : user.VaiTro.Trim();
            var name = !string.IsNullOrWhiteSpace(user.HoTen) ? user.HoTen : (user.Email ?? "");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Role, role)
            };

            if (role == "Shipper" && user.IdNguoiGiaoHang.HasValue)
            {
                claims.Add(new Claim("IdNguoiGiaoHang", user.IdNguoiGiaoHang.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", role);
            if (user.IdNguoiGiaoHang.HasValue)
                HttpContext.Session.SetInt32("IdNguoiGiaoHang", user.IdNguoiGiaoHang.Value);

            if (role == "Admin")
                return RedirectToAction("Index", "Admin");

            if (role == "Shipper")
                return RedirectToAction("Dashboard", "NguoiGiaoHang");

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(string hoTen, string email, string matKhau, string xacNhanMatKhau)
        {
            hoTen = (hoTen ?? "").Trim();
            email = (email ?? "").Trim();
            matKhau = (matKhau ?? "").Trim();
            xacNhanMatKhau = (xacNhanMatKhau ?? "").Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            if (matKhau != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp";
                return View();
            }

            var tonTai = await _context.TaiKhoans.AnyAsync(x => x.Email == email);
            if (tonTai)
            {
                ViewBag.Loi = "Email đã tồn tại";
                return View();
            }

            var tk = new TaiKhoan
            {
                HoTen = hoTen,
                Email = email,
                MatKhau = matKhau,
                VaiTro = "User",
                NgayTao = DateTime.Now
            };

            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();

            return RedirectToAction("DangNhap");
        }

        [HttpGet]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap");
        }

        [HttpGet]
        public IActionResult KhongDuQuyen()
        {
            return View();
        }
    }
}
