using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic; // Cần thêm cái này để dùng List<>
using WebBanGiay.Models;
using WebBanGiay.ViewModels;

namespace WebBanGiay.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public SanPhamController(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ✅ Danh sách sản phẩm + tìm kiếm + filter
        public IActionResult Index(string q, string brand, string type)
        {
            var sanPhams = _db.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .AsQueryable();

            // Tìm kiếm theo tên sản phẩm
            if (!string.IsNullOrEmpty(q))
            {
                sanPhams = sanPhams.Where(s => s.TenSP.Contains(q));
            }

            // Lọc theo thương hiệu
            if (!string.IsNullOrEmpty(brand))
            {
                sanPhams = sanPhams.Where(s => s.HangGiay.TenHang == brand);
            }

            // Lọc theo loại
            if (!string.IsNullOrEmpty(type))
            {
                sanPhams = sanPhams.Where(s => s.Loai.TenLoai == type);
            }

            return View(sanPhams.ToList());
        }

        // ✅ Chi tiết sản phẩm (Đã gộp phần hiển thị đánh giá)
        public IActionResult Details(int id)
        {
            // 1. Lấy sản phẩm + Thương hiệu + Loại + Đánh giá + User đánh giá
            var sp = _db.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .Include(s => s.DanhGias)              // 🔥 Lấy danh sách đánh giá
                    .ThenInclude(dg => dg.User)        // 🔥 Lấy thông tin người đánh giá
                .FirstOrDefault(x => x.MaSP == id);

            if (sp == null)
                return NotFound();

            // 2. Lấy danh sách Size
            var sizes = _db.ProductSizes
                .Where(x => x.MaSP == id)
                .Select(x => new SizeItem
                {
                    Size = x.Size,
                    SoLuong = x.SoLuong
                })
                .ToList();

            // 3. Sắp xếp đánh giá mới nhất lên đầu (Xử lý null nếu chưa có đánh giá nào)
            var danhGiaList = sp.DanhGias?
                .OrderByDescending(dg => dg.NgayTao)
                .ToList() ?? new List<DanhGia>();

            // Gán vào ViewBag nếu View cần dùng riêng
            ViewBag.DanhGiaCongKhai = danhGiaList;

            // 4. Đưa dữ liệu vào ViewModel
            var vm = new SanPhamChiTietVM
            {
                SanPham = sp,
                Sizes = sizes,
                DanhGias = danhGiaList // 🔥 Truyền danh sách đánh giá sang View
            };

            return View(vm);
        }

        // ✅ Thêm sản phẩm vào giỏ (lưu vào CSDL)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> AddToCart(int id, string size, int qty = 1)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Bạn cần đăng nhập để thêm giỏ hàng!" });

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "Người dùng không tồn tại!" });

            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null)
                return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            var cartItem = await _db.GioHangs
                .FirstOrDefaultAsync(g => g.UserId == user.Id && g.SanPhamId == id && g.Size == size);

            if (cartItem != null)
            {
                cartItem.SoLuong += qty;
                _db.GioHangs.Update(cartItem);
            }
            else
            {
                var newCartItem = new GioHang
                {
                    UserId = user.Id,
                    SanPhamId = id,
                    Size = size,
                    SoLuong = qty
                };
                _db.GioHangs.Add(newCartItem);
            }

            await _db.SaveChangesAsync();

            var totalQty = await _db.GioHangs
                .Where(g => g.UserId == user.Id)
                .SumAsync(g => g.SoLuong);

            return Json(new { success = true, message = $"{sp.TenSP} (size {size}) đã được thêm vào giỏ!", tongSo = totalQty });
        }
    }
}