using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Areas.Admin.Models
{
    public class CreateDonHangViewModel
    {
        // 1. Thông tin khách hàng
        public string? UserId { get; set; } // Cho phép null (Khách vãng lai)

        [Display(Name = "Tên khách hàng")]
        public string? TenKhach { get; set; } // Nhập tay

        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string? DiaChi { get; set; }

        // 2. Thông tin đơn hàng
        public string? TrangThai { get; set; }
        public string? GhiChuAdmin { get; set; }
        public string? DonViVanChuyen { get; set; }
        public string? MaVanDon { get; set; }

        // 3. Danh sách sản phẩm (Hứng từ JavaScript)
        public List<int> SanPhamIds { get; set; } = new List<int>();
        public List<int> SoLuongs { get; set; } = new List<int>();
    }
}