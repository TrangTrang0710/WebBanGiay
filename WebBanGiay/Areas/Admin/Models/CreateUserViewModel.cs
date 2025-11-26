using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Areas.Admin.Models
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        public string Password { get; set; }

        public string PhoneNumber { get; set; }

        [Required]
        public string Role { get; set; } = "Customer"; // Mặc định là Khách hàng
    }
}