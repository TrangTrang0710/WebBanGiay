using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment; // 1. Thêm cái này ?? x? lý Upload ?nh

        public SanPhamController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // =============================================
        // INDEX: TÌM KI?M, L?C, PHÂN TRANG
        // =============================================
        public async Task<IActionResult> Index(string searchString, int? maLoai, int? maHang, string sortOrder, int page = 1)
        {
            // 1. Kh?i t?o Query
            var query = _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .AsQueryable();

            // 2. Tìm ki?m theo tên
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.TenSP.Contains(searchString));
            }

            // 3. L?c theo Lo?i và Hãng
            if (maLoai.HasValue) query = query.Where(s => s.MaLoai == maLoai);
            if (maHang.HasValue) query = query.Where(s => s.MaHang == maHang);

            // 4. S?p x?p
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.PriceSortParm = sortOrder == "price" ? "price_desc" : "price";

            switch (sortOrder)
            {
                case "name_desc": query = query.OrderByDescending(s => s.TenSP); break;
                case "price": query = query.OrderBy(s => s.Gia); break;
                case "price_desc": query = query.OrderByDescending(s => s.Gia); break;
                default: query = query.OrderBy(s => s.TenSP); break;
            }

            // 5. L?u gi? tr?ng thái b? l?c cho View
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentLoai = maLoai;
            ViewBag.CurrentHang = maHang;

            // Populate Dropdowns cho b? l?c trên trang Index
            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai");
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang");

            // 6. Phân trang (5 s?n ph?m / trang)
            int pageSize = 5;
            var totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // Truy?n thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(items);
        }

        // ... Details gi? nguyên ...
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var sanPham = await _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .FirstOrDefaultAsync(m => m.MaSP == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }

        // =============================================
        // CREATE: CÓ UPLOAD ?NH
        // =============================================
        public IActionResult Create()
        {
            PopulateSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Thêm tham s? IFormFile hinhAnhFile ?? nh?n file t? form
        public async Task<IActionResult> Create(SanPham sanPham, IFormFile? hinhAnhFile)
        {
            // B? qua validate các object quan h?
            ModelState.Remove(nameof(SanPham.Loai));
            ModelState.Remove(nameof(SanPham.HangGiay));
            ModelState.Remove(nameof(SanPham.ChiTietDonHangs));

            if (ModelState.IsValid)
            {
                // X? lý Upload ?nh
                if (hinhAnhFile != null)
                {
                    sanPham.HinhAnh = await UploadFile(hinhAnhFile);
                }
                else
                {
                    sanPham.HinhAnh = "/images/no-image.png"; // ?nh m?c ??nh
                }

                _context.Add(sanPham);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm s?n ph?m thành công!";
                return RedirectToAction(nameof(Index));
            }

            PopulateSelectLists(sanPham);
            return View(sanPham);
        }

        // =============================================
        // EDIT: CÓ UPLOAD ?NH & XÓA ?NH C?
        // =============================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            PopulateSelectLists(sanPham);
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile? hinhAnhFile)
        {
            if (id != sanPham.MaSP) return NotFound();

            ModelState.Remove(nameof(SanPham.Loai));
            ModelState.Remove(nameof(SanPham.HangGiay));
            ModelState.Remove(nameof(SanPham.ChiTietDonHangs));

            if (ModelState.IsValid)
            {
                try
                {
                    // L?y thông tin c? ?? gi? l?i ?nh n?u không upload m?i
                    var oldProduct = await _context.SanPhams.AsNoTracking().FirstOrDefaultAsync(x => x.MaSP == id);

                    if (hinhAnhFile != null)
                    {
                        // 1. Upload ?nh m?i
                        sanPham.HinhAnh = await UploadFile(hinhAnhFile);

                        // 2. Xóa ?nh c? (n?u có và không ph?i ?nh m?c ??nh)
                        if (!string.IsNullOrEmpty(oldProduct?.HinhAnh) && !oldProduct.HinhAnh.Contains("no-image"))
                        {
                            DeleteFile(oldProduct.HinhAnh);
                        }
                    }
                    else
                    {
                        // Gi? nguyên ?nh c?
                        sanPham.HinhAnh = oldProduct?.HinhAnh;
                    }

                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "C?p nh?t s?n ph?m thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.MaSP)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateSelectLists(sanPham);
            return View(sanPham);
        }

        // =============================================
        // DELETE: CHECK RÀNG BU?C & XÓA FILE
        // =============================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var sanPham = await _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .FirstOrDefaultAsync(m => m.MaSP == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            // 1. Ki?m tra xem s?n ph?m ?ã có trong ??n hàng ch?a
            bool isSold = await _context.ChiTietDonHangs.AnyAsync(ct => ct.MaSP == id);
            if (isSold)
            {
                TempData["Error"] = "Không th? xóa s?n ph?m ?ã có ??n ??t hàng!";
                return RedirectToAction(nameof(Index));
            }

            // 2. Xóa file ?nh v?t lý
            if (!string.IsNullOrEmpty(sanPham.HinhAnh) && !sanPham.HinhAnh.Contains("no-image"))
            {
                DeleteFile(sanPham.HinhAnh);
            }

            // 3. Xóa data
            _context.SanPhams.Remove(sanPham);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa s?n ph?m thành công!";
            return RedirectToAction(nameof(Index));
        }

        // =============================================
        // CÁC HÀM PH? TR? (HELPER)
        // =============================================

        private void PopulateSelectLists(SanPham? sanPham = null)
        {
            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai", sanPham?.MaLoai);
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang", sanPham?.MaHang);
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.MaSP == id);
        }

        // Hàm upload file
        private async Task<string> UploadFile(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/products");
            // T?o th? m?c n?u ch?a có
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // T?o tên file ??c nh?t ?? tránh trùng
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return "/images/products/" + uniqueFileName; // Tr? v? ???ng d?n t??ng ??i
        }

        // Hàm xóa file
        private void DeleteFile(string fileName)
        {
            try
            {
                // fileName d?ng "/images/products/abc.jpg" -> c?n l?y ???ng d?n v?t lý
                var relativePath = fileName.TrimStart('/');
                var absolutePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

                if (System.IO.File.Exists(absolutePath))
                {
                    System.IO.File.Delete(absolutePath);
                }
            }
            catch (Exception) { /* B? qua l?i xóa file n?u có */ }
        }
    }
}