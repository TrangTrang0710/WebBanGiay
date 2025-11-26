using Microsoft.AspNetCore.SignalR;
using WebBanGiay.Models;
using Microsoft.AspNetCore.Identity;

namespace WebBanGiay.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ChatHub(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. Khách hàng gửi tin nhắn cho Admin
        public async Task SendMessageToAdmin(string message)
        {
            var userId = Context.UserIdentifier; // Lấy ID người đang đăng nhập
            if (userId == null) return;

            // Lưu vào DB
            var chatMsg = new ChatMessage
            {
                FromUserId = userId,
                ToUserId = "Admin", // Đánh dấu là gửi cho Admin
                Content = message,
                Timestamp = DateTime.Now
            };
            _context.ChatMessages.Add(chatMsg);
            await _context.SaveChangesAsync();

            // Gửi tin nhắn đến Group "AdminGroup" (Admin sẽ join vào group này)
            await Clients.Group("AdminGroup").SendAsync("ReceiveMessage", userId, message);
        }

        // 2. Admin trả lời Khách hàng
        public async Task SendMessageToUser(string userId, string message)
        {
            var adminId = Context.UserIdentifier;

            // Lưu vào DB
            var chatMsg = new ChatMessage
            {
                FromUserId = adminId, // ID của Admin
                ToUserId = userId,    // ID của Khách
                Content = message,
                Timestamp = DateTime.Now
            };
            _context.ChatMessages.Add(chatMsg);
            await _context.SaveChangesAsync();

            // Gửi riêng cho user đó
            await Clients.User(userId).SendAsync("ReceiveMessageFromAdmin", message);
        }

        // 3. Khi Admin đăng nhập, Admin sẽ join vào Group
        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "AdminGroup");
        }
    }
}