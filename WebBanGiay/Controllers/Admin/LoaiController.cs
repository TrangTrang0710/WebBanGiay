using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers.Admin
{
    public class LoaiController : Controller
    {
        private readonly AppDbContext _context;

        public LoaiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Loai
        public async Task<IActionResult> Index()
        {
            var loais = await _context.Loais
                .Include(l => l.SanPhams)
                .ToListAsync();
            return View("~/Views/Admin/Loai/Index.cshtml", loais);
        }

        // GET: Admin/Loai/Create
        public IActionResult Create()
        {
            return View("~/Views/Admin/Loai/Create.cshtml");
        }

        // POST: Admin/Loai/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loai loai)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loai);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Admin/Loai/Create.cshtml", loai);
        }

        // GET: Admin/Loai/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loai = await _context.Loais.FindAsync(id);
            if (loai == null) return NotFound();

            return View("~/Views/Admin/Loai/Edit.cshtml", loai);
        }

        // POST: Admin/Loai/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Loai loai)
        {
            if (id != loai.MaLoai) return NotFound();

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
            return View("~/Views/Admin/Loai/Edit.cshtml", loai);
        }

        // GET: Admin/Loai/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loai = await _context.Loais
                .Include(l => l.SanPhams)
                .FirstOrDefaultAsync(m => m.MaLoai == id);

            if (loai == null) return NotFound();

            return View("~/Views/Admin/Loai/Delete.cshtml", loai);
        }

        // POST: Admin/Loai/Delete/5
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

