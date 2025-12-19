using System;

namespace TiemSachWeb.Models
{
    public class LichSuDonHang
    {
        public int Id { get; set; }
        public int? IdDonHang { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public DonHang? DonHang { get; set; }
    }
}
