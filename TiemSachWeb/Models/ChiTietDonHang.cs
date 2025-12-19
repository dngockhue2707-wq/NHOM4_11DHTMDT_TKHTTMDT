using System;

namespace TiemSachWeb.Models
{
    public class ChiTietDonHang
    {
        public int Id { get; set; }
        public int? IdDonHang { get; set; }
        public int? IdSach { get; set; }
        public int? SoLuong { get; set; }
        public decimal? Gia { get; set; }

        public DonHang? DonHang { get; set; }
        public Sach? Sach { get; set; }
    }
}
