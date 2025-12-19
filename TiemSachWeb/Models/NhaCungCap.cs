using System.Collections.Generic;

namespace TiemSachWeb.Models
{
    public class NhaCungCap
    {
        public int Id { get; set; }
        public string? TenNCC { get; set; }
        public string? DiaChi { get; set; }
        public string? SDT { get; set; }

        public ICollection<PhieuNhap> PhieuNhaps { get; set; } = new HashSet<PhieuNhap>();
    }
}
