using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class DonHang
    {
        [Key]
        public int MaDonHang { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        public decimal TongTien { get; set; }

        public string TrangThai { get; set; } = DonHangStatus.ChoXuLy;

        // --- THÔNG TIN TÀI KHOẢN ---
        // Để string? (nullable) cho phép khách vãng lai (không đăng nhập) mua hàng
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

        // --- THÔNG TIN GIAO HÀNG (Snapshot) ---
        // Lưu cứng tên, sđt, địa chỉ tại thời điểm đặt (đề phòng User đổi địa chỉ sau này)
        [Display(Name = "Tên người nhận")]
        public string? TenNguoiNhan { get; set; }

        [Display(Name = "SĐT người nhận")]
        public string? SDTNguoiNhan { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string? DiaChiNguoiNhan { get; set; }

        // --- VẬN CHUYỂN & THANH TOÁN ---
        public string? GhiChuAdmin { get; set; }
        public string? MaVanDon { get; set; }
        public string? DonViVanChuyen { get; set; }
        public string PaymentMethod { get; set; } = "Thanh toán khi nhận hàng";

        // --- LIÊN KẾT BẢNG ---
        public ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }

        // 🔥 MỚI THÊM: Liên kết đánh giá để biết đơn hàng này đã đánh giá chưa
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }

    public static class DonHangStatus
    {
        public const string ChoXuLy = "Chờ xử lý";
        public const string DangXuLy = "Đang xử lý";
        public const string DangGiao = "Đang giao";
        public const string HoanThanh = "Hoàn thành";
        public const string DaHuy = "Đã hủy";
    }
}