using System.Collections.Generic;

namespace TiemSachWeb.Models
{
    public class NguoiGiaoHang
    {
        public int Id { get; set; }
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? BienSoXe { get; set; }
        public string? KhuVuc { get; set; }
        public string? TrangThai { get; set; }

        public ICollection<DonHang> DonHangs { get; set; } = new HashSet<DonHang>();
        
    }
}
