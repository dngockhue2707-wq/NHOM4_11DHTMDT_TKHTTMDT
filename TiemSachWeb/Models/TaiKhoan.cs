namespace TiemSachWeb.Models
{
    public class TaiKhoan
    {
        public int Id { get; set; }
        public string? HoTen { get; set; }
        public string? Email { get; set; }
        public string? MatKhau { get; set; }
        public string? VaiTro { get; set; }
        public DateTime? NgayTao { get; set; }
        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public GioHang? GioHang { get; set; }
        public bool IsKhoa { get; set; }
        public int? IdNguoiGiaoHang { get; set; }
        public NguoiGiaoHang? NguoiGiaoHang { get; set; }
    }
}
