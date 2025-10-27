using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required, StringLength(100)]
        public string TenSP { get; set; }

        public decimal Gia { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        public string HinhAnh { get; set; }
        public int SoLuongTon { get; set; }


        // Khóa ngoại
        public int MaLoai { get; set; }
        [ForeignKey("MaLoai")]
        public Loai Loai { get; set; }

        public int MaHang { get; set; }
        [ForeignKey("MaHang")]
        public HangGiay HangGiay { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
