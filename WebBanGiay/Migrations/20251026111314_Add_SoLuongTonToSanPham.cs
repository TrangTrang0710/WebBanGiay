using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class Add_SoLuongTonToSanPham : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoLuongTon",
                table: "SanPhams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "DonHangs",
                keyColumn: "MaDonHang",
                keyValue: 1,
                column: "NgayDat",
                value: new DateTime(2025, 10, 26, 18, 13, 9, 575, DateTimeKind.Local).AddTicks(6375));

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 1,
                column: "SoLuongTon",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 2,
                column: "SoLuongTon",
                value: 0);

            migrationBuilder.UpdateData(
                table: "SanPhams",
                keyColumn: "MaSP",
                keyValue: 3,
                column: "SoLuongTon",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongTon",
                table: "SanPhams");

            migrationBuilder.UpdateData(
                table: "DonHangs",
                keyColumn: "MaDonHang",
                keyValue: 1,
                column: "NgayDat",
                value: new DateTime(2025, 10, 26, 16, 43, 16, 839, DateTimeKind.Local).AddTicks(2422));
        }
    }
}
