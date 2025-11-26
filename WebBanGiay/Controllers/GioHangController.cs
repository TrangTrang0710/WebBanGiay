using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebBanGiay.Models;
using WebBanGiay.ViewModels;
using System.Linq;
using System;

namespace WebBanGiay.Controllers
{
    [Authorize]
    public class GioHangController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public GioHangController(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // Tổng số lượng giỏ hàng cho badge
        [HttpGet]
        public async Task<JsonResult> TongSoLuong()
        {
            var userId = _userManager.GetUserId(User);
            var tongSo = await _db.GioHangs
              .Where(g => g.UserId == userId)
              .SumAsync(g => (int?)g.SoLuong) ?? 0;
            return Json(new { tongSo });
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public async Task<JsonResult> ThemVaoGioDb(int maSP, string size, int soLuong = 1)
        {
            var userId = _userManager.GetUserId(User);
            var sp = await _db.SanPhams.FindAsync(maSP);
            if (sp == null) return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            var item = await _db.GioHangs
              .FirstOrDefaultAsync(g => g.UserId == userId && g.SanPhamId == maSP && g.Size == size);

            if (item != null)
                item.SoLuong += soLuong;
            else
            {
                _db.GioHangs.Add(new GioHang
                {
                    UserId = userId,
                    SanPhamId = maSP,
                    Size = size,
                    SoLuong = soLuong
                });
            }

            await _db.SaveChangesAsync();

            var tongSo = await _db.GioHangs.Where(g => g.UserId == userId).SumAsync(g => g.SoLuong);
            return Json(new { success = true, message = $"{sp.TenSP} (size {size}) đã thêm vào giỏ!", tongSo });
        }

        // Trang giỏ hàng
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var gioHang = await _db.GioHangs
              .Include(g => g.SanPham)
              .Where(g => g.UserId == userId)
              .ToListAsync();

            var model = gioHang.Select(g => new GioHangItem
            {
                MaSP = g.SanPhamId,
                TenSP = g.SanPham.TenSP,
                HinhAnh = g.SanPham.HinhAnh,
                Gia = g.SanPham.Gia,
                Size = g.Size,
                SoLuong = g.SoLuong,
            }).ToList();

            return View(model);
        }

        [HttpPost]
        public async Task<JsonResult> CapNhatSoLuong(int maSP, string size, int delta)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _db.GioHangs
                .Include(g => g.SanPham)
                .FirstOrDefaultAsync(g => g.UserId == userId && g.SanPhamId == maSP && g.Size == size);

            if (item == null)
                return Json(new { success = false });

            item.SoLuong += delta;
            bool removed = false;

            if (item.SoLuong <= 0)
            {
                _db.GioHangs.Remove(item);
                removed = true;
            }
            else
            {
                _db.GioHangs.Update(item);
            }

            await _db.SaveChangesAsync();

            // Tổng cộng của toàn giỏ
            var total = await _db.GioHangs
                .Where(g => g.UserId == userId)
                .Include(g => g.SanPham)
                .SumAsync(g => g.SoLuong * g.SanPham.Gia);

            var tongSo = await _db.GioHangs
                .Where(g => g.UserId == userId)
                .SumAsync(g => g.SoLuong);

            if (removed)
            {
                return Json(new { success = true, removed = true, total, tongSo });
            }

            return Json(new
            {
                success = true,
                removed = false,
                quantity = item.SoLuong,
                subtotal = item.SoLuong * item.SanPham.Gia,
                total,
                tongSo
            });
        }

        // Xóa sản phẩm khỏi giỏ
        [HttpPost]
        public async Task<JsonResult> XoaKhoiGio(int maSP, string size)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _db.GioHangs
              .FirstOrDefaultAsync(g => g.UserId == userId && g.SanPhamId == maSP && g.Size == size);

            if (item != null)
            {
                _db.GioHangs.Remove(item);
                await _db.SaveChangesAsync();
            }

            var tongSo = await _db.GioHangs
              .Where(g => g.UserId == userId)
              .SumAsync(g => g.SoLuong);

