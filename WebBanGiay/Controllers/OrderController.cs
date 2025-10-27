using Microsoft.AspNetCore.Mvc;
using WebBanGiay.Models;
using WebBanGiay.Helpers;
namespace WebBanGiay.Controllers
{
    public class GioHangController : Controller
    {
        private readonly AppDbContext _context;

        public GioHangController(AppDbContext context)
        {
            _context = context;
        }

        // 🛒 Lưu giỏ hàng trong Session
        private List<GioHangItem> LayGioHang()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<GioHangItem>>("GioHang");
            if (cart == null)
            {
                cart = new List<GioHangItem>();
                HttpContext.Session.SetObjectAsJson("GioHang", cart);
            }
            return cart;
        }

        // ➕ Thêm sản phẩm vào giỏ
        [HttpPost]
        public IActionResult ThemVaoGio(int maSP, int soLuong)
        {
            var sp = _context.SanPhams.Find(maSP);
            if (sp == null)
                return Json(new { success = false });

            var gio = LayGioHang();
            var item = gio.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null)
            {
                gio.Add(new GioHangItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    Gia = sp.Gia,
                    SoLuong = soLuong,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                item.SoLuong += soLuong;
            }

            HttpContext.Session.SetObjectAsJson("GioHang", gio);
            return Json(new { success = true, tongSo = gio.Sum(x => x.SoLuong) });
        }

        // 🧾 Xem giỏ hàng
        public IActionResult Index()
        {
            var gio = LayGioHang();
            return View(gio);
        }
    }

    // 🧩 Class item trong giỏ
    public class GioHangItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string HinhAnh { get; set; }
    }
}
