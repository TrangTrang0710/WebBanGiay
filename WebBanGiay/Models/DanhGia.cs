using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class DanhGia
    {
        [Key]
        public int Id { get; set; }
        public int MaDonHang { get; set; }
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public virtual IdentityUser User { get; set; }  // <-- thêm dòng này
        public int MaSP { get; set; }
        [Range(1, 5)]
        public int Sao { get; set; }
        [MaxLength(1000)]
        public string NoiDung { get; set; } = string.Empty;
        public string TraLoiAdmin { get; set; } // Admin trả lời
        public DateTime NgayTao { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham SanPham { get; set; }
        [ForeignKey("MaDonHang")]
        public virtual DonHang DonHang { get; set; }
    }
}