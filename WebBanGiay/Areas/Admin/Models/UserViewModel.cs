using System;

namespace WebBanGiay.Areas.Admin.Models
{
    public class UserViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }    // Hiển thị quyền (Admin/Khách)
        public bool IsLocked { get; set; }  // Hiển thị trạng thái khóa
        public int TotalOrders { get; set; }
    }
}