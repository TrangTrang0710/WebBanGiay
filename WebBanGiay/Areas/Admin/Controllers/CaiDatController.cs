using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CaiDatController : Controller
    {
        private readonly AppDbContext _context; // Cần Context để lưu DB
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public CaiDatController(AppDbContext context, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: Admin/CaiDat
        public async Task<IActionResult> Index()
        {
            // Lấy tất cả cấu hình từ DB đưa vào Dictionary cho dễ truy xuất
            var configs = await _context.CauHinhs.ToDictionaryAsync(x => x.MaCauHinh, x => x.GiaTri);

            // Đổ dữ liệu ra ViewBag (Dùng ?? để xử lý nếu chưa có dữ liệu thì lấy chuỗi rỗng)
            ViewBag.StoreName = configs.ContainsKey("StoreName") ? configs["StoreName"] : "MyShoes Store";
            ViewBag.Phone = configs.ContainsKey("Phone") ? configs["Phone"] : "";
            ViewBag.Email = configs.ContainsKey("Email") ? configs["Email"] : "";
            ViewBag.Address = configs.ContainsKey("Address") ? configs["Address"] : "";

            // Xử lý Checkbox bảo trì (Lưu dạng chuỗi "true"/"false")
            ViewBag.MaintenanceMode = configs.ContainsKey("MaintenanceMode") && configs["MaintenanceMode"] == "true";

            return View();
        }

        // POST: Admin/CaiDat/SaveSettings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSettings(string StoreName, string Phone, string Email, string Address, bool MaintenanceMode)
        {
            // Gọi hàm cập nhật từng key
            await UpdateConfig("StoreName", StoreName);
            await UpdateConfig("Phone", Phone);
            await UpdateConfig("Email", Email);
            await UpdateConfig("Address", Address);
            await UpdateConfig("MaintenanceMode", MaintenanceMode ? "true" : "false");

            await _context.SaveChangesAsync(); // Lưu tất cả thay đổi vào DB

            TempData["Message"] = "Đã lưu cấu hình vào Database thành công!";
            return RedirectToAction(nameof(Index));
        }

        // Hàm phụ trợ: Kiểm tra nếu có thì update, chưa có thì thêm mới
        private async Task UpdateConfig(string key, string value)
        {
            var config = await _context.CauHinhs.FindAsync(key);
            if (config == null)
            {
                _context.CauHinhs.Add(new CauHinh { MaCauHinh = key, GiaTri = value ?? "" });
            }
            else
            {
                config.GiaTri = value ?? "";
            }
        }

        // POST: ChangePassword giữ nguyên như cũ...
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            // ... (Giữ nguyên code đổi pass của bài trước) ...
            // Copy lại đoạn logic đổi pass ở đây nếu cần
            if (NewPassword != ConfirmPassword)
            {
                TempData["Error"] = "Mật khẩu xác nhận không khớp!";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            var result = await _userManager.ChangePasswordAsync(user, CurrentPassword, NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    TempData["Error"] = error.Description;
                    break;
                }
                return RedirectToAction(nameof(Index));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Message"] = "Đổi mật khẩu thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}