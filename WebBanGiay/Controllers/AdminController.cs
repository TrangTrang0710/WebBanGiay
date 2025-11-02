using Microsoft.AspNetCore.Mvc;

namespace WebBanGiay.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin hoặc Admin/Dashboard
        public IActionResult Dashboard()
        {
            ViewData["Title"] = "Dashboard - Quản trị";
            return View("~/Views/Admin/Dashboard.cshtml");
        }

        // GET: Admin/Index (fallback)
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }
    }
}

