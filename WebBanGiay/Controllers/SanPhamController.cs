using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;
using WebBanGiay.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace WebBanGiay.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;
        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Danh sách sản phẩm
        public IActionResult Index()
        {
            var sanPhams = _context.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .ToList();

            return View(sanPhams);
        }

        // ✅ Chi tiết sản phẩm
        public IActionResult ChiTiet(int id)
        {
            var sp = _context.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .FirstOrDefault(s => s.MaSP == id);

            if (sp == null)
                return NotFound();

            return View(sp);
        }

        // ✅ Thêm sản phẩm vào giỏ
        [HttpPost]
        public IActionResult AddToCart(int id, int qty = 1, string size = "38")
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return NotFound();

            var cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();

            for (int i = 0; i < qty; i++)
                cart.Add(id);

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            TempData["msg"] = $"{sp.TenSP} đã được thêm vào giỏ hàng.";
            return RedirectToAction("ChiTiet", new { id });
        }
    }
}
