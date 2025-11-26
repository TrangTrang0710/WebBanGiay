using System.ComponentModel.DataAnnotations;

namespace WebBanGiay.Models
{
    public class CauHinh
    {
        [Key]
        public string MaCauHinh { get; set; } // Ví dụ: "StoreName", "Email"

        public string GiaTri { get; set; }     // Ví dụ: "MyShoes Store", "abc@gmail.com"
    }
}