            return Json(new { success = true, tongSo });
        }

        // Mua ngay
        public async Task<IActionResult> MuaNgay(int maSP, string size, int soLuong = 1)
        {
            var sp = await _db.SanPhams.FindAsync(maSP);
            if (sp == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Index", "Home");
            }

            if (soLuong <= 0) soLuong = 1;

            var model = new MuaNgayViewModel
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                Gia = sp.Gia,
                Size = size,
                HinhAnh = sp.HinhAnh,
                SoLuong = soLuong,
            };

            return View("~/Views/GioHang/MuaNgay.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> DatHangMuaNgay(MuaNgayViewModel model)
        {
            if (!ModelState.IsValid || model.SoLuong <= 0)
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin và số lượng hợp lệ!";
                return RedirectToAction("MuaNgay", new { maSP = model.MaSP, size = model.Size, soLuong = model.SoLuong });
            }

            var userId = _userManager.GetUserId(User);

            // 1. Tạo đơn hàng
            var donHang = new DonHang
            {
                UserId = userId,
                NgayDat = DateTime.Now,
                TongTien = model.Gia * model.SoLuong,
                TrangThai = DonHangStatus.ChoXuLy
            };

            _db.DonHangs.Add(donHang);
            await _db.SaveChangesAsync();

            // 2. Thêm chi tiết đơn hàng
            _db.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                MaDonHang = donHang.MaDonHang,
                MaSP = model.MaSP,
                SoLuong = model.SoLuong,
                DonGia = model.Gia
            });

            await _db.SaveChangesAsync();

            // 3. Xóa sản phẩm khỏi giỏ nếu có
            var cartItem = await _db.GioHangs
                .FirstOrDefaultAsync(g => g.UserId == userId && g.SanPhamId == model.MaSP && g.Size == model.Size);

            if (cartItem != null)
            {
                _db.GioHangs.Remove(cartItem);
                await _db.SaveChangesAsync();
            }

            var donHangReload = await _db.DonHangs
              .Include(d => d.ChiTietDonHangs)
              .ThenInclude(ct => ct.SanPham)
              .FirstOrDefaultAsync(d => d.MaDonHang == donHang.MaDonHang);

            TempData["Success"] = "Đặt hàng thành công!";
            return View("XacNhan", donHangReload);
        }

        // GET Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);
            var gioHang = await _db.GioHangs
              .Include(g => g.SanPham)
              .Where(g => g.UserId == userId)
              .ToListAsync();

            if (!gioHang.Any())
            {
                TempData["Msg"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            var model = new CheckoutViewModel
            {
                Items = gioHang.Select(g => new GioHangItem
                {
                    MaSP = g.SanPhamId,
                    TenSP = g.SanPham.TenSP,
                    HinhAnh = g.SanPham.HinhAnh,
                    Gia = g.SanPham.Gia,
                    Size = g.Size,
                    SoLuong = g.SoLuong,
                }).ToList()
            };

            return View(model);
        }

        // POST Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(model);
            }

            var userId = _userManager.GetUserId(User);

            // Lấy lại giỏ hàng từ DB để tránh client sửa giá/số lượng
            var gioHangDB = await _db.GioHangs
                .Include(g => g.SanPham)
                .Where(g => g.UserId == userId)
                .ToListAsync();

            if (!gioHangDB.Any())
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            var tongTien = gioHangDB.Sum(x => x.SoLuong * x.SanPham.Gia);

            var donHang = new DonHang
            {
                UserId = userId,
                NgayDat = DateTime.Now,
                TongTien = tongTien,
                TrangThai = DonHangStatus.ChoXuLy
            };

            _db.DonHangs.Add(donHang);
            await _db.SaveChangesAsync();

            foreach (var item in gioHangDB)
            {
                _db.ChiTietDonHangs.Add(new ChiTietDonHang
                {
                    MaDonHang = donHang.MaDonHang,
                    MaSP = item.SanPhamId,
                    SoLuong = item.SoLuong,
                    DonGia = item.SanPham.Gia
                });
            }

            await _db.SaveChangesAsync();

            _db.GioHangs.RemoveRange(gioHangDB);
            await _db.SaveChangesAsync();

            var donHangReload = await _db.DonHangs
              .Include(d => d.ChiTietDonHangs)
              .ThenInclude(ct => ct.SanPham)
              .FirstOrDefaultAsync(d => d.MaDonHang == donHang.MaDonHang);

            TempData["Success"] = "Đặt hàng thành công!";
            return View("XacNhan", donHangReload);
        }

        // Đơn hàng của tôi
        public async Task<IActionResult> DonHangCuaToi()
        {
            var userId = _userManager.GetUserId(User);

            var donHangs = await _db.DonHangs
              .Where(d => d.UserId == userId)
              .Include(d => d.ChiTietDonHangs)
              .ThenInclude(ct => ct.SanPham)
              .OrderByDescending(d => d.NgayDat)
              .ToListAsync();

            return View(donHangs);
        }

        // Chi tiết đơn hàng
        public async Task<IActionResult> ChiTietDonHang(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var donHang = await _db.DonHangs
              .Include(d => d.ChiTietDonHangs)
              .ThenInclude(ct => ct.SanPham)
              .FirstOrDefaultAsync(d => d.MaDonHang == id && d.UserId == userId);

            if (donHang == null) return NotFound();

            return View(donHang);
        }

        // Hủy đơn hàng
        [HttpPost]
        public async Task<IActionResult> HuyDon(int id)
        {
            var userId = _userManager.GetUserId(User);

            var don = await _db.DonHangs
              .FirstOrDefaultAsync(d => d.MaDonHang == id && d.UserId == userId);

            if (don == null)
                return NotFound();

            if (don.TrangThai == DonHangStatus.HoanThanh || don.TrangThai == DonHangStatus.DaHuy)
            {
                TempData["Error"] = "Đơn hàng này không thể hủy.";
                return RedirectToAction("DonHangCuaToi");
            }

            don.TrangThai = DonHangStatus.DaHuy;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Hủy đơn hàng thành công!";
            return RedirectToAction("DonHangCuaToi");
        }

        public IActionResult XacNhan() => View("~/Views/GioHang/XacNhan.cshtml");
    }
}
