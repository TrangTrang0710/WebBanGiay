using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db)
        {
            _db = db;
        }
        // Hiển thị danh sách đánh giá theo sản phẩm
        public async Task<IActionResult> DanhGiaSanPham(int maSP)
        {
            var danhGias = await _db.DanhGias
                .Where(dg => dg.MaSP == maSP)
                .Include(dg => dg.User) // thông tin user đánh giá
                .Include(dg => dg.DonHang) // thông tin đơn hàng nếu cần
                .ToListAsync();

            return View(danhGias);
        }
        public async Task<IActionResult> Details(int id)
        {
            // Lấy thông tin đơn hàng
            var donHang = await _db.DonHangs
                .FirstOrDefaultAsync(dh => dh.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            // Lấy chi tiết sản phẩm trong đơn
            donHang.ChiTietDonHangs = await _db.ChiTietDonHangs
                .Where(ct => ct.MaDonHang == id)
                .Include(ct => ct.SanPham)
                .ToListAsync();

            // Lấy đánh giá của khách hàng cho đơn này
            donHang.DanhGias = await _db.DanhGias
                .Where(dg => dg.MaDonHang == id)
                .Include(dg => dg.User)
                .ToListAsync();

            return View("~/Areas/Admin/Views/DonHang/Details.cshtml", donHang);
        }
        // POST: Admin trả lời đánh giá
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraLoiDanhGia(int maDanhGia, string traLoi)
        {
            var dg = await _db.DanhGias.FindAsync(maDanhGia);
            if (dg == null) return NotFound();

            dg.TraLoiAdmin = traLoi;
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", new { id = dg.MaDonHang });
        }
        // GET: Admin hoặc Admin/Dashboard
        public IActionResult Dashboard()
        {
            ViewData["Title"] = "Dashboard - Quản trị";
            return View("~/Views/Admin/Dashboard.cshtml");
        }

        // GET: Admin/Index (fallback)
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }
    }
}