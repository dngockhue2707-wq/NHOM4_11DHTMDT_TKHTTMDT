using System;
using System.Collections.Generic;

namespace TiemSachWeb.Models
{
    public class PhieuNhap
    {
        public int Id { get; set; }
        public int? IdNhaCungCap { get; set; }
        public DateTime? NgayNhap { get; set; }
        public decimal? TongTien { get; set; }

        public NhaCungCap? NhaCungCap { get; set; }
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new HashSet<ChiTietPhieuNhap>();
    }
}
