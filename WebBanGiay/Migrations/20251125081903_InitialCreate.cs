using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CauHinhs",
                columns: table => new
                {
                    MaCauHinh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GiaTri = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHinhs", x => x.MaCauHinh);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HangGiays",
                columns: table => new
                {
                    MaHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuocGia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangGiays", x => x.MaHang);
                });

            migrationBuilder.CreateTable(
                name: "Loais",
                columns: table => new
                {
                    MaLoai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loais", x => x.MaLoai);
                });

            migrationBuilder.CreateTable(
                name: "ProductSizes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSP = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSizes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DonHangs",
                columns: table => new
                {
                    MaDonHang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayDat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TenNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDTNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChiNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChuAdmin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaVanDon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonViVanChuyen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonHangs", x => x.MaDonHang);
                    table.ForeignKey(
                        name: "FK_DonHangs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SanPhams",
                columns: table => new
                {
                    MaSP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenSP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Gia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GiaNhap = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(MAX)", maxLength: 2147483647, nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuongTon = table.Column<int>(type: "int", nullable: false),
                    MaLoai = table.Column<int>(type: "int", nullable: false),
                    MaHang = table.Column<int>(type: "int", nullable: false),
                    SizeList = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhams", x => x.MaSP);
                    table.ForeignKey(
                        name: "FK_SanPhams_HangGiays_MaHang",
                        column: x => x.MaHang,
                        principalTable: "HangGiays",
                        principalColumn: "MaHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SanPhams_Loais_MaLoai",
                        column: x => x.MaLoai,
                        principalTable: "Loais",
                        principalColumn: "MaLoai",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DonHangLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonHang = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NguoiThucHien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonHangLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DonHangLogs_DonHangs_MaDonHang",
                        column: x => x.MaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "MaDonHang",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonHangs",
                columns: table => new
                {
                    MaCTDH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonHang = table.Column<int>(type: "int", nullable: false),
                    MaSP = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDonHangs", x => x.MaCTDH);
                    table.ForeignKey(
                        name: "FK_ChiTietDonHangs_DonHangs_MaDonHang",
                        column: x => x.MaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "MaDonHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietDonHangs_SanPhams_MaSP",
                        column: x => x.MaSP,
                        principalTable: "SanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GioHangs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SanPhamId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GioHangs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GioHangs_SanPhams_SanPhamId",
                        column: x => x.SanPhamId,
                        principalTable: "SanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "11111111-1111-1111-1111-111111111111", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "22222222-2222-2222-2222-222222222222", 0, "f2fae218-8209-449c-ae5e-e377393f6aea", "admin@myshoes.vn", true, false, null, "ADMIN@MYSHOES.VN", "ADMIN@MYSHOES.VN", "AQAAAAIAAYagAAAAEIU9MZZncnehymPp/2Jrs7Zj9A3CX4jMTQzkXLx7TpKjbMFjA09jDSpKR3rH0jHUtA==", "0123456789", false, "cee5cf64-fa01-463d-b15a-1ceeaa1daacd", false, "admin@myshoes.vn" },
                    { "33333333-3333-3333-3333-333333333333", 0, "9145ad45-e60f-4435-b147-1b7ce91112ed", "nhatminh@gmail.com", true, false, null, "NHATMINH@GMAIL.COM", "NHATMINH", "AQAAAAIAAYagAAAAEJoE1A+XD6ATmHzT2kSJx4sGgfxdMsEXxQoJEWFSve4++bvy0C6dbSLlxwTSxfBupw==", "0987654321", false, "379906cc-01fd-4ecf-8953-fd93076e8360", false, "nhatminh" }
                });

            migrationBuilder.InsertData(
                table: "HangGiays",
                columns: new[] { "MaHang", "QuocGia", "TenHang" },
                values: new object[,]
                {
                    { 1, "Đức", "Adidas" },
                    { 2, "Mỹ", "Nike" },
                    { 3, "Đức", "Puma" }
                });

            migrationBuilder.InsertData(
                table: "Loais",
                columns: new[] { "MaLoai", "TenLoai" },
                values: new object[,]
                {
                    { 1, "Giày thể thao" },
                    { 2, "Giày chạy bộ" },
                    { 3, "Giày sneaker" }
                });

            migrationBuilder.InsertData(
                table: "ProductSizes",
                columns: new[] { "Id", "MaSP", "Size", "SoLuong" },
                values: new object[,]
                {
                    { 1, 1, "35", 25 },
                    { 2, 1, "36", 25 },
                    { 3, 1, "37", 25 },
                    { 4, 1, "38", 25 },
                    { 5, 1, "39", 25 },
                    { 6, 1, "40", 25 },
                    { 7, 1, "41", 25 },
                    { 8, 1, "42", 25 },
                    { 9, 2, "35", 25 },
                    { 10, 2, "36", 25 },
                    { 11, 2, "37", 25 },
                    { 12, 2, "38", 25 },
                    { 13, 2, "39", 25 },
                    { 14, 2, "40", 25 },
                    { 15, 2, "41", 25 },
                    { 16, 2, "42", 25 },
                    { 17, 3, "35", 25 },
                    { 18, 3, "36", 25 },
                    { 19, 3, "37", 25 },
                    { 20, 3, "38", 25 },
                    { 21, 3, "39", 25 },
                    { 22, 3, "40", 25 },
                    { 23, 3, "41", 25 },
                    { 24, 3, "42", 25 },
                    { 25, 4, "35", 25 },
                    { 26, 4, "36", 25 },
                    { 27, 4, "37", 25 },
                    { 28, 4, "38", 25 },
                    { 29, 4, "39", 25 },
                    { 30, 4, "40", 25 },
                    { 31, 4, "41", 25 },
                    { 32, 4, "42", 25 },
                    { 33, 5, "35", 25 },
                    { 34, 5, "36", 25 },
                    { 35, 5, "37", 25 },
                    { 36, 5, "38", 25 },
                    { 37, 5, "39", 25 },
                    { 38, 5, "40", 25 },
                    { 39, 5, "41", 25 },
                    { 40, 5, "42", 25 },
                    { 41, 6, "35", 25 },
                    { 42, 6, "36", 25 },
                    { 43, 6, "37", 25 },
                    { 44, 6, "38", 25 },
                    { 45, 6, "39", 25 },
                    { 46, 6, "40", 25 },
                    { 47, 6, "41", 25 },
                    { 48, 6, "42", 25 },
                    { 49, 7, "35", 25 },
                    { 50, 7, "36", 25 },
                    { 51, 7, "37", 25 },
                    { 52, 7, "38", 25 },
                    { 53, 7, "39", 25 },
                    { 54, 7, "40", 25 },
                    { 55, 7, "41", 25 },
                    { 56, 7, "42", 25 },
                    { 57, 8, "35", 25 },
                    { 58, 8, "36", 25 },
                    { 59, 8, "37", 25 },
                    { 60, 8, "38", 25 },
                    { 61, 8, "39", 25 },
                    { 62, 8, "40", 25 },
                    { 63, 8, "41", 25 },
                    { 64, 8, "42", 25 },
                    { 65, 9, "35", 25 },
                    { 66, 9, "36", 25 },
                    { 67, 9, "37", 25 },
                    { 68, 9, "38", 25 },
                    { 69, 9, "39", 25 },
                    { 70, 9, "40", 25 },
                    { 71, 9, "41", 25 },
                    { 72, 9, "42", 25 },
                    { 73, 10, "35", 25 },
                    { 74, 10, "36", 25 },
                    { 75, 10, "37", 25 },
                    { 76, 10, "38", 25 },
                    { 77, 10, "39", 25 },
                    { 78, 10, "40", 25 },
                    { 79, 10, "41", 25 },
                    { 80, 10, "42", 25 },
                    { 81, 11, "35", 25 },
                    { 82, 11, "36", 25 },
                    { 83, 11, "37", 25 },
                    { 84, 11, "38", 25 },
                    { 85, 11, "39", 25 },
                    { 86, 11, "40", 25 },
                    { 87, 11, "41", 25 },
                    { 88, 11, "42", 25 },
                    { 89, 12, "35", 25 },
                    { 90, 12, "36", 25 },
                    { 91, 12, "37", 25 },
                    { 92, 12, "38", 25 },
                    { 93, 12, "39", 25 },
                    { 94, 12, "40", 25 },
                    { 95, 12, "41", 25 },
                    { 96, 12, "42", 25 },
                    { 97, 13, "35", 25 },
                    { 98, 13, "36", 25 },
                    { 99, 13, "37", 25 },
                    { 100, 13, "38", 25 },
                    { 101, 13, "39", 25 },
                    { 102, 13, "40", 25 },
                    { 103, 13, "41", 25 },
                    { 104, 13, "42", 25 },
                    { 105, 14, "35", 25 },
                    { 106, 14, "36", 25 },
                    { 107, 14, "37", 25 },
                    { 108, 14, "38", 25 },
                    { 109, 14, "39", 25 },
                    { 110, 14, "40", 25 },
                    { 111, 14, "41", 25 },
                    { 112, 14, "42", 25 },
                    { 113, 15, "35", 25 },
                    { 114, 15, "36", 25 },
                    { 115, 15, "37", 25 },
                    { 116, 15, "38", 25 },
                    { 117, 15, "39", 25 },
                    { 118, 15, "40", 25 },
                    { 119, 15, "41", 25 },
                    { 120, 15, "42", 25 },
                    { 121, 16, "35", 25 },
                    { 122, 16, "36", 25 },
                    { 123, 16, "37", 25 },
                    { 124, 16, "38", 25 },
                    { 125, 16, "39", 25 },
                    { 126, 16, "40", 25 },
                    { 127, 16, "41", 25 },
                    { 128, 16, "42", 25 },
                    { 129, 17, "35", 25 },
                    { 130, 17, "36", 25 },
                    { 131, 17, "37", 25 },
                    { 132, 17, "38", 25 },
                    { 133, 17, "39", 25 },
                    { 134, 17, "40", 25 },
                    { 135, 17, "41", 25 },
                    { 136, 17, "42", 25 },
                    { 137, 18, "35", 25 },
                    { 138, 18, "36", 25 },
                    { 139, 18, "37", 25 },
                    { 140, 18, "38", 25 },
                    { 141, 18, "39", 25 },
                    { 142, 18, "40", 25 },
                    { 143, 18, "41", 25 },
                    { 144, 18, "42", 25 },
                    { 145, 19, "35", 25 },
                    { 146, 19, "36", 25 },
                    { 147, 19, "37", 25 },
                    { 148, 19, "38", 25 },
                    { 149, 19, "39", 25 },
                    { 150, 19, "40", 25 },
                    { 151, 19, "41", 25 },
                    { 152, 19, "42", 25 },
                    { 153, 20, "35", 25 },
                    { 154, 20, "36", 25 },
                    { 155, 20, "37", 25 },
                    { 156, 20, "38", 25 },
                    { 157, 20, "39", 25 },
                    { 158, 20, "40", 25 },
                    { 159, 20, "41", 25 },
                    { 160, 20, "42", 25 },
                    { 161, 21, "37", 20 },
                    { 162, 21, "38", 20 },
                    { 163, 21, "39", 20 },
                    { 164, 21, "40", 20 },
                    { 165, 21, "41", 20 },
                    { 166, 21, "42", 20 },
                    { 167, 22, "37", 20 },
                    { 168, 22, "38", 20 },
                    { 169, 22, "39", 20 },
                    { 170, 22, "40", 20 },
                    { 171, 22, "41", 20 },
                    { 172, 22, "42", 20 },
                    { 173, 23, "37", 20 },
                    { 174, 23, "38", 20 },
                    { 175, 23, "39", 20 },
                    { 176, 23, "40", 20 },
                    { 177, 23, "41", 20 },
                    { 178, 23, "42", 20 },
                    { 179, 24, "37", 20 },
                    { 180, 24, "38", 20 },
                    { 181, 24, "39", 20 },
                    { 182, 24, "40", 20 },
                    { 183, 24, "41", 20 },
                    { 184, 24, "42", 20 },
                    { 185, 25, "37", 20 },
                    { 186, 25, "38", 20 },
                    { 187, 25, "39", 20 },
                    { 188, 25, "40", 20 },
                    { 189, 25, "41", 20 },
                    { 190, 25, "42", 20 },
                    { 191, 26, "37", 20 },
                    { 192, 26, "38", 20 },
                    { 193, 26, "39", 20 },
                    { 194, 26, "40", 20 },
                    { 195, 26, "41", 20 },
                    { 196, 26, "42", 20 },
                    { 197, 27, "37", 20 },
                    { 198, 27, "38", 20 },
                    { 199, 27, "39", 20 },
                    { 200, 27, "40", 20 },
                    { 201, 27, "41", 20 },
                    { 202, 27, "42", 20 },
                    { 203, 28, "37", 20 },
                    { 204, 28, "38", 20 },
                    { 205, 28, "39", 20 },
                    { 206, 28, "40", 20 },
                    { 207, 28, "41", 20 },
                    { 208, 28, "42", 20 },
                    { 209, 29, "37", 20 },
                    { 210, 29, "38", 20 },
                    { 211, 29, "39", 20 },
                    { 212, 29, "40", 20 },
                    { 213, 29, "41", 20 },
                    { 214, 29, "42", 20 },
                    { 215, 30, "37", 20 },
                    { 216, 30, "38", 20 },
                    { 217, 30, "39", 20 },
                    { 218, 30, "40", 20 },
                    { 219, 30, "41", 20 },
                    { 220, 30, "42", 20 },
                    { 221, 31, "37", 20 },
                    { 222, 31, "38", 20 },
                    { 223, 31, "39", 20 },
                    { 224, 31, "40", 20 },
                    { 225, 31, "41", 20 },
                    { 226, 31, "42", 20 },
                    { 227, 32, "37", 20 },
                    { 228, 32, "38", 20 },
                    { 229, 32, "39", 20 },
                    { 230, 32, "40", 20 },
                    { 231, 32, "41", 20 },
                    { 232, 32, "42", 20 },
                    { 233, 33, "37", 20 },
                    { 234, 33, "38", 20 },
                    { 235, 33, "39", 20 },
                    { 236, 33, "40", 20 },
                    { 237, 33, "41", 20 },
                    { 238, 33, "42", 20 },
                    { 239, 34, "37", 20 },
                    { 240, 34, "38", 20 },
                    { 241, 34, "39", 20 },
                    { 242, 34, "40", 20 },
                    { 243, 34, "41", 20 },
                    { 244, 34, "42", 20 },
                    { 245, 35, "37", 20 },
                    { 246, 35, "38", 20 },
                    { 247, 35, "39", 20 },
                    { 248, 35, "40", 20 },
                    { 249, 35, "41", 20 },
                    { 250, 35, "42", 20 },
                    { 251, 36, "37", 20 },
                    { 252, 36, "38", 20 },
                    { 253, 36, "39", 20 },
                    { 254, 36, "40", 20 },
                    { 255, 36, "41", 20 },
                    { 256, 36, "42", 20 },
                    { 257, 37, "37", 20 },
                    { 258, 37, "38", 20 },
                    { 259, 37, "39", 20 },
                    { 260, 37, "40", 20 },
                    { 261, 37, "41", 20 },
                    { 262, 37, "42", 20 },
                    { 263, 38, "37", 20 },
                    { 264, 38, "38", 20 },
                    { 265, 38, "39", 20 },
                    { 266, 38, "40", 20 },
                    { 267, 38, "41", 20 },
                    { 268, 38, "42", 20 },
                    { 269, 39, "37", 20 },
                    { 270, 39, "38", 20 },
                    { 271, 39, "39", 20 },
                    { 272, 39, "40", 20 },
                    { 273, 39, "41", 20 },
                    { 274, 39, "42", 20 },
                    { 275, 40, "37", 20 },
                    { 276, 40, "38", 20 },
                    { 277, 40, "39", 20 },
                    { 278, 40, "40", 20 },
                    { 279, 40, "41", 20 },
                    { 280, 40, "42", 20 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "11111111-1111-1111-1111-111111111111", "22222222-2222-2222-2222-222222222222" });

            migrationBuilder.InsertData(
                table: "DonHangs",
                columns: new[] { "MaDonHang", "DiaChiNguoiNhan", "DonViVanChuyen", "GhiChuAdmin", "MaVanDon", "NgayDat", "PaymentMethod", "SDTNguoiNhan", "TenNguoiNhan", "TongTien", "TrangThai", "UserId" },
                values: new object[] { 1, null, null, null, null, new DateTime(2025, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thanh toán khi nhận hàng", null, null, 7500000m, "Hoàn thành", "33333333-3333-3333-3333-333333333333" });

            migrationBuilder.InsertData(
                table: "SanPhams",
                columns: new[] { "MaSP", "Gia", "GiaNhap", "HinhAnh", "MaHang", "MaLoai", "MoTa", "SizeList", "SoLuongTon", "TenSP" },
                values: new object[,]
                {
                    { 1, 3500000m, 0m, "/image/Adidas/adidas_Duramo_Nu.jpg", 1, 1, "adidas Duramo – Gọn Nhẹ, Linh Hoạt, Chuẩn Phong Cách Năng Động", "[]", 350, "Adidas Duramo Nữ" },
                    { 2, 3600000m, 0m, "/image/Adidas/adidas_Grand_Court_Base.jpg", 1, 1, "Giày adidas Grand Court Base 2.0 phiên bản nâng cấp rất được ưu chuộng của dòng Grand Court Base", "[]", 500, "Adidas Grand Court Base" },
                    { 3, 3700000m, 0m, "/image/Adidas/adidas_Ultrarun.jpg", 1, 2, "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn", "[]", 1000, "Adidas Ultrarun Nam Trắng " },
                    { 4, 3800000m, 0m, "/image/Adidas/giay-adidas-adizero-nu-hong.jpg", 1, 2, "Adidas Adizero SL 2 là đôi giày chạy bộ siêu nhẹ, được thiết kế cho những vận động viên yêu thích tốc độ và sự linh hoạt mỗi ngày", "[]", 850, "Adidas Adizero Nữ" },
                    { 5, 3900000m, 0m, "/image/Adidas/giay-adidas-breaknet-3-nam.jpg", 1, 3, "Giày Adidas Breaknet là sự kết hợp hoàn hảo giữa phong cách thể thao cổ điển và tinh thần hiện đại, mang đến vẻ ngoài năng động, trẻ trung và đậm chất đường phố", "[]", 100, "Adidas Breakent Nam" },
                    { 6, 4000000m, 0m, "/image/Adidas/giay-adidas-duramo-speed-nam.jpg", 1, 3, "Giày adidas Duramo Speed là mẫu giày thể thao vừa ra mắt của adidas có thiết kế đẹp, công nghệ cao phù hợp cho tất cả mọi người", "[]", 1278, "Adidas Duramo Speed Nam" },
                    { 7, 4100000m, 0m, "/images/Adidas/giay-adidas-galaxy-7-nu.jpg", 1, 1, "Adidas Galaxy 7 là đôi giày thể thao lý tưởng dành cho những ai muốn chinh phục từng bước chạy với sự thoải mái và hỗ trợ vượt trội", "[]", 800, "Adidas Galaxy Nữ" },
                    { 8, 4200000m, 0m, "/image/Adidas/giay-adidas-jogit-nam.jpg", 1, 2, "Giày Adidas Jogit là mẫu giày thể thao đa dụng, được thiết kế để mang lại sự thoải mái tối đa cho cả vận động và sinh hoạt hằng ngày", "[]", 750, "Adidas Jogit Nam" },
                    { 9, 4300000m, 0m, "/image/Adidas/giay-adidas-pureboost-5-nam.jpg", 1, 3, "Adidas Pureboost 5 là đôi giày thể thao lý tưởng cho cả ngày năng động, từ chạy bộ buổi sáng đến các hoạt động thường nhật", "[]", 80, "Adidas Pureboost Nam" },
                    { 10, 4400000m, 0m, "/image/Adidas/giay-adidas-ultrarun-5-nam.jpg", 1, 1, "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn", "[]", 850, "Adidas Ultrarun Nam Đen" },
                    { 11, 4000000m, 0m, "/images/Nike/giay-nike-pegasus-nu.jpg", 2, 1, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay", "[]", 150, "Nike Pegausus Nữ" },
                    { 12, 4100000m, 0m, "/image/Nike/Nike_Air_Max_Alpha_Nam.jpg", 2, 1, "Nike Air Max Alpha Trainer 6 là đôi giày lý tưởng cho những buổi tập luyện cường độ cao, kết hợp hoàn hảo giữa độ bền và sự thoải mái", "[]", 800, "Nike Air Max Alpha Nam" },
                    { 13, 4200000m, 0m, "/image/Nike/Nike_Air_Max_Ap_Nu.jpg", 2, 2, "Giày Nike Air Max AP là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại", "[]", 705, "Nike Air Max Ap Nữ" },
                    { 14, 4300000m, 0m, "/image/Nike/Nike_Air_Max_Command_Nam.jpg", 2, 2, "Giày nam Nike Air Max Command là một trong những sản phẩm kinh điển của hãng thể thao Nike, trải qua gần 30 năm lịch sử Nike Air Max Command đã làm say đắm hàng triệu người yêu giày trên thế giới", "[]", 100, "Nike Air Max Command Nam" },
                    { 15, 4400000m, 0m, "/image/Nike/Nike_Air_Max_Intrlk_Nu.jpg", 2, 3, "Giày Nike Air Max INTRLK là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại", "[]", 80, "Nike Air Max Intrlk Nữ" },
                    { 16, 4500000m, 0m, "/image/Nike/Nike_Pegasus_41Nam.jpg", 2, 3, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay", "[]", 100, "Nike Pegasus Nam" },
                    { 17, 4600000m, 0m, "/image/Nike/Nike_Reactx_Insinty_Nu.jpg", 2, 1, "Giày Nike ReactX Infinity 4  là siêu phẩm giày thể thao cao cấp nhất của Nike trong năm nay, một mẫu giày khiến bạn không thể rời mắt khi nhìn thấy nó ở bất cứ nơi đâu", "[]", 50, "Nike Reactx Insinty Nữ" },
                    { 18, 4700000m, 0m, "/image/Nike/Nike_Run_Defy_Nu.jpg", 2, 2, "Nike Run Defy là đôi giày thể thao dành cho những ai muốn tự định hình phong cách và tốc độ của riêng mình", "[]", 100, "Nike Run Defy Nữ" },
                    { 19, 4800000m, 0m, "/image/Nike/Nike_Vome18_Nam.jpg", 2, 3, "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại", "[]", 50, "Nike Vome18 Nam" },
                    { 20, 4900000m, 0m, "/image/Nike/Nike_Vomero_Nu.jpg", 2, 1, "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại", "[]", 12, "Nike Vomero Nữ" },
                    { 21, 3200000m, 0m, "/image/Puma/giay-puma-caven-2-0-lux-sd-nam.jpg", 3, 1, "Giày Puma Caven mẫu giày cổ điển được phát triển từ những năm 1980 của Puma. Chất liệu da cao cấp và đế cao su bền bỉ chắc chắn sẽ làm hài lòng những khách hàng khó tính nhất", "[]", 100, "Puma Caven Nam " },
                    { 22, 3300000m, 0m, "/image/Puma/giay-puma-caven-mix-nam.jpg", 3, 1, "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh", "[]", 25, "Puma Caven Mix Nam " },
                    { 23, 3400000m, 0m, "/image/Puma/giay-puma-caven-mix-nu.jpg", 3, 2, "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng", "[]", 150, "Puma Caven Mix Nữ " },
                    { 24, 3500000m, 0m, "/image/Puma/giay-puma-cilia-mode-coquett-nu.jpg", 3, 2, "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương", "[]", 100, "Puma Cilia Nữ" },
                    { 25, 3600000m, 0m, "/image/Puma/giay-puma-electrify-nitro-4-nam.jpg", 3, 3, "Giày Puma Electrify NITRO™ 4 – Năng Lượng Bùng Nổ, Êm Ái Mỗi Bước Chạy\r\nPuma Electrify NITRO™ 4 được thiết kế để mang đến trải nghiệm chạy bộ nhẹ nhàng, linh hoạt và đầy sức bật", "[]", 50, "Puma Electrify Nam" },
                    { 26, 3700000m, 0m, "/image/Puma/giay-puma-flexfocus-lite-modern-nam.jpg", 3, 3, "Puma FlexFocus Lite Modern là mẫu giày nhanh và nhẹ nhất trong dòng PUMA Lite, được trang bị công nghệ đệm PUMALITE tiên tiến mang lại sự thoải mái tối đa cho từng bước di chuyển. Với thiết kế hiện đại, form dáng linh hoạt và trọng lượng siêu nhẹ, đây là lựa chọn lý tưởng cho những ai yêu thích phong cách thể thao năng động.\r\n\r\nƯu điểm nổi bật:\r\nCông nghệ PUMALITE Foam: Tạo độ êm ái, giảm chấn hiệu quả và hỗ trợ di chuyển mượt mà.\r\n\r\nThiết kế siêu nhẹ: Mang lại sự linh hoạt, thoải mái suốt cả ngày.\r\n\r\nKiểu dáng hiện đại: Dễ dàng phối hợp với nhiều phong cách thể thao và casual.\r\n\r\nĐế bền chắc, bám tốt: Hỗ trợ vận động hiệu quả trên nhiều bề mặt.\r\n\r\nKhám phá ngay Puma FlexFocus Lite Modern chính hãng tại Myshoes.vn để trải nghiệm sự nhẹ nhàng, thoải mái và tràn đầy năng lượng trong từng bước chạy.\r\n\r\n\r\n\r\nGiày Puma FlexFocus Lite Modern tại Myshoes.vn được phân phối chính hãng. Full box, đầy đủ hóa đơn.", "[]", 80, "Puma Fiexfocus Nam" },
                    { 27, 3800000m, 0m, "/image/Puma/giay-puma-skye-clean-distressed-nu.jpg", 3, 1, "Giày Puma Skye Clean Distressed là sự kết hợp hoàn hảo giữa thiết kế cổ điển và hơi thở hiện đại. Với thân giày mang phom dáng thể thao sân đấu truyền thống, các chi tiết khâu nổi bật cùng họa tiết đục lỗ tinh tế tạo nên vẻ ngoài độc đáo", "[]", 20, "Puma Skye Clean Distressed Nữ" },
                    { 28, 3900000m, 0m, "/image/Puma/giay-puma-slipstream-archie-remastered-nam.jpg", 3, 2, "Giày Puma Slipstream Archive Remastered mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt", "[]", 15, "Puma Slipstream Archive Nam" },
                    { 29, 4000000m, 0m, "/image/Puma/giay-puma-slipstream-everywhere-nam-nu.jpg", 3, 3, "Giày Puma Slipstream Everywhere mẫu giày sneaker rất nổi tiếng của Puma, thiết kế cổ điển nhưng đẹp và không bao giờ lo lỗi mốt", "[]", 200, "Puma Slipstream Everywhere" },
                    { 30, 4100000m, 0m, "/image/Puma/giay-puma-softride-enzo-nxt-nu.jpg", 3, 1, "Giày Puma Softride Enzo NXT là sự kết hợp hoàn hảo giữa hiệu năng thể thao và phong cách thời trang hiện đại, kết tinh từ hai dòng nổi tiếng của Puma: Softride và Enzo", "[]", 75, "Puma Softride Enzo Nữ" },
                    { 31, 4200000m, 0m, "/image/TheThao/giay-lacoste-I002-evo-nu.jpg", 1, 1, "Giày Lacoste L002 Evo là mẫu sneaker hiện đại được thiết kế dành cho những ai yêu thích sự tinh tế, sang trọng nhưng vẫn muốn giữ phong cách năng động, trẻ trung", "[]", 25, "Lacoste Evo Nữ " },
                    { 32, 4300000m, 0m, "/image/TheThao/giay-lacoste-t-clip-224-leather-nam.jpg", 2, 2, "Giày Lacoste T-Clip Velcro 224 là mẫu giày thời trang của Lacoste lấy cảm hứng thì những năm 80 với thiết kế cổ điển, nhưng vẫn toát nên sang trọng đặc trưng của Lacoste", "[]", 12, "Lacoste Clip Leather Nam" },
                    { 33, 4400000m, 0m, "/image/TheThao/giay-nike-air-jordan-1-high-og-nam.jpg", 3, 3, "Giày Nike Air Jordan 1 High OG – Biểu Tượng Vượt Thời Gian\r\nNike Air Jordan 1 High OG là đôi giày đã làm nên lịch sử, gắn liền với huyền thoại Michael Jordan từ năm 1985", "[]", 350, "Nike Air Jordan Nam " },
                    { 34, 4500000m, 0m, "/image/TheThao/giay-nike-air-max-nuaxis-nu.jpg", 1, 2, "Giày Nike Air Max Nuaxis là đôi giày lý tưởng cho cuộc sống hàng ngày, mang lại cảm giác thoải mái và phong cách hiện đại", "[]", 55, "Nike Air Max Nuaxis Nữ " },
                    { 35, 4600000m, 0m, "/image/TheThao/giay-nike-court-legacy-lift-nu.jpg", 2, 3, "Nike Court Legacy Lift mang đến sự kết hợp hoàn hảo giữa vẻ đẹp cổ điển và phong cách hiện đại. Với phần đế platform nổi bật, đôi giày tạo điểm nhấn cá tính mà vẫn giữ nguyên sự vừa vặn và thoải mái quen thuộc", "[]", 30, "Nike Court Legacy Nữ " },
                    { 36, 4700000m, 0m, "/image/TheThao/giay-nike-metcon-10-nam.jpg", 3, 1, "Giày Nike Metcon 10 là thế hệ mới nhất trong dòng giày training nổi tiếng của Nike, được thiết kế dành cho những người yêu thích tập luyện sức mạnh, crossfit và functional training cường độ cao", "[]", 77, "Nike Metcon Nam " },
                    { 37, 4800000m, 0m, "/image/TheThao/giay-nike-pegasus-41-nu.jpg", 1, 3, "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay", "[]", 15, "Nike Pegasus Nữ " },
                    { 38, 4900000m, 0m, "/image/TheThao/giay-nike-structure-26-nam.jpg", 2, 1, "Nike Structure 26 – Giày thể thao công nghệ cao, ổn định và êm ái cho mọi hoạt động\r\nNike Structure 26 là mẫu giày thể thao mới nhất nổi bật của Nike trong năm nay, được thiết kế để phục vụ các hoạt động thể chất đa dạng như: chạy bộ, tập gym, đi bộ đường dài hoặc đơn giản là di chuyển hàng ngày", "[]", 250, "Nike Structure Nam" },
                    { 39, 5000000m, 0m, "/image/TheThao/giay-puma-caven-mix-nam.jpg", 3, 2, "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh", "[]", 200, "Puma Caven Mix Nam " },
                    { 40, 5100000m, 0m, "/image/TheThao/giay-puma-cilia-mode-coquett-nu.jpg", 1, 1, "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương", "[]", 1200, "Puma Cilia Mode Coquett Nữ " }
                });

            migrationBuilder.InsertData(
                table: "ChiTietDonHangs",
                columns: new[] { "MaCTDH", "DonGia", "MaDonHang", "MaSP", "SoLuong" },
                values: new object[,]
                {
                    { 1, 3500000m, 1, 1, 1 },
                    { 2, 4000000m, 1, 2, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHangs_MaDonHang",
                table: "ChiTietDonHangs",
                column: "MaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHangs_MaSP",
                table: "ChiTietDonHangs",
                column: "MaSP");

            migrationBuilder.CreateIndex(
                name: "IX_DonHangLogs_MaDonHang",
                table: "DonHangLogs",
                column: "MaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_UserId",
                table: "DonHangs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GioHangs_SanPhamId",
                table: "GioHangs",
                column: "SanPhamId");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_MaHang",
                table: "SanPhams",
                column: "MaHang");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_MaLoai",
                table: "SanPhams",
                column: "MaLoai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CauHinhs");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "ChiTietDonHangs");

            migrationBuilder.DropTable(
                name: "DonHangLogs");

            migrationBuilder.DropTable(
                name: "GioHangs");

            migrationBuilder.DropTable(
                name: "ProductSizes");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "DonHangs");

            migrationBuilder.DropTable(
                name: "SanPhams");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "HangGiays");

            migrationBuilder.DropTable(
                name: "Loais");
        }
    }
}
