using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Areas.Admin.Models;
using WebBanGiay.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ThongKeController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Admin/ThongKe
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
        {
            // 1. CẤU HÌNH THỜI GIAN
            var start = fromDate?.Date ?? DateTime.Now.Date.AddDays(-30);
            var end = toDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Now.Date.AddDays(1).AddTicks(-1);

            var model = new ThongKeViewModel
            {
                FromDate = start,
                ToDate = end.Date
            };

            // 2. PHÂN TÍCH ĐƠN HÀNG (VẬN HÀNH)
            // Lấy tất cả đơn trong kỳ (Kể cả hủy)
            var allOrdersInPeriod = await _context.DonHangs
                .Where(d => d.NgayDat >= start && d.NgayDat <= end)
                .ToListAsync();

            model.TongDonHang = allOrdersInPeriod.Count;
            model.SoDonHuy = allOrdersInPeriod.Count(d => d.TrangThai == DonHangStatus.DaHuy);

            if (model.TongDonHang > 0)
                model.TyLeHuyDon = Math.Round((double)model.SoDonHuy / model.TongDonHang * 100, 1);

            // 3. PHÂN TÍCH TÀI CHÍNH (CHỈ TÍNH ĐƠN HOÀN THÀNH)
            // Lấy chi tiết đơn hàng hoàn thành để tính tiền và sản phẩm
            var orderDetails = await _context.ChiTietDonHangs
                .Include(ct => ct.DonHang)
                .Include(ct => ct.SanPham)
                .Where(ct => ct.DonHang.TrangThai == DonHangStatus.HoanThanh
                             && ct.DonHang.NgayDat >= start
                             && ct.DonHang.NgayDat <= end)
                .Select(ct => new {
                    Ngay = ct.DonHang.NgayDat.Date,
                    SoLuong = ct.SoLuong,
                    // Doanh thu = Giá bán lúc mua * Số lượng
                    DoanhThu = ct.SoLuong * ct.DonGia,
                    // Giá Vốn = Giá nhập hiện tại * Số lượng
                    Von = ct.SoLuong * ct.SanPham.GiaNhap
                })
                .ToListAsync();

            model.TongDoanhThu = orderDetails.Sum(x => x.DoanhThu);
            model.TongVon = orderDetails.Sum(x => x.Von);
            model.LoiNhuan = model.TongDoanhThu - model.TongVon;
            model.TongSanPhamBan = orderDetails.Sum(x => x.SoLuong); // Đã fix lỗi này

            // Tính AOV (Giá trị trung bình đơn)
            var soDonHoanThanh = allOrdersInPeriod.Count(d => d.TrangThai == DonHangStatus.HoanThanh);
            if (soDonHoanThanh > 0)
                model.GiaTriTrungBinhDon = model.TongDoanhThu / soDonHoanThanh;

            // 4. PHÂN TÍCH KHÁCH HÀNG VIP
            model.TopKhachHang = await _context.DonHangs
                .Include(d => d.User)
                .Where(d => d.TrangThai == DonHangStatus.HoanThanh) // Tính tích lũy trọn đời
                .GroupBy(d => new { d.UserId, d.User.UserName, d.User.Email })
                .Select(g => new TopKhachHangVM
                {
                    TenKhach = g.Key.UserName ?? "Khách vãng lai",
                    Email = g.Key.Email,
                    SoDonMua = g.Count(),
                    TongTienBoRa = g.Sum(x => x.TongTien)
                })
                .OrderByDescending(x => x.TongTienBoRa)
                .Take(5)
                .ToListAsync();

            // 5. PHÂN TÍCH KHO HÀNG (TỒN KHO & HÀNG Ế)
            var allSanPhams = await _context.SanPhams.ToListAsync();
            model.TongHangTonKho = allSanPhams.Sum(s => s.SoLuongTon);
            model.GiaTriTonKho = allSanPhams.Sum(s => s.SoLuongTon * s.GiaNhap);

            // Tìm hàng ế: Tồn kho > 0 nhưng không bán được trong kỳ này
            // Lấy danh sách ID sản phẩm đã bán trong kỳ
            var soldProductIds = await _context.ChiTietDonHangs
                .Where(ct => ct.DonHang.TrangThai == DonHangStatus.HoanThanh
                             && ct.DonHang.NgayDat >= start
                             && ct.DonHang.NgayDat <= end)
                .Select(ct => ct.MaSP)
                .Distinct()
                .ToListAsync();

            model.HangTonKhoLau = allSanPhams
                .Where(s => s.SoLuongTon > 0 && !soldProductIds.Contains(s.MaSP))
                .OrderByDescending(s => s.SoLuongTon)
                .Take(10)
                .ToList();

            // 6. TOP SẢN PHẨM HIỆU QUẢ (Lãi cao nhất)
            // Cần query lại một chút để group theo SP
            var topSpData = await _context.ChiTietDonHangs
                .Include(ct => ct.SanPham)
                .Where(ct => ct.DonHang.TrangThai == DonHangStatus.HoanThanh
                             && ct.DonHang.NgayDat >= start
                             && ct.DonHang.NgayDat <= end)
                .GroupBy(ct => new { ct.MaSP, ct.SanPham.TenSP, ct.SanPham.HinhAnh, ct.SanPham.GiaNhap })
                .Select(g => new TopSanPhamVM
                {
                    TenSP = g.Key.TenSP,
                    HinhAnh = g.Key.HinhAnh,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia),
                    // Lãi = Doanh thu - (Giá nhập * Tổng SL)
                    LoiNhuan = g.Sum(x => x.SoLuong * x.DonGia) - (g.Key.GiaNhap * g.Sum(x => x.SoLuong))
                })
                .OrderByDescending(x => x.LoiNhuan)
                .Take(5)
                .ToListAsync();

            model.TopSanPham = topSpData;

            // 7. DỮ LIỆU BIỂU ĐỒ (CHART)
            // Group dữ liệu OrderDetails theo ngày
            var dailyStats = orderDetails
                .GroupBy(x => x.Ngay)
                .Select(g => new {
                    Date = g.Key,
                    Revenue = g.Sum(x => x.DoanhThu),
                    Profit = g.Sum(x => x.DoanhThu - x.Von)
                })
                .ToList();

            // Vòng lặp để điền đủ các ngày (kể cả ngày không bán được gì)
            for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            {
                var stat = dailyStats.FirstOrDefault(s => s.Date == day);
                model.ChartLabels.Add(day.ToString("dd/MM"));
                model.ChartDoanhThu.Add(stat?.Revenue ?? 0);
                model.ChartLoiNhuan.Add(stat?.Profit ?? 0);
            }
            // 8. PHÂN TÍCH THEO HÃNG (MỚI)
            var brandStats = await _context.ChiTietDonHangs
                .Include(ct => ct.SanPham).ThenInclude(sp => sp.HangGiay)
                .Where(ct => ct.DonHang.TrangThai == DonHangStatus.HoanThanh
                             && ct.DonHang.NgayDat >= start && ct.DonHang.NgayDat <= end)
                .GroupBy(ct => ct.SanPham.HangGiay.TenHang)
                .Select(g => new {
                    Hang = g.Key,
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToListAsync();

            foreach (var item in brandStats)
            {
                model.BrandLabels.Add(item.Hang);
                model.BrandRevenue.Add(item.DoanhThu);
            }

            
            return View(model);
        }

        // ACTION XUẤT EXCEL (CSV)
        public async Task<IActionResult> ExportExcel(DateTime? fromDate, DateTime? toDate)
        {
            var start = fromDate ?? DateTime.Now.AddMonths(-1);
            var end = toDate ?? DateTime.Now;

            var donHangs = await _context.DonHangs
                .Include(d => d.User)
                .Where(d => d.TrangThai == DonHangStatus.HoanThanh && d.NgayDat >= start && d.NgayDat <= end)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Ngay,Ma Don,Khach Hang,Tong Tien"); // Header CSV

            foreach (var d in donHangs)
            {
                var khach = d.User?.UserName ?? "Vang lai";
                sb.AppendLine($"{d.NgayDat:dd/MM/yyyy},#{d.MaDonHang},{khach},{d.TongTien}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"BaoCao_{DateTime.Now:yyyyMMdd}.csv");
        }

    }
}