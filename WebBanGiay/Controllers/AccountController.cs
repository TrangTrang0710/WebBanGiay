using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebBanGiay.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return Redirect(GetSafeReturnUrl(returnUrl));
            }

            var loginUrl = Url.Page(
                pageName: "/Account/Login",
                pageHandler: null,
                values: new { area = "Identity", returnUrl = GetSafeReturnUrl(returnUrl) },
                protocol: Request.Scheme);

            return Redirect(loginUrl ?? "/Identity/Account/Login");
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string? returnUrl = null)
        {
            HttpContext.Session?.Clear();

            if (User?.Identity?.IsAuthenticated == true)
            {
                await _signInManager.SignOutAsync();
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            }

            return Redirect(GetSafeReturnUrl(returnUrl, fallbackController: "Account", fallbackAction: "Login"));
        }

        // GET: Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            var accessDeniedUrl = Url.Page(
                pageName: "/Account/AccessDenied",
                pageHandler: null,
                values: new { area = "Identity" },
                protocol: Request.Scheme);

            return Redirect(accessDeniedUrl ?? "/Identity/Account/AccessDenied");
        }

        private string GetSafeReturnUrl(string? returnUrl, string fallbackController = "Home", string fallbackAction = "Index")
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return returnUrl;
            }

            return Url.Action(fallbackAction, fallbackController) ?? "/";
        }
    }
}
