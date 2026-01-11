using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodMasterPOS.Migrations
{
    /// <inheritdoc />
    public partial class AddBanSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Bans",
                columns: new[] { "MaBan", "TenBan", "TrangThai", "ViTri" },
                values: new object[,]
                {
                    { "A1", "Bàn A1", "Trống", "Khu A" },
                    { "A2", "Bàn A2", "Trống", "Khu A" },
                    { "A3", "Bàn A3", "Trống", "Khu A" },
                    { "A4", "Bàn A4", "Trống", "Khu A" },
                    { "A5", "Bàn A5", "Trống", "Khu A" },
                    { "B1", "Bàn B1", "Trống", "Khu B" },
                    { "B2", "Bàn B2", "Trống", "Khu B" },
                    { "B3", "Bàn B3", "Trống", "Khu B" },
                    { "B4", "Bàn B4", "Trống", "Khu B" },
                    { "B5", "Bàn B5", "Trống", "Khu B" },
                    { "C1", "Bàn C1", "Trống", "Khu C" },
                    { "C2", "Bàn C2", "Trống", "Khu C" },
                    { "C3", "Bàn C3", "Trống", "Khu C" },
                    { "C4", "Bàn C4", "Trống", "Khu C" },
                    { "C5", "Bàn C5", "Trống", "Khu C" },
                    { "D1", "Bàn D1", "Trống", "Khu D" },
                    { "D2", "Bàn D2", "Trống", "Khu D" },
                    { "D3", "Bàn D3", "Trống", "Khu D" },
                    { "D4", "Bàn D4", "Trống", "Khu D" },
                    { "D5", "Bàn D5", "Trống", "Khu D" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "A1");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "A2");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "A3");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "A4");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "A5");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "B1");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "B2");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "B3");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "B4");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "B5");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "C1");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "C2");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "C3");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "C4");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "C5");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "D1");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "D2");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "D3");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "D4");

            migrationBuilder.DeleteData(
                table: "Bans",
                keyColumn: "MaBan",
                keyValue: "D5");
        }
    }
}
