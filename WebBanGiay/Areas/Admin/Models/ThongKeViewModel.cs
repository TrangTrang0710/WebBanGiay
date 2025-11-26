using System;
using System.Collections.Generic;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Models
{
    public class ThongKeViewModel
    {
        // 1. Bộ lọc & Tài chính
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TongDoanhThu { get; set; }
        public decimal TongVon { get; set; }
        public decimal LoiNhuan { get; set; }

        // 2. Chỉ số Vận hành
        public int TongDonHang { get; set; }
        public int SoDonHuy { get; set; }
        public double TyLeHuyDon { get; set; }
        public decimal GiaTriTrungBinhDon { get; set; } // AOV
        public int TongSanPhamBan { get; set; } // <--- ĐÃ THÊM CÁI NÀY ĐỂ HẾT LỖI

        // 3. Chỉ số Kho bãi
        public int TongHangTonKho { get; set; }
        public decimal GiaTriTonKho { get; set; }

        // 4. Dữ liệu chi tiết & Biểu đồ
        public List<TopSanPhamVM> TopSanPham { get; set; } = new();
        public List<TopKhachHangVM> TopKhachHang { get; set; } = new();
        public List<SanPham> HangTonKhoLau { get; set; } = new(); // Hàng ế

        public List<string> ChartLabels { get; set; } = new();
        public List<decimal> ChartDoanhThu { get; set; } = new();
        public List<decimal> ChartLoiNhuan { get; set; } = new();
        public List<string> BrandLabels { get; set; } = new();
        public List<decimal> BrandRevenue { get; set; } = new();
    }

    public class TopSanPhamVM
    {
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public int SoLuong { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal LoiNhuan { get; set; }
       
    }

    public class TopKhachHangVM
    {
        public string TenKhach { get; set; }
        public string Email { get; set; }
        public int SoDonMua { get; set; }
        public decimal TongTienBoRa { get; set; }
    }
}