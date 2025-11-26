using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLoai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Loais",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
                table: "Loais",
                keyColumn: "MaLoai",
                keyValue: 1,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "Loais",
                keyColumn: "MaLoai",
                keyValue: 2,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "Loais",
                keyColumn: "MaLoai",
                keyValue: 3,
                column: "IsActive",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Loais");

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
        }
    }
}
