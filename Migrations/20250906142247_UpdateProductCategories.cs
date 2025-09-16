using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace dotnet_store.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Aktif", "Anasayfa", "Image", "KategoriId", "Name", "Price" },
                values: new object[,]
                {
                    { 13, true, true, "img4.png", 1, "HP Pavilion Gaming", 35999.00m },
                    { 14, true, true, "img5.png", 1, "Dell XPS 15", 55999.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Aktif", "Anasayfa", "Image", "KategoriId", "Name", "Price" },
                values: new object[,]
                {
                    { 6, true, true, "img2.png", 2, "Xiaomi 14 Pro", 38999.00m },
                    { 12, true, true, "img1.png", 4, "Corsair 32GB DDR5 RAM", 5999.00m }
                });
        }
    }
}
