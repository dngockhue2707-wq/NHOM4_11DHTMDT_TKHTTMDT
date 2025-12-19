namespace TiemSachWeb.Models
{
    public class DonHang
    {
        public int Id { get; set; }
        public int? IdTaiKhoan { get; set; }
        public int? IdNguoiGiaoHang { get; set; }
        public DateTime? NgayDat { get; set; }
        public decimal? TongTien { get; set; }
        public string? TrangThai { get; set; }
        public string? DiaChiGiao { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public string? GhiChu { get; set; }
        public TaiKhoan? TaiKhoan { get; set; }
        public NguoiGiaoHang? NguoiGiaoHang { get; set; }
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }= new List<ChiTietDonHang>();
        public ICollection<LichSuDonHang> LichSuDonHangs { get; set; } = new List<LichSuDonHang>();
        public ThanhToan? ThanhToan { get; set; }
    }
}
