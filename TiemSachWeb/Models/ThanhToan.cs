using System;

namespace TiemSachWeb.Models
{
    public class ThanhToan
    {
        public int Id { get; set; }
        public int IdDonHang { get; set; }
        public string? PhuongThuc { get; set; }
        public decimal? SoTien { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public string? TrangThai { get; set; }

        public DonHang? DonHang { get; set; }
    }
}
