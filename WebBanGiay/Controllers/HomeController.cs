using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public IActionResult Index()
        {
            string[] brandFolders = { "Nike", "Adidas", "Puma", "TheThao" };
            var allProducts = new Dictionary<string, List<string>>();

            foreach (var brand in brandFolders)
            {
                string path = Path.Combine(_env.WebRootPath, "image", brand);
                if (Directory.Exists(path))
                {
                    var files = Directory.GetFiles(path)
                        .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png") || f.EndsWith(".jpeg"))
                        .Select(f => $"/image/{brand}/{Path.GetFileName(f)}")
                        .ToList();

                    allProducts[brand] = files;
                }
                else
                {
                    allProducts[brand] = new List<string>();
                }
            }

            // ✅ Gán vào ViewBag
            ViewBag.Products = allProducts;

            // In ra console để kiểm tra
            Console.WriteLine($"Loaded {allProducts.Sum(p => p.Value.Count)} ảnh từ thư mục image/");
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ChiTiet(string brand, string file)
        {
            if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(file))
                return NotFound();

            var imagePath = $"/image/{brand}/{file}";
            ViewBag.Brand = brand;
            ViewBag.Image = imagePath;
            ViewBag.Description = $"Đây là đôi giày {brand} chính hãng, chất lượng cao, được nhiều người yêu thích.";
            ViewBag.Price = "3.490.000₫";

            return View();
        }
    }
}
