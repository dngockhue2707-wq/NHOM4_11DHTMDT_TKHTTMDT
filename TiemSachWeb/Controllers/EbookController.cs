using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemSachWeb.Data;

namespace TiemSachWeb.Controllers
{
    public class EbookController : Controller
    {
        private readonly TiemSachContext _context;

        public EbookController(TiemSachContext context)
        {
            _context = context;
        }

        private int? LayUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        public async Task<IActionResult> Doc(int idSach)
        {
            var userId = LayUserId();
            if (!userId.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var daMua = await _context.ChiTietDonHangs
                .Include(x => x.DonHang)
                .Include(x => x.Sach)
                .AnyAsync(x =>
                    x.IdSach == idSach &&
                    x.DonHang != null &&
                    x.DonHang.IdTaiKhoan == userId.Value &&
                    x.DonHang.TrangThai == "Đã thanh toán" &&
                    x.Sach != null &&
                    x.Sach.LoaiSach == "EBOOK" &&
                    x.Sach.LinkEbook != null
                );

            if (!daMua)
                return Forbid();

            var sach = await _context.Sachs.FirstOrDefaultAsync(x => x.Id == idSach);
            if (sach == null || string.IsNullOrWhiteSpace(sach.LinkEbook))
                return NotFound();

            return Redirect(sach.LinkEbook);
        }
    }
}
