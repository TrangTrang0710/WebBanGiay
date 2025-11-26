using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class GioHang
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int SanPhamId { get; set; }

        [ForeignKey("SanPhamId")]
        public SanPham SanPham { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public string Size { get; set; } = string.Empty;
    }
}
