namespace WebBanGiay.ViewModels
{
    public class ThongKeViewModel
    {
        // Tổng quan
        public int TongSanPham { get; set; }
        public int TongDonHang { get; set; }
        public int TongNguoiDung { get; set; }
        public decimal TongDoanhThu { get; set; }

        // So sánh theo ngày
        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuHomQua { get; set; }
        public decimal ChenhLechDoanhThuNgay { get; set; }
        public double PhanTramChenhLechDoanhThuNgay { get; set; }

        public int DonHangHomNay { get; set; }
        public int DonHangHomQua { get; set; }
        public int ChenhLechDonHangNgay { get; set; }
        public double PhanTramChenhLechDonHangNgay { get; set; }

        // So sánh theo tháng
        public decimal DoanhThuThangNay { get; set; }
        public decimal DoanhThuThangTruoc { get; set; }
        public decimal ChenhLechDoanhThuThang { get; set; }
        public double PhanTramChenhLechDoanhThuThang { get; set; }

        public int DonHangThangNay { get; set; }
        public int DonHangThangTruoc { get; set; }
        public int ChenhLechDonHangThang { get; set; }
        public double PhanTramChenhLechDonHangThang { get; set; }

        // Top sản phẩm
        public List<TopSanPhamViewModel> TopSanPham { get; set; } = new();

        // Doanh thu theo tháng
        public List<DoanhThuTheoThangViewModel> DoanhThuTheoThang { get; set; } = new();
    }

    public class TopSanPhamViewModel
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public string HinhAnh { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class DoanhThuTheoThangViewModel
    {
        public string Thang { get; set; } = string.Empty;
        public decimal DoanhThu { get; set; }
    }

    public class ChartDataViewModel
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> DoanhThu { get; set; } = new();
        public List<int> DonHang { get; set; } = new();
    }
}

