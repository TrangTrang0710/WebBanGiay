using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    [Table("DonHangLogs")] // Đặt tên bảng rõ ràng trong DB
    public class DonHangLog
    {
        [Key]
        public int Id { get; set; }

        // Khóa ngoại liên kết với bảng DonHang
        public int MaDonHang { get; set; }

        [ForeignKey("MaDonHang")]
        public virtual DonHang DonHang { get; set; } // <--- THÊM DÒNG NÀY

        public string NoiDung { get; set; } // Ví dụ: "Đã đổi trạng thái sang Đang giao"

        public string? NguoiThucHien { get; set; } // Admin A, hoặc Khách B

        public DateTime ThoiGian { get; set; } = DateTime.Now;
    }
}