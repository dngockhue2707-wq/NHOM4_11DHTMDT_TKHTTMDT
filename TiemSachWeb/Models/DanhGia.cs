using System;

namespace TiemSachWeb.Models
{
    public class DanhGia
    {
        public int Id { get; set; }
        public int? IdTaiKhoan { get; set; }
        public int? IdSach { get; set; }
        public int? SoSao { get; set; }
        public string? BinhLuan { get; set; }
        public DateTime? NgayDanhGia { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public Sach? Sach { get; set; }
    }
}
