using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LoaiController : Controller
    {
        private readonly AppDbContext _context;

        public LoaiController(AppDbContext context)
        {
            _context = context;
        }

        // 1. INDEX (Nâng c?p: Tìm ki?m)
        public async Task<IActionResult> Index(string search)
        {
            var query = _context.Loais
                .Include(l => l.SanPhams)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(l => l.TenLoai.Contains(search));
            }

            var loais = await query.ToListAsync();
            ViewBag.Search = search;
            return View(loais);
        }

        // 2. CREATE (Nâng c?p: Check trùng tên)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loai loai)
        {
            // Check trùng tên
            if (await _context.Loais.AnyAsync(l => l.TenLoai == loai.TenLoai))
            {
                ModelState.AddModelError("TenLoai", "Tên lo?i này ?ã t?n t?i!");
            }

            if (ModelState.IsValid)
            {
                _context.Add(loai);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(loai);
        }

        // 3. EDIT (Nâng c?p: Check trùng tên)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var loai = await _context.Loais.FindAsync(id);
            if (loai == null) return NotFound();
            return View(loai);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Loai loai)
        {
            if (id != loai.MaLoai) return NotFound();

            // Check trùng tên (tr? chính nó)
            if (await _context.Loais.AnyAsync(l => l.TenLoai == loai.TenLoai && l.MaLoai != id))
            {
                ModelState.AddModelError("TenLoai", "Tên lo?i này ?ã ???c s? d?ng!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loai);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiExists(loai.MaLoai)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(loai);
        }

        // 4. API: B?T / T?T TR?NG THÁI (AJAX)
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var item = await _context.Loais.FindAsync(id);
            if (item == null) return Json(new { success = false, message = "Không tìm th?y!" });

            item.IsActive = !item.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "C?p nh?t tr?ng thái thành công!" });
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loai = await _context.Loais
                .Include(l => l.SanPhams)
                .FirstOrDefaultAsync(m => m.MaLoai == id);

            if (loai == null)
            {
                return NotFound();
            }

            return View(loai);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loai = await _context.Loais.FindAsync(id);
            if (loai != null)
            {
                _context.Loais.Remove(loai);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool LoaiExists(int id)
        {
            return _context.Loais.Any(e => e.MaLoai == id);
        }
    }
}
