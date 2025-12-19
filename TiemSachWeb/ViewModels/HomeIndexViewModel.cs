using System.Collections.Generic;
using TiemSachWeb.Models;

namespace TiemSachWeb.ViewModels
{
    public class SachTheoTheLoaiVm
    {
        public string? TheLoai { get; set; }
        public List<Sach> Sachs { get; set; } = new List<Sach>();
    }

    public class HomeIndexViewModel
    {
        public List<Sach> SachMoiCapNhat { get; set; }= new List<Sach>();
        public List<SachTheoTheLoaiVm> SachTheoTheLoai { get; set; }= new List<SachTheoTheLoaiVm>();
    }
}
