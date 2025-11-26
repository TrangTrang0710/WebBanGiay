using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Areas.Admin.Models;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();
            var today = DateTime.Now.Date; // 00:00 hôm nay

            // 1. KPI HÔM NAY
            // Đơn chờ xử lý (Bao gồm cả trạng thái "Mới" nếu có)
            model.DonChoXuLy = await _context.DonHangs
                .CountAsync(d => d.TrangThai == DonHangStatus.ChoXuLy || d.TrangThai == "Mới");

            // Doanh thu hôm nay (Chỉ tính đơn Hoàn thành)
            model.DoanhThuHomNay = await _context.DonHangs
                .Where(d => d.NgayDat >= today && d.TrangThai == DonHangStatus.HoanThanh)
                .SumAsync(d => d.TongTien);

            // Tổng đơn hôm nay (Bất kể trạng thái)
            model.DonHangHomNay = await _context.DonHangs
                .CountAsync(d => d.NgayDat >= today);

            // Khách mới (Tạm thời đếm tổng nếu User chưa có cột NgayTao, 
            // nếu bạn đã mở rộng IdentityUser thì lọc theo NgayTao >= today)
            model.KhachMoiHomNay = await _userManager.Users.CountAsync();

            // 2. DANH SÁCH ĐƠN HÀNG CẦN XỬ LÝ (Lấy 10 đơn mới nhất)
            model.DonHangMoiNhat = await _context.DonHangs
                .Include(d => d.User)
                .OrderByDescending(d => d.NgayDat)
                .Take(8)
                .ToListAsync();

            // 3. CẢNH BÁO TỒN KHO (Dưới 10 sản phẩm)
            model.SanPhamSapHetHang = await _context.SanPhams
                .Where(s => s.SoLuongTon <= 10)
                .OrderBy(s => s.SoLuongTon) // Ưu tiên hiển thị cái sắp hết nhất
                .Take(5)
                .ToListAsync();

            // 4. BIỂU ĐỒ MINI (7 NGÀY GẦN NHẤT)
            // Logic: Lấy doanh thu 7 ngày qua để Admin thấy xu hướng ngắn hạn
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var revenue = await _context.DonHangs
                    .Where(d => d.NgayDat.Date == date && d.TrangThai == DonHangStatus.HoanThanh)
                    .SumAsync(d => d.TongTien);

                model.ChartLabels.Add(date.ToString("dd/MM"));
                model.ChartValues.Add(revenue);
            }
            // Thống kê phương thức thanh toán
            var paymentStats = await _context.DonHangs
                .Where(d => d.NgayDat >= today)
                .GroupBy(d => d.PaymentMethod)
                .Select(g => new { Method = g.Key, Count = g.Count() })
                .ToListAsync();

            // Gán vào ViewBag hoặc Model để hiển thị
            ViewBag.PaymentStats = paymentStats;
            return View(model);
        }
    }
}