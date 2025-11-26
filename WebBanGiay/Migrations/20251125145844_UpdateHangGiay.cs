using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHangGiay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "HangGiays",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Logo",
                table: "HangGiays",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bb5baded-0159-4c96-bf13-081b9d511cb1", "AQAAAAIAAYagAAAAEAmLOeGd+er5WYptYB9qW9SBapkisQ9wg3QieXR1kXyivDhVE88NJR2tqM5Jfi2ZuQ==", "6bb0ccd3-2b43-4a2b-b6f8-5b5fc5648256" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2eb1a9f8-a6f2-4797-bfb5-6f6e0b76fbcd", "AQAAAAIAAYagAAAAEGMkOrz6k0MYHTa9ZS2Wm1nRP8IG2jTBg+WuzBaGL4X00Wqqnr9U+3pCv/U+YWljhQ==", "eae135fe-c0f0-45e1-8d30-247ce141b56e" });

            migrationBuilder.UpdateData(
                table: "HangGiays",
                keyColumn: "MaHang",
                keyValue: 1,
                columns: new[] { "IsActive", "Logo" },
                values: new object[] { true, null });

            migrationBuilder.UpdateData(
                table: "HangGiays",
                keyColumn: "MaHang",
                keyValue: 2,
                columns: new[] { "IsActive", "Logo" },
                values: new object[] { true, null });

            migrationBuilder.UpdateData(
                table: "HangGiays",
                keyColumn: "MaHang",
                keyValue: 3,
                columns: new[] { "IsActive", "Logo" },
                values: new object[] { true, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "HangGiays");

            migrationBuilder.DropColumn(
                name: "Logo",
                table: "HangGiays");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f1c19ab4-e481-4ff7-9313-804ecc4a5b79", "AQAAAAIAAYagAAAAEACZwCR+Y1FvkXQE80umNJZ35yYaWj7uLr8ZsMyBf0UcuZl3Jlugu/gSdUGYwoLUKA==", "7668afff-865b-43e7-aa14-56418f0fd579" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "90351411-c8c8-49c1-966f-19b4f4f69918", "AQAAAAIAAYagAAAAEG5MnEnmMtfsIxyujbsbcHqzvT4BBmuM77ywWmzGhPaVbAyTfDdLREiffaHNucXoxw==", "49a2e699-5ab4-4dc3-9802-45f674032e51" });
        }
    }
}
