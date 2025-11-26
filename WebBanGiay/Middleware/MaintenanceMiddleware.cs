using WebBanGiay.Models;

namespace WebBanGiay.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;

        public MaintenanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AppDbContext db)
        {
            // 1. Kiểm tra cấu hình trong DB xem có đang bật bảo trì không
            // (Lưu ý: Để tối ưu, sau này nên lưu biến này vào MemoryCache thay vì query DB liên tục)
            var maintenanceConfig = await db.CauHinhs.FindAsync("MaintenanceMode");
            bool isMaintenance = maintenanceConfig != null && maintenanceConfig.GiaTri == "true";

            if (isMaintenance)
            {
                // 2. Những đường dẫn ĐƯỢC PHÉP truy cập khi bảo trì:
                var path = context.Request.Path.Value?.ToLower();

                // - Trang báo lỗi bảo trì (để tránh vòng lặp vô tận)
                if (path.StartsWith("/system/maintenance"))
                {
                    await _next(context);
                    return;
                }

                // - Trang Login/Logout của Identity (để Admin còn đăng nhập được)
                if (path.StartsWith("/identity") || path.StartsWith("/account"))
                {
                    await _next(context);
                    return;
                }

                // - Khu vực Admin (Nếu đã đăng nhập là Admin thì cho qua)
                if (context.User.Identity.IsAuthenticated && context.User.IsInRole("Admin"))
                {
                    await _next(context);
                    return;
                }

                // - Các file tĩnh (css, js, ảnh) để trang web không bị vỡ giao diện
                // (Thường middleware StaticFiles xử lý trước, nhưng check thêm cho chắc)
                if (path.Contains(".") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/lib") || path.StartsWith("/images"))
                {
                    await _next(context);
                    return;
                }

                // 3. Nếu không thuộc các ngoại lệ trên -> Chuyển hướng về trang Bảo trì
                context.Response.Redirect("/System/Maintenance");
                return;
            }

            // Nếu không bảo trì, cho đi tiếp
            await _next(context);
        }
    }
}