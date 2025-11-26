using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.ViewModels
{
    public class CheckoutViewModel
    {
        [Required, StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string DienThoai { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string DiaChi { get; set; } = string.Empty;

        public List<GioHangItem> Items { get; set; } = new();

        public decimal TongTien => Items.Sum(x => x.ThanhTien);

        // Phương thức thanh toán – mặc định COD
        public string PhuongThucThanhToan { get; set; } = "COD";
    }
}

