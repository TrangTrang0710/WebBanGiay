using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers.Admin
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/SanPham
        public async Task<IActionResult> Index()
        {
            var sanPhams = await _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .ToListAsync();
            return View("~/Views/Admin/SanPham/Index.cshtml", sanPhams);
        }

        // GET: Admin/SanPham/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .FirstOrDefaultAsync(m => m.MaSP == id);

            if (sanPham == null) return NotFound();

            return View("~/Views/Admin/SanPham/Details.cshtml", sanPham);
        }

        // GET: Admin/SanPham/Create
        public IActionResult Create()
        {
            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai");
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang");
            return View("~/Views/Admin/SanPham/Create.cshtml");
        }

        // POST: Admin/SanPham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai", sanPham.MaLoai);
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang", sanPham.MaHang);
            return View("~/Views/Admin/SanPham/Create.cshtml", sanPham);
        }

        // GET: Admin/SanPham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai", sanPham.MaLoai);
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang", sanPham.MaHang);
            return View("~/Views/Admin/SanPham/Edit.cshtml", sanPham);
        }

        // POST: Admin/SanPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham)
        {
            if (id != sanPham.MaSP) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.MaSP)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Loais"] = new SelectList(_context.Loais, "MaLoai", "TenLoai", sanPham.MaLoai);
            ViewData["HangGiays"] = new SelectList(_context.HangGiays, "MaHang", "TenHang", sanPham.MaHang);
            return View("~/Views/Admin/SanPham/Edit.cshtml", sanPham);
        }

        // GET: Admin/SanPham/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.Loai)
                .Include(s => s.HangGiay)
                .FirstOrDefaultAsync(m => m.MaSP == id);

            if (sanPham == null) return NotFound();

            return View("~/Views/Admin/SanPham/Delete.cshtml", sanPham);
        }

        // POST: Admin/SanPham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.MaSP == id);
        }
    }
}

