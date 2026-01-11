using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodMasterPOS.Migrations
{
    /// <inheritdoc />
    public partial class AddNguyenLieuSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "NguyenLieus",
                columns: new[] { "MaNguyenLieu", "DonViTinh", "GiaNhap", "TenNguyenLieu" },
                values: new object[,]
                {
                    { "NL001", "kg", 20000m, "Đường" },
                    { "NL002", "kg", 10000m, "Muối" },
                    { "NL003", "quả", 3500m, "Trứng" },
                    { "NL004", "kg", 18000m, "Bột mì" },
                    { "NL005", "lít", 25000m, "Sữa tươi" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NguyenLieus",
                keyColumn: "MaNguyenLieu",
                keyValue: "NL001");

            migrationBuilder.DeleteData(
                table: "NguyenLieus",
                keyColumn: "MaNguyenLieu",
                keyValue: "NL002");

            migrationBuilder.DeleteData(
                table: "NguyenLieus",
                keyColumn: "MaNguyenLieu",
                keyValue: "NL003");

            migrationBuilder.DeleteData(
                table: "NguyenLieus",
                keyColumn: "MaNguyenLieu",
                keyValue: "NL004");

            migrationBuilder.DeleteData(
                table: "NguyenLieus",
                keyColumn: "MaNguyenLieu",
                keyValue: "NL005");
        }
    }
}
