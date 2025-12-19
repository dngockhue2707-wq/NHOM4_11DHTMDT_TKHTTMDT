namespace TiemSachWeb.Models
{
    public class TonKho
    {
        public int Id { get; set; }
        public int IdSach { get; set; }
        public int SoLuongTon { get; set; }

        public Sach? Sach { get; set; }
    }
}
