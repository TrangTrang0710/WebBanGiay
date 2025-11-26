using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

        // 1. INDEX: Lấy danh sách user + sắp xếp + đếm tin chưa đọc
        public async Task<IActionResult> Index()
        {
            // Logic: Lấy tất cả tin nhắn liên quan đến Admin
            // Group theo người dùng để lấy tin mới nhất và đếm unread
            var stats = await _context.ChatMessages
                .Where(m => m.ToUserId == "Admin" || m.FromUserId == "Admin")
                .GroupBy(m => m.ToUserId == "Admin" ? m.FromUserId : m.ToUserId) // Group theo ID khách
                .Select(g => new
                {
                    UserId = g.Key,
                    LastMessageTime = g.Max(m => m.Timestamp), // Lấy thời gian tin cuối
                    UnreadCount = g.Count(m => m.ToUserId == "Admin" && !m.IsRead) // Đếm tin khách gửi mà Admin chưa đọc
                })
                .OrderByDescending(x => x.LastMessageTime) // Đẩy người mới nhắn lên đầu
                .ToListAsync();

            // Lấy thông tin chi tiết user (Tên, Email)
            var userIds = stats.Select(s => s.UserId).ToList();
            var usersInfo = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName, u.Email })
                .ToListAsync();

            // Ghép dữ liệu lại để View dùng
            var finalData = stats.Join(usersInfo,
                s => s.UserId,
                u => u.Id,
                (s, u) => new
                {
                    Id = u.Id,
                    Name = u.UserName,
                    Email = u.Email,
                    Unread = s.UnreadCount // Số tin chưa đọc
                }).ToList();

            ViewBag.Users = finalData;
            return View();
        }

        // 2. GET HISTORY: Lấy lịch sử & Đánh dấu đã xem
        [HttpGet]
        public async Task<IActionResult> GetHistory(string userId)
        {
            // Lấy tin nhắn
            var messages = await _context.ChatMessages
                .Where(m => (m.FromUserId == userId && m.ToUserId == "Admin") ||
                            (m.FromUserId != userId && m.ToUserId == userId))
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            // CẬP NHẬT ĐÃ XEM (IsRead = true) cho các tin nhắn của User này gửi đến Admin
            var unreadMsgs = messages.Where(m => m.FromUserId == userId && m.ToUserId == "Admin" && !m.IsRead).ToList();
            if (unreadMsgs.Any())
            {
                foreach (var msg in unreadMsgs)
                {
                    msg.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            return Json(messages);
        }
    }
}