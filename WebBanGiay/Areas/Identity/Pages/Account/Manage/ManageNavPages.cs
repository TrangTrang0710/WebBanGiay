#nullable disable

using System;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebBanGiay.Areas.Identity.Pages.Account.Manage
{
    public static class ManageNavPages
    {
        // Tên các trang
        public static string Index => "Hồ sơ cá nhân";
        public static string Email => "Email";
        public static string ChangePassword => "Đổi mật khẩu";
        public static string DownloadPersonalData => "Tải dữ liệu cá nhân";
        public static string DeletePersonalData => "Xóa dữ liệu cá nhân";
        public static string ExternalLogins => "Đăng nhập bên ngoài";
        public static string PersonalData => "Dữ liệu cá nhân";
        public static string TwoFactorAuthentication => "Xác thực hai bước";

        // CSS class để highlight menu đang active
        public static string IndexNavClass(ViewContext viewContext) => PageNavClass(viewContext, Index);
        public static string EmailNavClass(ViewContext viewContext) => PageNavClass(viewContext, Email);
        public static string ChangePasswordNavClass(ViewContext viewContext) => PageNavClass(viewContext, ChangePassword);
        public static string DownloadPersonalDataNavClass(ViewContext viewContext) => PageNavClass(viewContext, DownloadPersonalData);
        public static string DeletePersonalDataNavClass(ViewContext viewContext) => PageNavClass(viewContext, DeletePersonalData);
        public static string ExternalLoginsNavClass(ViewContext viewContext) => PageNavClass(viewContext, ExternalLogins);
        public static string PersonalDataNavClass(ViewContext viewContext) => PageNavClass(viewContext, PersonalData);
        public static string TwoFactorAuthenticationNavClass(ViewContext viewContext) => PageNavClass(viewContext, TwoFactorAuthentication);

        private static string PageNavClass(ViewContext viewContext, string page)
        {
            var activePage = viewContext.ViewData["ActivePage"] as string
                ?? System.IO.Path.GetFileNameWithoutExtension(viewContext.ActionDescriptor.DisplayName);
            return string.Equals(activePage, page, StringComparison.OrdinalIgnoreCase) ? "active" : null;
        }
    }
}
