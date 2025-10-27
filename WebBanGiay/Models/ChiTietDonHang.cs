using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class ChiTietDonHang
    {
        [Key]
        public int MaCTDH { get; set; }

        public int MaDonHang { get; set; }
        [ForeignKey("MaDonHang")]
        public DonHang ?DonHang { get; set; }

        public int MaSP { get; set; }
        [ForeignKey("MaSP")]
        public SanPham ?SanPham { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        [NotMapped]
        public decimal ThanhTien => SoLuong * DonGia;
    }
}
