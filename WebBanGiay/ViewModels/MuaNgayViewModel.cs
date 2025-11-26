using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.ViewModels
{
    public class MuaNgayViewModel
    {
        // Thông tin sản phẩm
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public string HinhAnh { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public string Size { get; set; } = string.Empty;

        // Thông tin người nhận
        [Required, StringLength(100)]
        public string TenNguoiNhan { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string SDT { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string DiaChi { get; set; } = string.Empty;

        // Số lượng & tổng tiền
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; } = 1;

        public decimal ThanhTien => SoLuong * Gia;

       
    }
}
