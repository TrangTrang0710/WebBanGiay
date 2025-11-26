namespace WebBanGiay.Helpers
{
    public static class ShippingHelper
    {
        public static string GetTrackingUrl(string donViVanChuyen, string maVanDon)
        {
            if (string.IsNullOrEmpty(maVanDon)) return "#";

            // Chuẩn hóa chuỗi để so sánh (chữ thường)
            var dv = donViVanChuyen.ToLower();

            // Giao Hàng Tiết Kiệm
            if (dv.Contains("tiết kiệm") || dv.Contains("ghtk"))
                return $"https://i.ghtk.vn/{maVanDon}";

            // Giao Hàng Nhanh
            if (dv.Contains("nhanh") || dv.Contains("ghn"))
                return $"https://khachhang.ghn.vn/order-tracking?code={maVanDon}";

            // Viettel Post
            if (dv.Contains("viettel"))
                return $"https://viettelpost.com.vn/tra-cuu-hanh-trinh-don/van-don/{maVanDon}";

            // J&T Express
            if (dv.Contains("j&t"))
                return $"https://jtexpress.vn/track?billcode={maVanDon}";

            // VNPost (Bưu điện)
            if (dv.Contains("vnpost") || dv.Contains("bưu điện"))
                return $"http://www.vnpost.vn/en-us/dinh-vi/buu-pham?key={maVanDon}";

            // Shopee Express (SPX)
            if (dv.Contains("shopee") || dv.Contains("spx"))
                return $"https://spx.vn/tracking/{maVanDon}";

            // Mặc định (Google Search)
            return $"https://www.google.com/search?q={maVanDon}";
        }
    }
}