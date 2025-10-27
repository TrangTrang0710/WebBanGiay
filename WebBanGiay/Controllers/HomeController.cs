using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }
        public IActionResult Index()
        {
            string[] brandFolders = { "Nike", "Adidas", "Puma", "TheThao" };
            var allImages = new List<string>();

            // Lấy toàn bộ ảnh từ 4 thư mục
            foreach (var brand in brandFolders)
            {
                string path = Path.Combine(_env.WebRootPath, "image", brand);
                if (Directory.Exists(path))
                {
                    var files = Directory.GetFiles(path)
                        .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png") || f.EndsWith(".jpeg"))
                        .Select(f => $"/image/{brand}/{Path.GetFileName(f)}")
                        .ToList();

                    allImages.AddRange(files);
                }
            }

            // Trộn ngẫu nhiên
            var random = new Random();
            allImages = allImages.OrderBy(x => random.Next()).ToList();

            // Lấy 8 sản phẩm đầu làm "sản phẩm mới"
            var newProducts = allImages.Take(8).ToList();

            // Lấy 8 sản phẩm tiếp theo làm "sản phẩm nổi bật"
            var featuredProducts = allImages.Skip(8).Take(8).ToList();

            ViewBag.NewProducts = newProducts;
            ViewBag.FeaturedProducts = featuredProducts;

            return View();
        }
    }
}
