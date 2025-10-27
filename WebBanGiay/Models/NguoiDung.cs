using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(50)]
        public string MatKhau { get; set; }

        [StringLength(15)]
        public string DienThoai { get; set; }

        [StringLength(255)]
        public string DiaChi { get; set; }

        public bool LaAdmin { get; set; } = false;

        public ICollection<DonHang> DonHangs { get; set; }
    }
}
