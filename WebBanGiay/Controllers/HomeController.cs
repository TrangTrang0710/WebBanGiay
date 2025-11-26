using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;
using WebBanGiay.ViewModels;

namespace WebBanGiay.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public HomeController(IWebHostEnvironment env, AppDbContext context)
        {
            _env = env;
            _context = context;
        }

        private static readonly Dictionary<string, string> BrandImageMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["nike"] = "https://images.unsplash.com/photo-1521572267360-ee0c2909d518?auto=format&fit=crop&w=600&q=80",
            ["adidas"] = "https://images.unsplash.com/photo-1514986888952-8cd320577b68?auto=format&fit=crop&w=600&q=80",
            ["puma"] = "https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?auto=format&fit=crop&w=600&q=80",
            ["new balance"] = "https://images.unsplash.com/photo-1483985988355-763728e1935b?auto=format&fit=crop&w=600&q=80",
            ["converse"] = "https://images.unsplash.com/photo-1504198453319-5ce911bafcde?auto=format&fit=crop&w=600&q=80",
            ["vans"] = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=600&q=80",
            ["asics"] = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=600&q=80"
        };

        public IActionResult Index()
        {
            // --- MÀU ACCENT CHO SẢN PHẨM ---
            var accentColors = new[]
            {
                "#ff6b6b", "#1d9bf0", "#20c997", "#ff922b", "#6f42c1",
                "#212529", "#f06595", "#0ca678", "#17a2b8", "#f03e3e",
                "#228be6", "#7950f2"
            };

            // --- LẤY SẢN PHẨM TỪ DATABASE ---
            var sanPhams = _context.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .OrderByDescending(s => s.MaSP)
                .Take(24)
                .ToList();

            // --- CHUẨN HÓA SHOWCASE (dùng cho New, Featured, Lookbook) ---
            var showcaseProducts = sanPhams.Select((sp, index) => new ShowcaseProduct
            {
                Name = sp.TenSP,
                Brand = sp.HangGiay?.TenHang ?? "MyShoes",
                Description = !string.IsNullOrWhiteSpace(sp.MoTa) ? sp.MoTa : "Giày chính hãng MyShoes.vn",
                Price = sp.Gia,
                ImageUrl = NormalizeImage(sp.HinhAnh, sp.HangGiay?.TenHang),
                AccentColor = accentColors[index % accentColors.Length]
            }).ToList();

            // --- Fallback nếu chưa đủ sản phẩm ---
            if (showcaseProducts.Count < 12)
            {
                foreach (var fallback in GetFallbackCatalog())
                {
                    showcaseProducts.Add(fallback);
                    if (showcaseProducts.Count >= 12)
                        break;
                }
            }

            // --- Xáo trộn để random ---
            var rnd = new Random();
            var shuffled = showcaseProducts.OrderBy(_ => rnd.Next()).ToList();

            // --- GÁN VÀO VIEWBAG ĐỂ INDEX.CSHTML DÙNG ---
            ViewBag.NewProducts = shuffled.Take(4).ToList();
            ViewBag.FeaturedProducts = shuffled.Skip(4).Take(4).ToList();
            ViewBag.LookbookProducts = shuffled.Skip(8).Take(4).ToList();

            // --- SẢN PHẨM NỔI BẬT (model chính) ---
            var sanPhamNoiBat = _context.SanPhams
                .Include(s => s.HangGiay)
                .Include(s => s.Loai)
                .OrderByDescending(s => s.MaSP)
                .Take(8)
                .ToList();

            return View(sanPhamNoiBat); // model: List<SanPham>
        }

        // --- CHUẨN HÓA ĐƯỜNG DẪN ẢNH ---
        private static string NormalizeImage(string? rawPath, string? brand = null)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
            {
                if (!string.IsNullOrWhiteSpace(brand) && BrandImageMap.TryGetValue(brand.Trim(), out var brandImg))
                    return brandImg;
                return "/images/showcase/placeholder.svg";
            }

            rawPath = rawPath.Replace("~", string.Empty).Trim();

            if (rawPath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return rawPath;

            if (!rawPath.StartsWith("/"))
                rawPath = $"/images/{rawPath}";

            return rawPath;
        }

        // --- Fallback PRODUCTS ---
        private static IEnumerable<ShowcaseProduct> GetFallbackCatalog()
        {
            return new[]
            {
                new ShowcaseProduct
                {
                    Name = "Nike Air Zoom Pegasus 40",
                    Brand = "Nike",
                    Description = "Phiên bản mới nhất dành cho chạy bộ đường dài.",
                    Price = 3990000,
                    ImageUrl = "https://images.unsplash.com/photo-1600180758890-6b94519a8a11?auto=format&fit=crop&w=600&q=80",
                    AccentColor = "#ff6b6b"
                },
                new ShowcaseProduct
                {
                    Name = "Adidas Ultraboost Light",
                    Brand = "Adidas",
                    Description = "Đệm Boost êm ái, phù hợp chạy bộ hàng ngày.",
                    Price = 4200000,
                    ImageUrl = "https://images.unsplash.com/photo-1523381210434-271e8be1f52b?auto=format&fit=crop&w=600&q=80",
                    AccentColor = "#1d9bf0"
                },
                new ShowcaseProduct
                {
                    Name = "Puma RS-X Efekt",
                    Brand = "Puma",
                    Description = "Thiết kế retro, phối màu trẻ trung.",
                    Price = 3200000,
                    ImageUrl = "https://images.unsplash.com/photo-1614252235316-8c57b5b6f05c?auto=format&fit=crop&w=600&q=80",
                    AccentColor = "#20c997"
                },
                new ShowcaseProduct
                {
                    Name = "New Balance 327 Vintage",
                    Brand = "New Balance",
                    Description = "Phong cách cổ điển, chất liệu da lộn cao cấp.",
                    Price = 3600000,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30f?auto=format&fit=crop&w=600&q=80",
                    AccentColor = "#ff922b"
                }
            };
        }
    }
}
