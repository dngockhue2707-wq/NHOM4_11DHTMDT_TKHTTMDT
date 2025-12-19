namespace TiemSachWeb.Models
{
    public class GioHangChiTiet
    {
        public int Id { get; set; }
        public int? IdGioHang { get; set; }
        public int? IdSach { get; set; }
        public int? SoLuong { get; set; }

        public GioHang? GioHang { get; set; }
        public Sach? Sach { get; set; }
    }
}
