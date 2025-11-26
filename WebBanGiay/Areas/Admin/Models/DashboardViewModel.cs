using System.Collections.Generic;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        // 1. Số liệu "Nóng" trong ngày (Real-time)
        public int DonChoXuLy { get; set; }        // Số đơn cần duyệt gấp
        public decimal DoanhThuHomNay { get; set; } // Tiền về hôm nay
        public int DonHangHomNay { get; set; }      // Số đơn hôm nay
        public int KhachMoiHomNay { get; set; }     // User đăng ký mới hôm nay

        // 2. Danh sách cần xử lý (Actionable Items)
        public List<DonHang> DonHangMoiNhat { get; set; } = new List<DonHang>();
        public List<SanPham> SanPhamSapHetHang { get; set; } = new List<SanPham>(); // Cảnh báo tồn kho

        // 3. Biểu đồ nhỏ: Xu hướng 7 ngày gần nhất (Để nắm nhịp độ ngắn hạn)
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartValues { get; set; } = new List<decimal>();
    }
}