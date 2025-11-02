using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers.Admin
{
    public class HangGiayController : Controller
    {
        private readonly AppDbContext _context;

        public HangGiayController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/HangGiay
        public async Task<IActionResult> Index()
        {
            var hangGiays = await _context.HangGiays
                .Include(h => h.SanPhams)
                .ToListAsync();
            return View("~/Views/Admin/HangGiay/Index.cshtml", hangGiays);
        }

        // GET: Admin/HangGiay/Create
        public IActionResult Create()
        {
            return View("~/Views/Admin/HangGiay/Create.cshtml");
        }

        // POST: Admin/HangGiay/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HangGiay hangGiay)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hangGiay);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Admin/HangGiay/Create.cshtml", hangGiay);
        }

        // GET: Admin/HangGiay/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hangGiay = await _context.HangGiays.FindAsync(id);
            if (hangGiay == null) return NotFound();

            return View("~/Views/Admin/HangGiay/Edit.cshtml", hangGiay);
        }

        // POST: Admin/HangGiay/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HangGiay hangGiay)
        {
            if (id != hangGiay.MaHang) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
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
            return View("~/Views/Admin/HangGiay/Edit.cshtml", hangGiay);
        }

        // GET: Admin/HangGiay/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hangGiay = await _context.HangGiays
                .Include(h => h.SanPhams)
                .FirstOrDefaultAsync(m => m.MaHang == id);

            if (hangGiay == null) return NotFound();

            return View("~/Views/Admin/HangGiay/Delete.cshtml", hangGiay);
        }

        // POST: Admin/HangGiay/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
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

        private bool HangGiayExists(int id)
        {
            return _context.HangGiays.Any(e => e.MaHang == id);
        }
    }
}

