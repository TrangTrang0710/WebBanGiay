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

// ===== Cookie redirect rules =====
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";

    options.Events = new CookieAuthenticationEvents
    {
        // Chuy?n h??ng khi CH?A ??ng nh?p
        OnRedirectToLogin = ctx =>
        {
            if (IsAjaxOrApi(ctx.Request))
            {
                // AJAX/API => tr? 401 ?? JS t? x? lý (hi?n popup / redirect có returnUrl)
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            // Non-GET (POST/PUT/DELETE) => tránh l?i 405 sau khi login xong
            if (!HttpMethods.IsGet(ctx.Request.Method))
            {
                var safeReturn = "/cart"; // ho?c dùng ctx.Request.Headers["Referer"]
                var login = $"{options.LoginPath}?returnUrl={Uri.EscapeDataString(safeReturn)}";
                ctx.Response.Redirect(login);
                return Task.CompletedTask;
            }

            // GET bình th??ng => c? 302 t?i trang login m?c ??nh
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        },

        // Chuy?n h??ng khi KHÔNG ?? quy?n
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

    // 2) Client yêu c?u JSON (fetch/axios hi?n ??i)
    if (req.Headers.Accept.Any(a => a.Contains("application/json", StringComparison.OrdinalIgnoreCase)))
        return true;

    // 3) ???ng d?n API riêng (n?u có)
    if (req.Path.StartsWithSegments("/api"))
        return true;

    return false;
}

// ===== MVC + Razor Pages =====
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ===== Session (tu?: n?u gi? dùng DB r?i thì có th? b?) =====
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromHours(12);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

// ===== DI cho CartService (n?u dùng) =====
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

app.UseSession();          // n?u dùng session, ?? tr??c endpoints
app.UseAuthentication();
app.UseAuthorization();

// ===== Endpoints =====
app.MapRazorPages(); // cho /Identity/Account/* (Default UI)
app.MapControllers();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
