using Microsoft.AspNetCore.Mvc;

namespace WebBanGiay.Controllers
{
    public class SystemController : Controller
    {
        public IActionResult Maintenance()
        {
            return View();
        }
    }
}