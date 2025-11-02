using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers.Admin
{
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ThongKe
        public async Task<IActionResult> Index()
        {
            ViewBag.TongSanPham = await _context.SanPhams.CountAsync();
            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();
            ViewBag.TongNguoiDung = await _context.NguoiDungs.CountAsync();
            ViewBag.TongDoanhThu = await _context.DonHangs
                .Where(d => d.TrangThai == "Hoàn thành")
                .SumAsync(d => d.TongTien);

            // Top sản phẩm bán chạy
            var topSanPham = await _context.ChiTietDonHangs
                .Include(c => c.SanPham)
                .GroupBy(c => new { c.MaSP, c.SanPham.TenSP })
                .Select(g => new
                {
                    MaSP = g.Key.MaSP,
                    TenSP = g.Key.TenSP,
                    SoLuong = g.Sum(c => c.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(10)
                .ToListAsync();

            ViewBag.TopSanPham = topSanPham;

            // Doanh thu theo tháng
            var doanhThuTheoThang = await _context.DonHangs
                .Where(d => d.TrangThai == "Hoàn thành")
                .GroupBy(d => new { d.NgayDat.Year, d.NgayDat.Month })
                .Select(g => new
                {
                    Thang = $"{g.Key.Year}/{g.Key.Month:00}",
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderBy(x => x.Thang)
                .ToListAsync();

            ViewBag.DoanhThuTheoThang = doanhThuTheoThang;

            return View("~/Views/Admin/ThongKe/Index.cshtml");
        }
    }
}

