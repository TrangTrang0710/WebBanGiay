using Microsoft.AspNetCore.Mvc;
using WebBanGiay.Models;

public class DanhGiaController : Controller
{
    private readonly AppDbContext _db;

    public DanhGiaController(AppDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public IActionResult Tao(int maDH, int maSP)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var donHang = _db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDH && x.UserId == userId);
        if (donHang == null)
        {
            TempData["Error"] = "Đơn hàng không hợp lệ!";
            return RedirectToAction("Index", "Home");
        }

        bool daDG = _db.DanhGias.Any(x => x.UserId == userId && x.MaSP == maSP);
        if (daDG)
        {
            TempData["Error"] = "Bạn đã đánh giá sản phẩm này!";
            return RedirectToAction("ChiTiet", "DonHang", new { id = maDH });
        }

        ViewBag.MaSP = maSP;
        ViewBag.MaDH = maDH;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Tao(int MaSP, int Sao, string NoiDung, int MaDonHang)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        // Kiểm tra đơn hàng có tồn tại không
        var donHang = _db.DonHangs.FirstOrDefault(x => x.MaDonHang == MaDonHang && x.UserId == userId);
        if (donHang == null)
        {
            TempData["Error"] = "Đơn hàng không tồn tại!";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // Chặn đánh giá 2 lần
        bool daDG = _db.DanhGias.Any(x => x.UserId == userId && x.MaSP == MaSP);
        if (daDG)
        {
            TempData["Error"] = "Bạn đã đánh giá sản phẩm này!";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // Bắt buộc Sao phải trong 1-5
        if (Sao < 1) Sao = 1;
        if (Sao > 5) Sao = 5;

        var dg = new DanhGia
        {
            UserId = userId,
            MaSP = MaSP,
            MaDonHang = MaDonHang,
            Sao = Sao,
            NoiDung = string.IsNullOrWhiteSpace(NoiDung) ? "(Không có nội dung)" : NoiDung.Trim(),
            NgayTao = DateTime.Now,
            TraLoiAdmin = ""
        };

        _db.DanhGias.Add(dg);
        _db.SaveChanges();

        TempData["Success"] = "Cảm ơn bạn đã đánh giá!";
        return Redirect(Request.Headers["Referer"].ToString());
    }
}