using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Areas.Admin.Models
{
    public class EditUserViewModel
    {
        public string Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Role { get; set; } // Quyền hiện tại

        // Mật khẩu mới (Để trống nếu không muốn đổi)
        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự")]
        public string? NewPassword { get; set; }

        public bool IsLocked { get; set; }
    }
}