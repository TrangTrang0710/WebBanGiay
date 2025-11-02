using Microsoft.AspNetCore.Mvc;

namespace WebBanGiay.Controllers.Admin
{
    public class CaiDatController : Controller
    {
        // GET: Admin/CaiDat
        public IActionResult Index()
        {
            return View("~/Views/Admin/CaiDat/Index.cshtml");
        }
    }
}

