using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Controllers
{
    [Authorize] // Bắt buộc đăng nhập mới được gọi
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ChatController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyHistory()
        {
            var userId = _userManager.GetUserId(User); // Lấy ID khách đang đăng nhập

            // Lấy tin nhắn:
            // 1. Mình gửi cho Admin
            // 2. Admin gửi cho Mình
            var messages = await _context.ChatMessages
                .Where(m => (m.FromUserId == userId && m.ToUserId == "Admin") ||
                            (m.FromUserId != userId && m.ToUserId == userId))
                .OrderBy(m => m.Timestamp)
                .Select(m => new {
                    m.Content,
                    m.Timestamp,
                    IsMine = m.FromUserId == userId // Đánh dấu tin nào là của mình
                })
                .ToListAsync();

            return Json(messages);
        }
    }
}