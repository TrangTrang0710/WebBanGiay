using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using WebBanGiay.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== Database (SQL Server) =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Identity + Default UI (Razor Pages) =====
//builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
//    .AddEntityFrameworkStores<AppDbContext>()
    //.AddDefaultTokenProviders()
    //.AddDefaultUI();

// ===== Authentication =====
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;

        // ===== Cookie redirect rules =====
        options.Events = new CookieAuthenticationEvents
    {
        // Chuy?n h??ng khi CH?A ??ng nh?p
        OnRedirectToLogin = ctx =>
        {
            if (IsAjaxOrApi(ctx.Request))
            {
                // AJAX/API => tr? 401 ?? JS t? x? l� (hi?n popup / redirect c� returnUrl)
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            // Non-GET (POST/PUT/DELETE) => tr�nh l?i 405 sau khi login xong
            if (!HttpMethods.IsGet(ctx.Request.Method))
            {
                var safeReturn = "/cart"; // ho?c d�ng ctx.Request.Headers["Referer"]
                var login = $"{options.LoginPath}?returnUrl={Uri.EscapeDataString(safeReturn)}";
                ctx.Response.Redirect(login);
                return Task.CompletedTask;
            }

            // GET b�nh th??ng => c? 302 t?i trang login m?c ??nh
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        },

        // Chuy?n h??ng khi KH�NG ?? quy?n
        OnRedirectToAccessDenied = ctx =>
        {
            if (IsAjaxOrApi(ctx.Request))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        }
    };
    });

// Helper nh?n di?n AJAX/API
static bool IsAjaxOrApi(HttpRequest req)
{
    // 1) Header X-Requested-With = XMLHttpRequest (jquery/axios c?)
    if (req.Headers.TryGetValue("X-Requested-With", out var xhr)
        && string.Equals(xhr, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
        return true;

    // 2) Client y�u c?u JSON (fetch/axios hi?n ??i)
    if (req.Headers.Accept.Any(a => a.Contains("application/json", StringComparison.OrdinalIgnoreCase)))
        return true;

    // 3) ???ng d?n API ri�ng (n?u c�)
    if (req.Path.StartsWithSegments("/api"))
        return true;

    return false;
}

// ===== MVC + Razor Pages =====
builder.Services.AddControllersWithViews(options =>
{
    // Cấu hình view locations để tìm view trong Views/Admin thay vì Areas
    object value = options.ViewLocationFormats.Add("/Views/Admin/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/Admin/{1}/{0}.cshtml");
});
builder.Services.AddRazorPages();

// ===== Session (tu?: n?u gi? d�ng DB r?i th� c� th? b?) =====
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromHours(12);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

// ===== DI cho CartService (n?u d�ng) =====
// builder.Services.AddScoped<ICartService, CartService>();

var app = builder.Build();

// ===== Seed d? li?u (roles/users) =====
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    //var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();
    //var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
    var db = sp.GetRequiredService<AppDbContext>();
    //await DataSeeder.SeedAsync(userMgr, roleMgr, db);
}

// ===== Middleware pipeline =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();          // n?u d�ng session, ?? tr??c endpoints
app.UseAuthentication();
app.UseAuthorization();

// ===== Endpoints =====
app.MapRazorPages(); // cho /Identity/Account/* (Default UI)

// Route cho Admin controllers - đặt trước để ưu tiên
// KHÔNG dùng area để view tìm trong Views/Admin thay vì Areas/Admin/Views
app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller}/{action=Index}/{id?}");

app.MapControllers();

// Route cho Areas
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Route mặc định cho controllers thường
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
