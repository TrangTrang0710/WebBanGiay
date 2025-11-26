using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; // Cần thiết cho ICollection và List

namespace WebBanGiay.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required, StringLength(100)]
        public string TenSP { get; set; }

        [Display(Name = "Giá bán")]
        public decimal Gia { get; set; }

        // Giữ lại trường này từ code hiện có của bạn (để tính lợi nhuận)
        [Display(Name = "Giá nhập (Vốn)")]
        public decimal GiaNhap { get; set; }

        [StringLength(int.MaxValue)]
        [Column(TypeName = "nvarchar(MAX)")]
        public string MoTa { get; set; }

        public string HinhAnh { get; set; }

        [Display(Name = "Số lượng tồn")]
        public int SoLuongTon { get; set; }

        // --- KHÓA NGOẠI ---
        public int MaLoai { get; set; }
        [ForeignKey("MaLoai")]
        public Loai Loai { get; set; }

        public int MaHang { get; set; }
        [ForeignKey("MaHang")]
        public HangGiay HangGiay { get; set; }

        // --- LIÊN KẾT BẢNG ---
        public ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }

        [NotMapped] // Thường SizeList dùng cho View/Logic, không tạo cột trong DB (nếu bạn lưu bảng riêng ProductSize)
        public List<int> SizeList { get; set; } = new List<int>();

        // 🔥 MỚI THÊM: Liên kết với bảng Đánh Giá
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }
}