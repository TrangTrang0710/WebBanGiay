using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class AddTableDanhGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SizeList",
                table: "SanPhams");

            migrationBuilder.CreateTable(
                name: "DanhGias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonHang = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaSP = table.Column<int>(type: "int", nullable: false),
                    Sao = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TraLoiAdmin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGias_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhGias_DonHangs_MaDonHang",
                        column: x => x.MaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "MaDonHang",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhGias_SanPhams_MaSP",
                        column: x => x.MaSP,
                        principalTable: "SanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ee6024be-e9ea-4755-ac3b-99298c35b1e3", "AQAAAAIAAYagAAAAEEK7pppPZeN484PdFoevhTGborkqPFs4rkQVZuQZpSP650uDvL3xhlEs6rpmvlOsrg==", "b79877db-25c6-4890-bb77-bf3c29195ef6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7ead6f12-a580-4c77-b7d9-3bff77c51f17", "AQAAAAIAAYagAAAAEDB26z78QQoBfecA4g8CcmK241T5wTXJGFb+PK9sg9B55c2f2dXXgzgLx2vmw2qQgQ==", "4612fc84-baca-4a98-8ed9-d7b3024ae84e" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 1,
                column: "GiaNhap",
                value: 2500000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 2,
                column: "GiaNhap",
                value: 2600000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 3,
                column: "GiaNhap",
                value: 2700000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 4,
                column: "GiaNhap",
                value: 2800000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 5,
                column: "GiaNhap",
                value: 2900000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 6,
                column: "GiaNhap",
                value: 3000000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 7,
                column: "GiaNhap",
                value: 3100000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 8,
                column: "GiaNhap",
                value: 3200000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 9,
                column: "GiaNhap",
                value: 3300000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 10,
                column: "GiaNhap",
                value: 3400000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 11,
                column: "GiaNhap",
                value: 3000000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 12,
                column: "GiaNhap",
                value: 3100000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 13,
                column: "GiaNhap",
                value: 3200000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 14,
                column: "GiaNhap",
                value: 3300000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 15,
                column: "GiaNhap",
                value: 3400000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 16,
                column: "GiaNhap",
                value: 3500000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 17,
                column: "GiaNhap",
                value: 3600000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 18,
                column: "GiaNhap",
                value: 3700000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 19,
                column: "GiaNhap",
                value: 3800000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 20,
                column: "GiaNhap",
                value: 3900000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 21,
                column: "GiaNhap",
                value: 2200000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 22,
                column: "GiaNhap",
                value: 2300000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 23,
                column: "GiaNhap",
                value: 2400000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 24,
                column: "GiaNhap",
                value: 2500000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 25,
                column: "GiaNhap",
                value: 2600000m);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 26,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 2700000m, "Puma FlexFocus Lite Modern là mẫu giày nhanh và nhẹ nhất trong dòng PUMA Lite..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 27,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 2800000m, "Giày Puma Skye Clean Distressed là sự kết hợp hoàn hảo giữa thiết kế cổ điển và hơi thở hiện đại..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 28,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 2900000m, "Giày Puma Slipstream Archive Remastered mẫu giày sneaker rất nổi tiếng của Puma..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 29,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3000000m, "Giày Puma Slipstream Everywhere mẫu giày sneaker rất nổi tiếng của Puma..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 30,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3100000m, "Giày Puma Softride Enzo NXT là sự kết hợp hoàn hảo giữa hiệu năng thể thao và phong cách thời trang hiện đại..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 31,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3200000m, "Giày Lacoste L002 Evo là mẫu sneaker hiện đại..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 32,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3300000m, "Giày Lacoste T-Clip Velcro 224 là mẫu giày thời trang..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 33,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3400000m, "Giày Nike Air Jordan 1 High OG – Biểu Tượng Vượt Thời Gian..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 34,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3500000m, "Giày Nike Air Max Nuaxis là đôi giày lý tưởng cho cuộc sống hàng ngày..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 35,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3600000m, "Nike Court Legacy Lift mang đến sự kết hợp hoàn hảo giữa vẻ đẹp cổ điển và phong cách hiện đại..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 36,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3700000m, "Giày Nike Metcon 10 là thế hệ mới nhất trong dòng giày training nổi tiếng của Nike..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 37,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3800000m, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 38,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 3900000m, "Nike Structure 26 – Giày thể thao công nghệ cao..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 39,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 4000000m, "Giày Puma Caven Mix là sự kết hợp hoàn hảo..." });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 40,
                columns: new[] { "GiaNhap", "MoTa" },
                values: new object[] { 4100000m, "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách..." });

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_MaDonHang",
                table: "DanhGias",
                column: "MaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_MaSP",
                table: "DanhGias",
                column: "MaSP");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_UserId",
                table: "DanhGias",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhGias");

            migrationBuilder.AddColumn<string>(
                name: "SizeList",
                table: "SanPhams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "730631f4-6345-4783-a0d5-ecf6027b5eb2", "AQAAAAIAAYagAAAAEJu7T1rKeNzrW+mHU87kLtOcPzBUBvEIaDlCWS80BqHn8jI6eIu+rS24jUbYhkL2/w==", "c124ca23-e851-493e-80ff-c2c39be98957" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4e0a125-1627-4a61-a974-b0d4540aa9fe", "AQAAAAIAAYagAAAAECedl07jork7lgQpSH2/lWU6C+qZS3bFel1PkK3qOzsoXSMXn9TFaKzJNtBioJgZUg==", "f37d8ab7-58d5-4601-8625-80b8264097cb" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 1,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 2,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 3,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 4,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 5,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 6,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 7,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 8,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 9,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 10,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 11,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 12,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 13,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 14,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 15,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 16,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 17,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 18,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 19,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 20,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 21,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 22,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 23,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 24,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 25,
                columns: new[] { "GiaNhap", "SizeList" },
                values: new object[] { 0m, "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 26,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Puma FlexFocus Lite Modern là mẫu giày nhanh và nhẹ nhất trong dòng PUMA Lite, được trang bị công nghệ đệm PUMALITE tiên tiến mang lại sự thoải mái tối đa cho từng bước di chuyển. Với thiết kế hiện đại, form dáng linh hoạt và trọng lượng siêu nhẹ, đây là lựa chọn lý tưởng cho những ai yêu thích phong cách thể thao năng động.\r\n\r\nƯu điểm nổi bật:\r\nCông nghệ PUMALITE Foam: Tạo độ êm ái, giảm chấn hiệu quả và hỗ trợ di chuyển mượt mà.\r\n\r\nThiết kế siêu nhẹ: Mang lại sự linh hoạt, thoải mái suốt cả ngày.\r\n\r\nKiểu dáng hiện đại: Dễ dàng phối hợp với nhiều phong cách thể thao và casual.\r\n\r\nĐế bền chắc, bám tốt: Hỗ trợ vận động hiệu quả trên nhiều bề mặt.\r\n\r\nKhám phá ngay Puma FlexFocus Lite Modern chính hãng tại Myshoes.vn để trải nghiệm sự nhẹ nhàng, thoải mái và tràn đầy năng lượng trong từng bước chạy.\r\n\r\n\r\n\r\nGiày Puma FlexFocus Lite Modern tại Myshoes.vn được phân phối chính hãng. Full box, đầy đủ hóa đơn.", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 27,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Skye Clean Distressed là sự kết hợp hoàn hảo giữa thiết kế cổ điển và hơi thở hiện đại. Với thân giày mang phom dáng thể thao sân đấu truyền thống, các chi tiết khâu nổi bật cùng họa tiết đục lỗ tinh tế tạo nên vẻ ngoài độc đáo", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 28,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Slipstream Archive Remastered mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 29,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Slipstream Everywhere mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 30,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Softride Enzo NXT là sự kết hợp hoàn hảo giữa hiệu năng thể thao và phong cách thời trang hiện đại, kết tinh từ hai dòng nổi tiếng của Puma: Softride và Enzo", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 31,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Lacoste L002 Evo là mẫu sneaker hiện đại được thiết kế dành cho những ai yêu thích sự tinh tế, sang trọng nhưng vẫn muốn giữ phong cách năng động, trẻ trung", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 32,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Lacoste T-Clip Velcro 224 là mẫu giày thời trang của Lacoste lấy cảm hứng thì những năm 80 với thiết kế cổ điển, nhưng vẫn toát nên sang trọng đặc trưng của Lacoste", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 33,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Nike Air Jordan 1 High OG – Biểu Tượng Vượt Thời Gian\r\nNike Air Jordan 1 High OG là đôi giày đã làm nên lịch sử, gắn liền với huyền thoại Michael Jordan từ năm 1985", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 34,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Nike Air Max Nuaxis là đôi giày lý tưởng cho cuộc sống hàng ngày, mang lại cảm giác thoải mái và phong cách hiện đại", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 35,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Nike Court Legacy Lift mang đến sự kết hợp hoàn hảo giữa vẻ đẹp cổ điển và phong cách hiện đại. Với phần đế platform nổi bật, đôi giày tạo điểm nhấn cá tính mà vẫn giữ nguyên sự vừa vặn và thoải mái quen thuộc", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 36,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Nike Metcon 10 là thế hệ mới nhất trong dòng giày training nổi tiếng của Nike, được thiết kế dành cho những người yêu thích tập luyện sức mạnh, crossfit và functional training cường độ cao", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 37,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 38,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Nike Structure 26 – Giày thể thao công nghệ cao, ổn định và êm ái cho mọi hoạt động\r\nNike Structure 26 là mẫu giày thể thao mới nhất nổi bật của Nike trong năm nay, được thiết kế để phục vụ các hoạt động thể chất đa dạng như: chạy bộ, tập gym, đi bộ đường dài hoặc đơn giản là di chuyển hàng ngày", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 39,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh", "[]" });

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 40,
                columns: new[] { "GiaNhap", "MoTa", "SizeList" },
                values: new object[] { 0m, "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương", "[]" });
        }
    }
}
