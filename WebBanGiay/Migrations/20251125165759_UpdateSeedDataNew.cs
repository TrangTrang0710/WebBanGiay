using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedDataNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a65bf05c-d146-4c6b-b460-fc2765f4c94e", "AQAAAAIAAYagAAAAEPDgAW7HXn3+UW/0ZxA0w/40oGgfmDXo7WgTThlqizjaOF2P85pF5eWgRJUKVkdaPA==", "4ff1b356-f67a-440a-ba4c-f3d020b52967" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "43c6d414-c67f-46d3-b23d-2bc859513eab", "AQAAAAIAAYagAAAAELvwYcqwoI+CJ3OG9AbIpZPUPxTnXR9VKCyI+6SzxY4V9ICw85maFrbrNHC402SzoQ==", "dfa46d1b-0ec2-4eab-8173-1b34d6cf65ce" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 1,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2450000m, "/images/Adidas/adidas_Duramo_Nu.jpg", "adidas Duramo – Gọn Nhẹ..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 2,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2520000m, "/images/Adidas/adidas_Grand_Court_Base.jpg", "Giày adidas Grand Court..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 3,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 2590000m, "/images/Adidas/adidas_Ultrarun.jpg", "Adidas Ultrarun 5...", "Adidas Ultrarun Nam Trắng" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 4,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2660000m, "/images/Adidas/giay-adidas-adizero-nu-hong.jpg", "Adidas Adizero SL 2..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 5,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2730000m, "/images/Adidas/giay-adidas-breaknet-3-nam.jpg", "Giày Adidas Breaknet..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 6,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2800000m, "/images/Adidas/giay-adidas-duramo-speed-nam.jpg", "Giày adidas Duramo Speed..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 7,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 2870000m, "Adidas Galaxy 7..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 8,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2940000m, "/images/Adidas/giay-adidas-jogit-nam.jpg", "Giày Adidas Jogit..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 9,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3010000m, "/images/Adidas/giay-adidas-pureboost-5-nam.jpg", "Adidas Pureboost 5..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 10,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3080000m, "/images/Adidas/giay-adidas-ultrarun-5-nam.jpg", "Adidas Ultrarun 5..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 11,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 2800000m, "Giày Nike Pegasus 41..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 12,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2870000m, "/images/Nike/Nike_Air_Max_Alpha_Nam.jpg", "Nike Air Max Alpha..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 13,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2940000m, "/images/Nike/Nike_Air_Max_Ap_Nu.jpg", "Giày Nike Air Max AP..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 14,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3010000m, "/images/Nike/Nike_Air_Max_Command_Nam.jpg", "Giày nam Nike Air Max..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 15,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3080000m, "/images/Nike/Nike_Air_Max_Intrlk_Nu.jpg", "Giày Nike Air Max INTRLK..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 16,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3150000m, "/images/Nike/Nike_Pegasus_41Nam.jpg", "Giày Nike Pegasus 41..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 17,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3220000m, "/images/Nike/Nike_Reactx_Insinty_Nu.jpg", "Giày Nike ReactX Infinity..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 18,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3290000m, "/images/Nike/Nike_Run_Defy_Nu.jpg", "Nike Run Defy..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 19,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3360000m, "/images/Nike/Nike_Vome18_Nam.jpg", "Giày Nike Vomero 18..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 20,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3430000m, "/images/Nike/Nike_Vomero_Nu.jpg", "Giày Nike Vomero 18..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 21,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 2240000m, "/images/Puma/giay-puma-caven-2-0-lux-sd-nam.jpg", "Giày Puma Caven...", "Puma Caven Nam" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 22,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 2310000m, "/images/Puma/giay-puma-caven-mix-nam.jpg", "Giày Puma Caven Mix...", "Puma Caven Mix Nam" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 23,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 2380000m, "/images/Puma/giay-puma-caven-mix-nu.jpg", "Giày Puma Caven Mix...", "Puma Caven Mix Nữ" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 24,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2450000m, "/images/Puma/giay-puma-cilia-mode-coquett-nu.jpg", "Giày Puma Cilia..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 25,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2520000m, "/images/Puma/giay-puma-electrify-nitro-4-nam.jpg", "Giày Puma Electrify..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 26,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2590000m, "/images/Puma/giay-puma-flexfocus-lite-modern-nam.jpg", "Puma FlexFocus..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 27,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2660000m, "/images/Puma/giay-puma-skye-clean-distressed-nu.jpg", "Giày Puma Skye..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 28,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2730000m, "/images/Puma/giay-puma-slipstream-archie-remastered-nam.jpg", "Giày Puma Slipstream..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 29,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2800000m, "/images/Puma/giay-puma-slipstream-everywhere-nam-nu.jpg", "Giày Puma Slipstream..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 30,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 2870000m, "/images/Puma/giay-puma-softride-enzo-nxt-nu.jpg", "Giày Puma Softride..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 31,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 2940000m, "/images/TheThao/giay-lacoste-I002-evo-nu.jpg", "Giày Lacoste...", "Lacoste Evo Nữ" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 32,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3010000m, "/images/TheThao/giay-lacoste-t-clip-224-leather-nam.jpg", "Giày Lacoste..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 33,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3080000m, "/images/TheThao/giay-nike-air-jordan-1-high-og-nam.jpg", "Giày Nike Air Jordan...", "Nike Air Jordan Nam" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 34,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3150000m, "/images/TheThao/giay-nike-air-max-nuaxis-nu.jpg", "Giày Nike Air Max...", "Nike Air Max Nuaxis Nữ" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 35,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3220000m, "/images/TheThao/giay-nike-court-legacy-lift-nu.jpg", "Nike Court Legacy...", "Nike Court Legacy Nữ" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 36,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3290000m, "/images/TheThao/giay-nike-metcon-10-nam.jpg", "Giày Nike Metcon...", "Nike Metcon Nam" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 37,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3360000m, "/images/TheThao/giay-nike-pegasus-41-nu.jpg", "Giày Nike Pegasus...", "Nike Pegasus Nữ" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 38,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 3430000m, "/images/TheThao/giay-nike-structure-26-nam.jpg", "Nike Structure 26..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 39,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3500000m, "/images/TheThao/giay-puma-caven-mix-nam.jpg", "Giày Puma Caven...", "Puma Caven Mix Nam (New)" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 40,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 3570000m, "/images/TheThao/giay-puma-cilia-mode-coquett-nu.jpg", "Giày Puma Cilia...", "Puma Cilia Mode Coquett Nữ" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "4daaa5ba-2de2-4597-b689-e61d04dec8e2", "AQAAAAIAAYagAAAAEPl19YqWRAZqA2Fv2urLl2yB+DWytYJT1k1b+Hp5bLAux+ujCWEZszOW5gDydjXUnw==", "a2e5bdac-e634-4ed1-80ed-9e5eea17a4e4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "36276ed8-e2a4-4348-8d13-efd5e1fea5a9", "AQAAAAIAAYagAAAAEDUWifIAg6zStLtee9PuS/gJIcgd4LooOcpyVKJ5kjOoOfnKlCyUwtGBKiTNYyK2Vg==", "1eca0c08-f637-4bff-a6a1-d1b28fe2789f" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 1,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/adidas_Duramo_Nu.jpg", "adidas Duramo – Gọn Nhẹ, Linh Hoạt, Chuẩn Phong Cách Năng Động" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 2,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/adidas_Grand_Court_Base.jpg", "Giày adidas Grand Court Base 2.0 phiên bản nâng cấp rất được ưu chuộng của dòng Grand Court Base" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 3,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/Adidas/adidas_Ultrarun.jpg", "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn", "Adidas Ultrarun Nam Trắng " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 4,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-adizero-nu-hong.jpg", "Adidas Adizero SL 2 là đôi giày chạy bộ siêu nhẹ, được thiết kế cho những vận động viên yêu thích tốc độ và sự linh hoạt mỗi ngày" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 5,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-breaknet-3-nam.jpg", "Giày Adidas Breaknet là sự kết hợp hoàn hảo giữa phong cách thể thao cổ điển và tinh thần hiện đại, mang đến vẻ ngoài năng động, trẻ trung và đậm chất đường phố" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 6,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-duramo-speed-nam.jpg", "Giày adidas Duramo Speed là mẫu giày thể thao vừa ra mắt của adidas có thiết kế đẹp, công nghệ cao phù hợp cho tất cả mọi người" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 7,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 0m, "Adidas Galaxy 7 là đôi giày thể thao lý tưởng dành cho những ai muốn chinh phục từng bước chạy với sự thoải mái và hỗ trợ vượt trội" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 8,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-jogit-nam.jpg", "Giày Adidas Jogit là mẫu giày thể thao đa dụng, được thiết kế để mang lại sự thoải mái tối đa cho cả vận động và sinh hoạt hằng ngày" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 9,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-pureboost-5-nam.jpg", "Adidas Pureboost 5 là đôi giày thể thao lý tưởng cho cả ngày năng động, từ chạy bộ buổi sáng đến các hoạt động thường nhật" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 10,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Adidas/giay-adidas-ultrarun-5-nam.jpg", "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 11,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 0m, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 12,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Air_Max_Alpha_Nam.jpg", "Nike Air Max Alpha Trainer 6 là đôi giày lý tưởng cho những buổi tập luyện cường độ cao, kết hợp hoàn hảo giữa độ bền và sự thoải mái" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 13,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Air_Max_Ap_Nu.jpg", "Giày Nike Air Max AP là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 14,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Air_Max_Command_Nam.jpg", "Giày nam Nike Air Max Command là một trong những sản phẩm kinh điển của hãng thể thao Nike, trải qua gần 30 năm lịch sử Nike Air Max Command đã làm say đắm hàng triệu người yêu giày trên thế giới" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 15,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Air_Max_Intrlk_Nu.jpg", "Giày Nike Air Max INTRLK là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 16,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Pegasus_41Nam.jpg", "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 17,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Reactx_Insinty_Nu.jpg", "Giày Nike ReactX Infinity 4  là siêu phẩm giày thể thao cao cấp nhất của Nike trong năm nay, một mẫu giày khiến bạn không thể rời mắt khi nhìn thấy nó ở bất cứ nơi đâu" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 18,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Run_Defy_Nu.jpg", "Nike Run Defy là đôi giày thể thao dành cho những ai muốn tự định hình phong cách và tốc độ của riêng mình" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 19,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Vome18_Nam.jpg", "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 20,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Nike/Nike_Vomero_Nu.jpg", "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 21,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/Puma/giay-puma-caven-2-0-lux-sd-nam.jpg", "Giày Puma Caven mẫu giày cổ điển được phát triển từ những năm 1980 của Puma. Chất liệu da cao cấp và đế cao su bền bỉ chắc chắn sẽ làm hài lòng những khách hàng khó tính nhất", "Puma Caven Nam " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 22,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/Puma/giay-puma-caven-mix-nam.jpg", "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh", "Puma Caven Mix Nam " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 23,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/Puma/giay-puma-caven-mix-nu.jpg", "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng", "Puma Caven Mix Nữ " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 24,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-cilia-mode-coquett-nu.jpg", "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 25,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-electrify-nitro-4-nam.jpg", "Giày Puma Electrify NITRO™ 4 – Năng Lượng Bùng Nổ, Êm Ái Mỗi Bước Chạy\r\nPuma Electrify NITRO™ 4 được thiết kế để mang đến trải nghiệm chạy bộ nhẹ nhàng, linh hoạt và đầy sức bật" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 26,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-flexfocus-lite-modern-nam.jpg", "Puma FlexFocus Lite Modern là mẫu giày nhanh và nhẹ nhất trong dòng PUMA Lite, được trang bị công nghệ đệm PUMALITE tiên tiến mang lại sự thoải mái tối đa cho từng bước di chuyển. Với thiết kế hiện đại, form dáng linh hoạt và trọng lượng siêu nhẹ, đây là lựa chọn lý tưởng cho những ai yêu thích phong cách thể thao năng động.\r\n\r\nƯu điểm nổi bật:\r\nCông nghệ PUMALITE Foam: Tạo độ êm ái, giảm chấn hiệu quả và hỗ trợ di chuyển mượt mà.\r\n\r\nThiết kế siêu nhẹ: Mang lại sự linh hoạt, thoải mái suốt cả ngày.\r\n\r\nKiểu dáng hiện đại: Dễ dàng phối hợp với nhiều phong cách thể thao và casual.\r\n\r\nĐế bền chắc, bám tốt: Hỗ trợ vận động hiệu quả trên nhiều bề mặt.\r\n\r\nKhám phá ngay Puma FlexFocus Lite Modern chính hãng tại Myshoes.vn để trải nghiệm sự nhẹ nhàng, thoải mái và tràn đầy năng lượng trong từng bước chạy.\r\n\r\n\r\n\r\nGiày Puma FlexFocus Lite Modern tại Myshoes.vn được phân phối chính hãng. Full box, đầy đủ hóa đơn." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 27,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-skye-clean-distressed-nu.jpg", "Giày Puma Skye Clean Distressed là sự kết hợp hoàn hảo giữa thiết kế cổ điển và hơi thở hiện đại. Với thân giày mang phom dáng thể thao sân đấu truyền thống, các chi tiết khâu nổi bật cùng họa tiết đục lỗ tinh tế tạo nên vẻ ngoài độc đáo" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 28,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-slipstream-archie-remastered-nam.jpg", "Giày Puma Slipstream Archive Remastered mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 29,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-slipstream-everywhere-nam-nu.jpg", "Giày Puma Slipstream Everywhere mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 30,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/Puma/giay-puma-softride-enzo-nxt-nu.jpg", "Giày Puma Softride Enzo NXT là sự kết hợp hoàn hảo giữa hiệu năng thể thao và phong cách thời trang hiện đại, kết tinh từ hai dòng nổi tiếng của Puma: Softride và Enzo" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 31,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-lacoste-I002-evo-nu.jpg", "Giày Lacoste L002 Evo là mẫu sneaker hiện đại được thiết kế dành cho những ai yêu thích sự tinh tế, sang trọng nhưng vẫn muốn giữ phong cách năng động, trẻ trung", "Lacoste Evo Nữ " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 32,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/TheThao/giay-lacoste-t-clip-224-leather-nam.jpg", "Giày Lacoste T-Clip Velcro 224 là mẫu giày thời trang của Lacoste lấy cảm hứng thì những năm 80 với thiết kế cổ điển, nhưng vẫn toát nên sang trọng đặc trưng của Lacoste" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 33,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-air-jordan-1-high-og-nam.jpg", "Giày Nike Air Jordan 1 High OG – Biểu Tượng Vượt Thời Gian\r\nNike Air Jordan 1 High OG là đôi giày đã làm nên lịch sử, gắn liền với huyền thoại Michael Jordan từ năm 1985", "Nike Air Jordan Nam " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 34,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-air-max-nuaxis-nu.jpg", "Giày Nike Air Max Nuaxis là đôi giày lý tưởng cho cuộc sống hàng ngày, mang lại cảm giác thoải mái và phong cách hiện đại", "Nike Air Max Nuaxis Nữ " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 35,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-court-legacy-lift-nu.jpg", "Nike Court Legacy Lift mang đến sự kết hợp hoàn hảo giữa vẻ đẹp cổ điển và phong cách hiện đại. Với phần đế platform nổi bật, đôi giày tạo điểm nhấn cá tính mà vẫn giữ nguyên sự vừa vặn và thoải mái quen thuộc", "Nike Court Legacy Nữ " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 36,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-metcon-10-nam.jpg", "Giày Nike Metcon 10 là thế hệ mới nhất trong dòng giày training nổi tiếng của Nike, được thiết kế dành cho những người yêu thích tập luyện sức mạnh, crossfit và functional training cường độ cao", "Nike Metcon Nam " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 37,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-pegasus-41-nu.jpg", "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay", "Nike Pegasus Nữ " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 38,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa" },
                values: new object[] { 0m, "/image/TheThao/giay-nike-structure-26-nam.jpg", "Nike Structure 26 – Giày thể thao công nghệ cao, ổn định và êm ái cho mọi hoạt động\r\nNike Structure 26 là mẫu giày thể thao mới nhất nổi bật của Nike trong năm nay, được thiết kế để phục vụ các hoạt động thể chất đa dạng như: chạy bộ, tập gym, đi bộ đường dài hoặc đơn giản là di chuyển hàng ngày" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 39,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-puma-caven-mix-nam.jpg", "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh", "Puma Caven Mix Nam " });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 40,
                columns: new[] { "GiaNhap", "HinhAnh", "MoTa", "TenSP" },
                values: new object[] { 0m, "/image/TheThao/giay-puma-cilia-mode-coquett-nu.jpg", "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương", "Puma Cilia Mode Coquett Nữ " });
        }
    }
}
