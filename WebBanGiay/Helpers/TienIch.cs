using System;

namespace WebBanGiay.Helpers
{
    public static class TienIch
    {
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] Hang = { "", "nghìn", "triệu", "tỷ" };

        /// <summary>
        /// Hàm đọc số thành chữ tiếng Việt
        /// </summary>
        /// <param name="soTien">Số tiền (decimal)</param>
        /// <returns>Chuỗi chữ (Ví dụ: Một trăm nghìn đồng)</returns>
        public static string DocSoThanhChu(decimal soTien)
        {
            if (soTien == 0)
                return "Không đồng";

            if (soTien < 0)
                return "Âm " + DocSoThanhChu(Math.Abs(soTien));

            string strSoTien = ((long)soTien).ToString();
            int len = strSoTien.Length;

            // Chia chuỗi số thành các nhóm 3 số (hàng đơn vị, nghìn, triệu...)
            // Ví dụ: 1234567 -> 1 (triệu) - 234 (nghìn) - 567

            string ketQua = "";
            int i = 0; // Index của nhóm hàng (0: đơn vị, 1: nghìn, 2: triệu...)

            // Duyệt từ phải sang trái (từ hàng đơn vị lên)
            while (strSoTien.Length > 0)
            {
                int soCat; // Số lượng ký tự cắt ra (tối đa 3)
                if (strSoTien.Length >= 3)
                    soCat = 3;
                else
                    soCat = strSoTien.Length;

                // Cắt lấy nhóm 3 số cuối
                string baSoCuoi = strSoTien.Substring(strSoTien.Length - soCat, soCat);

                // Chuyển nhóm 3 số đó thành số nguyên
                int so = int.Parse(baSoCuoi);

                // Đọc nhóm 3 số này
                string chuoiDoc = DocHangTram(so, soCat == 3);

                // Nếu nhóm này có giá trị, ghép thêm tên hàng (nghìn, triệu...)
                if (!string.IsNullOrEmpty(chuoiDoc))
                {
                    // Xử lý trường hợp hàng tỷ lặp lại (ví dụ 1000 tỷ tỷ - ít gặp nhưng cứ handle)
                    string tenHang = Hang[i % 4];
                    if (i > 3 && i % 3 == 0) tenHang = "tỷ"; // Logic đơn giản cho các số siêu lớn

                    ketQua = chuoiDoc + " " + tenHang + " " + ketQua;
                }

                // Cắt bỏ 3 số cuối đã xử lý
                strSoTien = strSoTien.Substring(0, strSoTien.Length - soCat);
                i++;
            }

            // Xử lý khoảng trắng thừa và viết hoa chữ cái đầu
            ketQua = ketQua.Trim();
            if (ketQua.Length > 0)
            {
                ketQua = ketQua.Substring(0, 1).ToUpper() + ketQua.Substring(1);
            }

            return ketQua + " đồng";
        }

        /// <summary>
        /// Hàm phụ trợ: Đọc nhóm 3 số (Ví dụ: 005 -> không trăm linh năm)
        /// </summary>
        private static string DocHangTram(int so, bool dayDu)
        {
            string ketQua = "";

            int tram = so / 100;
            int chuc = (so % 100) / 10;
            int donVi = so % 10;

            // Nếu cả 3 số đều là 0 thì bỏ qua (trừ khi nó đứng một mình, nhưng hàm cha đã xử lý rồi)
            if (so == 0) return "";

            // Đọc hàng trăm
            if (dayDu || tram > 0)
            {
                ketQua += ChuSo[tram] + " trăm";
                // Nếu hàng chục và đơn vị = 0 thì dừng (Ví dụ: 100 -> Một trăm)
                if (chuc == 0 && donVi == 0) return ketQua;
            }

            // Đọc hàng chục (Linh / Mười / Hai mươi...)
            if (chuc == 0)
            {
                if (tram > 0 && donVi > 0) ketQua += " linh";
            }
            else if (chuc == 1)
            {
                ketQua += " mười";
            }
            else
            {
                ketQua += " " + ChuSo[chuc] + " mươi";
            }

            // Đọc hàng đơn vị (Mốt / Tư / Lăm)
            if (donVi > 0)
            {
                if (chuc > 1 && donVi == 1)
                    ketQua += " mốt";
                else if (chuc > 0 && donVi == 5)
                    ketQua += " lăm";
                else if (donVi == 4 && chuc > 1) // Ví dụ: 24 -> Hai mươi tư (thay vì bốn)
                    ketQua += " tư";
                else
                    ketQua += " " + ChuSo[donVi];
            }

            return ketQua;
        }
    }
}