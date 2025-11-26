using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanGiay.Migrations
{
    /// <inheritdoc />
    public partial class AddChatTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f2fae218-8209-449c-ae5e-e377393f6aea", "AQAAAAIAAYagAAAAEIU9MZZncnehymPp/2Jrs7Zj9A3CX4jMTQzkXLx7TpKjbMFjA09jDSpKR3rH0jHUtA==", "cee5cf64-fa01-463d-b15a-1ceeaa1daacd" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "33333333-3333-3333-3333-333333333333",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9145ad45-e60f-4435-b147-1b7ce91112ed", "AQAAAAIAAYagAAAAEJoE1A+XD6ATmHzT2kSJx4sGgfxdMsEXxQoJEWFSve4++bvy0C6dbSLlxwTSxfBupw==", "379906cc-01fd-4ecf-8953-fd93076e8360" });
        }
    }
}
