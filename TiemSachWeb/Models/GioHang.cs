using System.Collections.Generic;

namespace TiemSachWeb.Models
{
    public class GioHang
    {
        public int Id { get; set; }
        public int? IdTaiKhoan { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new HashSet<GioHangChiTiet>();
    }
}
