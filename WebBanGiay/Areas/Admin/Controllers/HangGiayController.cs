using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;
using Microsoft.AspNetCore.Hosting; // Để upload ảnh

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HangGiayController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HangGiayController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. INDEX (NÂNG CẤP: Tìm kiếm + Thống kê)
        public async Task<IActionResult> Index(string search)
        {
            var query = _context.HangGiays
                .Include(h => h.SanPhams)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(h => h.TenHang.Contains(search));
            }

            var hangGiays = await query.ToListAsync();

            // Tính thêm doanh thu ảo (nếu muốn hiển thị)
            // Lưu ý: Để tính chính xác cần join bảng ChiTietDonHang -> DonHang
            // Ở đây mình chỉ load danh sách cơ bản trước.

            ViewBag.Search = search;
            return View(hangGiays);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        // 2. CREATE (NÂNG CẤP: Upload Logo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HangGiay hangGiay, IFormFile? logoFile)
        {
            bool isDuplicate = await _context.HangGiays.AnyAsync(h => h.TenHang == hangGiay.TenHang);
            if (isDuplicate)
            {
                ModelState.AddModelError("TenHang", "Tên hãng này đã tồn tại! Vui lòng chọn tên khác.");
            }
            if (ModelState.IsValid)
            {
                if (logoFile != null)
                {
                    hangGiay.Logo = await UploadFile(logoFile);
                }

                _context.Add(hangGiay);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hangGiay);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hangGiay = await _context.HangGiays.FindAsync(id);
            if (hangGiay == null) return NotFound();

            return View(hangGiay);
        }
        // 3. EDIT (NÂNG CẤP: Upload Logo mới)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HangGiay hangGiay, IFormFile? logoFile)
        {
            if (id != hangGiay.MaHang) return NotFound();
            bool isDuplicate = await _context.HangGiays.AnyAsync(h => h.TenHang == hangGiay.TenHang && h.MaHang != id);
            if (isDuplicate)
            {
                ModelState.AddModelError("TenHang", "Tên hãng này đã được sử dụng bởi hãng khác!");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy dữ liệu cũ để giữ logo nếu không up mới
                    var oldData = await _context.HangGiays.AsNoTracking().FirstOrDefaultAsync(x => x.MaHang == id);

                    if (logoFile != null)
                    {
                        hangGiay.Logo = await UploadFile(logoFile); // Up ảnh mới
                    }
                    else
                    {
                        hangGiay.Logo = oldData?.Logo; // Giữ ảnh cũ
                    }

                    _context.Update(hangGiay);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HangGiayExists(hangGiay.MaHang)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(hangGiay);
        }

        // Hàm Upload file dùng chung
        private async Task<string> UploadFile(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/brands");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return "/images/brands/" + uniqueFileName;
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hangGiay = await _context.HangGiays
                .Include(h => h.SanPhams)
                .FirstOrDefaultAsync(m => m.MaHang == id);

            if (hangGiay == null)
            {
                return NotFound();
            }

            return View(hangGiay);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hangGiay = await _context.HangGiays.FindAsync(id);
            if (hangGiay != null)
            {
                _context.HangGiays.Remove(hangGiay);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // API: Bật/Tắt trạng thái nhanh
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var hang = await _context.HangGiays.FindAsync(id);
            if (hang == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hãng giày!" });
            }

            // Đảo ngược trạng thái (Đang bật -> Tắt, Đang tắt -> Bật)
            hang.IsActive = !hang.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = hang.IsActive ? "Đã hiển thị hãng!" : "Đã ẩn hãng!" });
        }
        private bool HangGiayExists(int id)
        {
            return _context.HangGiays.Any(e => e.MaHang == id);
        }

    }
}
