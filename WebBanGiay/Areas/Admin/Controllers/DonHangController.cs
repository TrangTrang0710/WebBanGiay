using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;
using WebBanGiay.Areas.Admin.Models; // 🔥 Quan trọng: Để nhận diện class CreateDonHangViewModel của bạn
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonHangController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DonHangController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================================
        // 1. DANH SÁCH ĐƠN HÀNG (CÓ BỘ LỌC)
        // ==========================================
        public async Task<IActionResult> Index(string search, string trangThai, DateTime? from, DateTime? to)
        {
            var query = _context.DonHangs
                .Include(d => d.User)
                .Include(d => d.ChiTietDonHangs)
                .OrderByDescending(d => d.NgayDat)
                .AsQueryable();

            // Lọc theo từ khóa
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(d =>
                    d.MaDonHang.ToString().Contains(search) ||
                    (d.User != null && d.User.Email.ToLower().Contains(search)) ||
                    (d.TenNguoiNhan != null && d.TenNguoiNhan.ToLower().Contains(search))
                );
            }

            // Lọc theo trạng thái
            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(d => d.TrangThai == trangThai);
            }

            // Lọc theo ngày
            if (from.HasValue) query = query.Where(d => d.NgayDat >= from.Value.Date);
            if (to.HasValue)
            {
                var toDate = to.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(d => d.NgayDat <= toDate);
            }

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentStatus = trangThai;
            ViewBag.FromDate = from?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to?.ToString("yyyy-MM-dd");
            ViewBag.TrangThaiList = GetTrangThaiList();

            return View(await query.ToListAsync());
        }

        // ==========================================
        // 2. CHI TIẾT ĐƠN HÀNG
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donHang = await _context.DonHangs
                .Include(d => d.User)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(c => c.SanPham)
                .Include(x => x.DanhGias)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);

            if (donHang == null) return NotFound();

            // Load Logs nếu có bảng
            if (_context.DonHangLogs != null)
            {
                ViewBag.Logs = await _context.DonHangLogs
                    .Where(l => l.MaDonHang == id)
                    .OrderByDescending(l => l.ThoiGian)
                    .ToListAsync();
            }

            // List sản phẩm để thêm vào đơn (sửa đơn)
            ViewBag.SanPhamList = await _context.SanPhams
                .Where(s => s.SoLuongTon > 0)
                .Select(s => new { s.MaSP, s.TenSP, s.Gia })
                .ToListAsync();

            if (!string.IsNullOrEmpty(donHang.UserId))
            {
                var user = await _userManager.FindByIdAsync(donHang.UserId);
                ViewBag.UserEmail = user?.Email ?? "Khách vãng lai";
            }

            return View(donHang);
        }

        // POST: Admin trả lời đánh giá
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraLoiDanhGia(int maDanhGia, string traLoi)
        {
            var dg = await _context.DanhGias.FindAsync(maDanhGia);
            if (dg == null) return NotFound();

            dg.TraLoiAdmin = traLoi;
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = dg.MaDonHang });
        }

        // ==========================================
        // 3. CẬP NHẬT TRẠNG THÁI
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string trangThai)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            var oldStatus = donHang.TrangThai;
            donHang.TrangThai = trangThai;

            await LogHistory(id, $"Đổi trạng thái: {oldStatus} -> {trangThai}");
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. LƯU GHI CHÚ & VẬN CHUYỂN
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveNote(int id, string ghiChuAdmin, string maVanDon, string donViVanChuyen)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            donHang.GhiChuAdmin = ghiChuAdmin;
            donHang.MaVanDon = maVanDon;
            donHang.DonViVanChuyen = donViVanChuyen;

            await LogHistory(id, $"Cập nhật vận chuyển: {donViVanChuyen} - Mã: {maVanDon}");
            await _context.SaveChangesAsync();

            TempData["Message"] = "Lưu thông tin vận chuyển thành công.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ==========================================
        // 5. THÊM / XÓA SẢN PHẨM (SỬA ĐƠN)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddProduct(int maDonHang, int maSanPham, int soLuong)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == maDonHang);
            var sanPham = await _context.SanPhams.FindAsync(maSanPham);

            if (donHang == null || sanPham == null) return NotFound();

            var chiTiet = donHang.ChiTietDonHangs.FirstOrDefault(c => c.MaSP == maSanPham);
            if (chiTiet != null) chiTiet.SoLuong += soLuong;
            else
            {
                _context.ChiTietDonHangs.Add(new ChiTietDonHang
                {
                    MaDonHang = maDonHang,
                    MaSP = maSanPham,
                    SoLuong = soLuong,
                    DonGia = sanPham.Gia
                });
            }

            sanPham.SoLuongTon -= soLuong; // Trừ kho
            await _context.SaveChangesAsync();
            await RecalculateTotal(maDonHang);
            await LogHistory(maDonHang, $"Thêm SP: {sanPham.TenSP} (SL: {soLuong})");

            TempData["Message"] = "Đã thêm sản phẩm.";
            return RedirectToAction(nameof(Details), new { id = maDonHang });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveProduct(int maDonHang, int maSanPham)
        {
            var chiTiet = await _context.ChiTietDonHangs
                .FirstOrDefaultAsync(c => c.MaDonHang == maDonHang && c.MaSP == maSanPham);
            if (chiTiet == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(maSanPham);
            if (sanPham != null) sanPham.SoLuongTon += chiTiet.SoLuong; // Trả kho

            _context.ChiTietDonHangs.Remove(chiTiet);
            await _context.SaveChangesAsync();
            await RecalculateTotal(maDonHang);
            await LogHistory(maDonHang, $"Xóa SP ID: {maSanPham} khỏi đơn");

            TempData["Message"] = "Đã xóa sản phẩm.";
            return RedirectToAction(nameof(Details), new { id = maDonHang });
        }

        // ==========================================
        // 6. XEM HÓA ĐƠN (INVOICE)
        // ==========================================
        public async Task<IActionResult> Invoice(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.User)
                .Include(d => d.ChiTietDonHangs).ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // ==========================================
        // 7. CHỈNH SỬA THÔNG TIN ĐƠN (Get/Post)
        // ==========================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            var users = await _userManager.Users.ToListAsync();
            ViewBag.UserList = users.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = $"{u.UserName} ({u.Email})",
                Selected = u.Id == donHang.UserId
            }).ToList();
            ViewBag.TrangThaiList = GetTrangThaiList();

            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonHang donHang)
        {
            if (id != donHang.MaDonHang) return NotFound();

            // Bỏ qua validate các trường quan hệ
            ModelState.Remove("User");
            ModelState.Remove("ChiTietDonHangs");

            if (ModelState.IsValid)
            {
                var existingOrder = await _context.DonHangs.FindAsync(id);
                if (existingOrder == null) return NotFound();

                var oldStatus = existingOrder.TrangThai;

                // Update fields
                existingOrder.UserId = donHang.UserId;
                existingOrder.TrangThai = donHang.TrangThai;
                existingOrder.GhiChuAdmin = donHang.GhiChuAdmin;
                existingOrder.DonViVanChuyen = donHang.DonViVanChuyen;
                existingOrder.MaVanDon = donHang.MaVanDon;

                await LogHistory(id, oldStatus != donHang.TrangThai
                    ? $"Sửa trạng thái: {oldStatus} -> {donHang.TrangThai}"
                    : "Cập nhật thông tin chung");

                _context.Update(existingOrder);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }

            var users = await _userManager.Users.ToListAsync();
            ViewBag.UserList = users.Select(u => new SelectListItem { Value = u.Id, Text = u.UserName }).ToList();
            ViewBag.TrangThaiList = GetTrangThaiList();
            return View(donHang);
        }

        // ==========================================
        // 8. TẠO ĐƠN HÀNG MỚI (POS)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var users = await _userManager.Users.ToListAsync();

            ViewBag.UserList = users.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = $"{u.UserName} ({u.Email})"
            }).ToList();

            ViewBag.UserDetails = users.Select(u => new
            {
                Id = u.Id,
                Ten = u.UserName,
                Sdt = u.PhoneNumber ?? ""
            }).ToList();

            ViewBag.ProductData = await _context.SanPhams
                .Where(p => p.SoLuongTon > 0)
                .Select(p => new { p.MaSP, p.TenSP, p.Gia, p.SoLuongTon, p.HinhAnh })
                .ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDonHangViewModel model)
        {
            if (model.SanPhamIds == null || !model.SanPhamIds.Any())
            {
                ModelState.AddModelError("", "Chưa chọn sản phẩm nào.");
                return await Create();
            }

            string tenNhan, sdtNhan, diaChiNhan;

            if (!string.IsNullOrEmpty(model.UserId))
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                // Ưu tiên lấy từ form nhập, nếu ko có thì lấy từ User
                tenNhan = !string.IsNullOrEmpty(model.TenKhach) ? model.TenKhach : user.UserName;
                sdtNhan = !string.IsNullOrEmpty(model.SoDienThoai) ? model.SoDienThoai : user.PhoneNumber;
                diaChiNhan = model.DiaChi;
            }
            else
            {
                if (string.IsNullOrEmpty(model.TenKhach) || string.IsNullOrEmpty(model.SoDienThoai))
                {
                    ModelState.AddModelError("", "Khách vãng lai cần nhập Tên và SĐT.");
                    return await Create();
                }
                tenNhan = model.TenKhach;
                sdtNhan = model.SoDienThoai;
                diaChiNhan = model.DiaChi;
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var donHang = new DonHang
                    {
                        UserId = model.UserId,
                        NgayDat = DateTime.Now,
                        TrangThai = model.TrangThai ?? DonHangStatus.ChoXuLy,
                        TenNguoiNhan = tenNhan,
                        SDTNguoiNhan = sdtNhan,
                        DiaChiNguoiNhan = diaChiNhan,
                        GhiChuAdmin = model.GhiChuAdmin,
                        DonViVanChuyen = model.DonViVanChuyen,
                        MaVanDon = model.MaVanDon,
                        TongTien = 0
                    };

                    _context.DonHangs.Add(donHang);
                    await _context.SaveChangesAsync();

                    decimal tongTien = 0;
                    for (int i = 0; i < model.SanPhamIds.Count; i++)
                    {
                        int idSp = model.SanPhamIds[i];
                        int sl = model.SoLuongs[i];
                        var sp = await _context.SanPhams.FindAsync(idSp);

                        if (sp != null)
                        {
                            _context.ChiTietDonHangs.Add(new ChiTietDonHang
                            {
                                MaDonHang = donHang.MaDonHang,
                                MaSP = idSp,
                                SoLuong = sl,
                                DonGia = sp.Gia
                            });
                            tongTien += (sl * sp.Gia);
                            sp.SoLuongTon -= sl; // Trừ tồn kho
                        }
                    }

                    donHang.TongTien = tongTien;

                    if (_context.DonHangLogs != null)
                    {
                        _context.DonHangLogs.Add(new DonHangLog
                        {
                            MaDonHang = donHang.MaDonHang,
                            NoiDung = $"Tạo đơn mới (Admin). Khách: {tenNhan}",
                            NguoiThucHien = User.Identity?.Name ?? "Admin",
                            ThoiGian = DateTime.Now
                        });
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["Message"] = $"Tạo đơn #{donHang.MaDonHang} thành công!";
                    return RedirectToAction(nameof(Details), new { id = donHang.MaDonHang });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Lỗi: " + ex.Message);
                    return await Create();
                }
            }
        }

        // ==========================================
        // 9. UPDATE GIAO HÀNG & XÓA ĐƠN
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateShippingInfo(int maDonHang, string tenNguoiNhan, string sdtNguoiNhan, string diaChiNguoiNhan)
        {
            var donHang = await _context.DonHangs.FindAsync(maDonHang);
            if (donHang == null) return NotFound();

            donHang.TenNguoiNhan = tenNguoiNhan;
            donHang.SDTNguoiNhan = sdtNguoiNhan;
            donHang.DiaChiNguoiNhan = diaChiNguoiNhan;

            await LogHistory(maDonHang, $"Cập nhật info nhận hàng: {tenNguoiNhan} - {sdtNguoiNhan}");
            await _context.SaveChangesAsync();

            TempData["Message"] = "Cập nhật thông tin nhận hàng thành công!";
            return RedirectToAction(nameof(Details), new { id = maDonHang });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();

            if (donHang.TrangThai == DonHangStatus.HoanThanh || donHang.TrangThai == DonHangStatus.DangGiao)
            {
                TempData["Error"] = "Không thể xóa đơn đang giao hoặc đã hoàn thành!";
                return RedirectToAction(nameof(Index));
            }

            if (_context.DonHangLogs != null)
            {
                var logs = _context.DonHangLogs.Where(l => l.MaDonHang == id);
                _context.DonHangLogs.RemoveRange(logs);
            }

            if (donHang.ChiTietDonHangs != null) _context.ChiTietDonHangs.RemoveRange(donHang.ChiTietDonHangs);
            _context.DonHangs.Remove(donHang);

            await _context.SaveChangesAsync();
            TempData["Message"] = "Đã xóa đơn hàng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // HELPER METHODS
        // ==========================================
        private async Task RecalculateTotal(int maDonHang)
        {
            var donHang = await _context.DonHangs.FindAsync(maDonHang);
            if (donHang != null)
            {
                var newTotal = await _context.ChiTietDonHangs
                    .Where(c => c.MaDonHang == maDonHang)
                    .SumAsync(c => c.SoLuong * c.DonGia);
                donHang.TongTien = newTotal;
                await _context.SaveChangesAsync();
            }
        }

        private async Task LogHistory(int maDonHang, string noiDung)
        {
            if (_context.DonHangLogs != null)
            {
                _context.DonHangLogs.Add(new DonHangLog
                {
                    MaDonHang = maDonHang,
                    NoiDung = noiDung,
                    NguoiThucHien = User.Identity?.Name ?? "Admin",
                    ThoiGian = DateTime.Now
                });
            }
        }

        private List<SelectListItem> GetTrangThaiList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = DonHangStatus.ChoXuLy, Text = "Chờ xử lý" },
                new SelectListItem { Value = DonHangStatus.DangGiao, Text = "Đang giao" },
                new SelectListItem { Value = DonHangStatus.HoanThanh, Text = "Hoàn thành" },
                new SelectListItem { Value = DonHangStatus.DaHuy, Text = "Đã hủy" }
            };
        }
    }
}