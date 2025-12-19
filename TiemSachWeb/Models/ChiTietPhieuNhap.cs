namespace TiemSachWeb.Models
{
    public class ChiTietPhieuNhap
    {
        public int Id { get; set; }
        public int? IdPhieuNhap { get; set; }
        public int? IdSach { get; set; }
        public int? SoLuong { get; set; }
        public decimal? DonGia { get; set; }

        public PhieuNhap? PhieuNhap { get; set; }
        public Sach? Sach { get; set; }
    }
}
