using WebBanGiay.Models;

namespace WebBanGiay.ViewModels
{
    public class SanPhamChiTietVM
    {
        public SanPham SanPham { get; set; } = null!;

        public List<SizeItem> Sizes { get; set; } = new List<SizeItem>();
        public List<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }
    public class SizeItem
    {
        public string Size { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }
}
