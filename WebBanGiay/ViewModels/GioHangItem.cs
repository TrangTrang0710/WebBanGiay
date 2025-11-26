using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.ViewModels
{
    public class GioHangItem
    {
        public int MaSP { get; set; }

        public string TenSP { get; set; } = string.Empty;

        public decimal Gia { get; set; }

        [Range(1, int.MaxValue)]
        public int SoLuong { get; set; }
        public string Size { get; set; }= string.Empty;

        public string? HinhAnh { get; set; }

        public decimal ThanhTien  => Gia * SoLuong;
    }
}

