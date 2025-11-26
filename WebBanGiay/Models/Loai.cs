using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Models
{
    public class Loai
    {
        [Key]
        public int MaLoai { get; set; }

        [Required, StringLength(50)]
        public string ?TenLoai { get; set; }

        public ICollection<SanPham> ?SanPhams { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
