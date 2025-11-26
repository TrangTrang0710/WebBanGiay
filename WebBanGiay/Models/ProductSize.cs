namespace WebBanGiay.Models
{
    public class ProductSize
    {
        public int Id { get; set; }
        public int MaSP { get; set; }        // Mã sản phẩm
        public string Size { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }
}
