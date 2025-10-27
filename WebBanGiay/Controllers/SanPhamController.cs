using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;
        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // 🏠 Trang danh sách sản phẩm
        public IActionResult Index()
        {
            var dsSanPham = _context.SanPhams
                .Include(sp => sp.Loai)
                .Include(sp => sp.HangGiay)
                .ToList();
            return View(dsSanPham);
        }

        // 🔍 Trang chi tiết (HTML - fallback)
        public IActionResult Details(int id)
        {
            var sanPham = _context.SanPhams
                .Include(sp => sp.Loai)
                .Include(sp => sp.HangGiay)
                .FirstOrDefault(sp => sp.MaSP == id);

            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        // 🔍 Trả JSON cho modal
        [HttpGet]
        public IActionResult DetailsJson(int id)
        {
            var sp = _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .Where(s => s.MaSP == id)
                .Select(s => new
                {
                    s.MaSP,
                    s.TenSP,
                    s.MoTa,
                    s.HinhAnh,
                    s.Gia,
                    Loai = s.Loai.TenLoai,
                    Hang = s.HangGiay.TenHang
                })
                .FirstOrDefault();

            if (sp == null) return NotFound();
            return Json(sp);
        }
    }
}
