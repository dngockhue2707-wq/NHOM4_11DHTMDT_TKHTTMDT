using System.ComponentModel.DataAnnotations;
namespace TiemSachWeb.Models
{
    public class Sach
    {
        public int Id { get; set; }
        [Required]
        public string TenSach { get; set; } = null!;
        public string TacGia { get; set; } = null!;
        public string TheLoai { get; set; } = null!;
        public string MoTa { get; set; } = null!;
        public decimal? Gia { get; set; }
        public string LoaiSach { get; set; } = null!;
        public string AnhBia { get; set; } = null!;
        public DateTime? NgayTao { get; set; }
        public string? LinkEbook { get; set; }

        public ICollection<TonKho> TonKhos { get; set; } = new List<TonKho>();
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();
    }
}
