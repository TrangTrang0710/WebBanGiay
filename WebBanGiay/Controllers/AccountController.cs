using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebBanGiay.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account/Login
        public IActionResult Login()
        {
            // Nếu đã đăng nhập, chuyển về trang chủ
            if (User?.Identity?.IsAuthenticated == true || HttpContext.Session?.GetString("AdminUser") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Xóa session nếu có
            if (HttpContext.Session != null)
            {
                HttpContext.Session.Clear();
            }

            // Đăng xuất Identity nếu có
            if (User?.Identity?.IsAuthenticated == true)
            {
                // Nếu sử dụng Identity, uncomment dòng sau:
                // await HttpContext.SignOutAsync();
            }

            return RedirectToAction("Login", "Account");
        }
    }
}

