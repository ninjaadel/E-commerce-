using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace dotnet_store.Migrations
{
    /// <inheritdoc />
    public partial class AddSliderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KategoriAdi = table.Column<string>(type: "TEXT", nullable: true),
                    Url = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sliders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ResimUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    Index = table.Column<int>(type: "INTEGER", nullable: false),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sliders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: true),
                    Anasayfa = table.Column<bool>(type: "INTEGER", nullable: false),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    KategoriId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "KategoriAdi", "Url" },
                values: new object[,]
                {
                    { 1, "Laptop", "laptop" },
                    { 2, "Telefon", "telefon" },
                    { 3, "Aksesuar", "aksesuar" },
                    { 4, "Elektronik", "elektronik" }
                });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "Aciklama", "Aktif", "Index", "ResimUrl" },
                values: new object[,]
                {
                    { 1, "Slider 1 Açıklama", true, 0, "slider1.jpg" },
                    { 2, "Slider 2 Açıklama", true, 1, "slider2.jpg" },
                    { 3, "Slider 3 Açıklama", true, 2, "slider3.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Aktif", "Anasayfa", "Image", "KategoriId", "Name", "Price" },
                values: new object[,]
                {
                    { 1, true, true, "img1.png", 1, "ASUS ROG Gaming Laptop", 49999.99m },
                    { 2, true, true, "img2.png", 1, "Apple MacBook Pro 14", 69999.00m },
                    { 3, true, false, "img3.png", 1, "Lenovo ThinkPad X1 Carbon", 45999.50m },
                    { 4, true, true, "img4.png", 2, "iPhone 15 Pro 256GB", 58999.00m },
                    { 5, true, true, "img5.png", 2, "Samsung Galaxy S24 Ultra", 54999.90m },
                    { 6, true, true, "img2.png", 2, "Xiaomi 14 Pro", 38999.00m },
                    { 7, true, true, "img3.png", 3, "Sony WH-1000XM5 Kulaklık", 12999.00m },
                    { 8, true, true, "img5.png", 3, "Logitech MX Master 3S", 3499.00m },
                    { 9, true, true, "img4.png", 3, "Razer Huntsman V2 Klavye", 5999.00m },
                    { 10, true, true, "img3.png", 4, "MSI 27'' QHD 165Hz Monitör", 10999.00m },
                    { 11, true, true, "img2.png", 4, "WD Black 1TB NVMe SSD", 2499.00m },
                    { 12, true, true, "img1.png", 4, "Corsair 32GB DDR5 RAM", 5999.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_KategoriId",
                table: "Products",
                column: "KategoriId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Sliders");

            migrationBuilder.DropTable(
                name: "Kategoriler");
        }
    }
}
