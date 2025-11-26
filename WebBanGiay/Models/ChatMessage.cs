using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanGiay.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        public string FromUserId { get; set; } // Người gửi (Có thể là Khách hoặc Admin)
        public string ToUserId { get; set; }   // Người nhận (Có thể là Admin hoặc Khách)

        public string Content { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}