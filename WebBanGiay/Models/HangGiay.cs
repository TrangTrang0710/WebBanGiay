using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Models
{
    public class HangGiay
    {
        [Key]
        public int MaHang { get; set; }

        [Required, StringLength(50)]
        public string ?TenHang { get; set; }

        public string ?QuocGia { get; set; }

        public ICollection<SanPham> ?SanPhams { get; set; }
        public string? Logo { get; set; } // Thêm logo
        public bool IsActive { get; set; } = true; // Trạng thái hoạt động
    }
}
