using dotnet_store.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace dotnet_store.Data
{
    public class DataContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardItem> CardItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Slider>().HasData(
                new Slider { Id = 1, ResimUrl = "slide-1.png", Aciklama = "Slider 1 Açıklama", Index = 0, Aktif = true },
                new Slider { Id = 2, ResimUrl = "slide-2.png", Aciklama = "Slider 2 Açıklama", Index = 1, Aktif = true },
                new Slider { Id = 3, ResimUrl = "slide-3.png", Aciklama = "Slider 3 Açıklama", Index = 2, Aktif = true }
            );

            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, KategoriAdi = "Laptop", Url = "laptop" },
                new Kategori { Id = 2, KategoriAdi = "Telefon", Url = "telefon" },
                new Kategori { Id = 3, KategoriAdi = "Aksesuar", Url = "aksesuar" },
                new Kategori { Id = 4, KategoriAdi = "Elektronik", Url = "elektronik" }
            );

            // Image dosya adları wwwroot/img klasöründeki gerçek isimlerle eşleştirildi (img1.png ...)
            modelBuilder.Entity<Product>().HasData(
                // Laptop kategorisi - 5 ürün
                new Product { Id = 1, Name = "ASUS ROG Gaming Laptop", Price = 49999.99M, Image = "img1.png", Anasayfa = true, Aktif = true, KategoriId = 1 },
                new Product { Id = 2, Name = "Apple MacBook Pro 14", Price = 69999.00M, Image = "img2.png", Anasayfa = true, Aktif = true, KategoriId = 1 },
                new Product { Id = 3, Name = "Lenovo ThinkPad X1 Carbon", Price = 45999.50M, Image = "img3.png", Anasayfa = false, Aktif = true, KategoriId = 1 },
                new Product { Id = 13, Name = "HP Pavilion Gaming", Price = 35999.00M, Image = "img4.png", Anasayfa = true, Aktif = true, KategoriId = 1 },
                new Product { Id = 14, Name = "Dell XPS 15", Price = 55999.00M, Image = "img5.png", Anasayfa = true, Aktif = true, KategoriId = 1 },

                // Telefon kategorisi - 2 ürün
                new Product { Id = 4, Name = "iPhone 15 Pro 256GB", Price = 58999.00M, Image = "img4.png", Anasayfa = true, Aktif = true, KategoriId = 2 },
                new Product { Id = 5, Name = "Samsung Galaxy S24 Ultra", Price = 54999.90M, Image = "img5.png", Anasayfa = true, Aktif = true, KategoriId = 2 },

                // Aksesuar kategorisi - 3 ürün
                new Product { Id = 7, Name = "Sony WH-1000XM5 Kulaklık", Price = 12999.00M, Image = "img3.png", Anasayfa = true, Aktif = true, KategoriId = 3 },
                new Product { Id = 8, Name = "Logitech MX Master 3S", Price = 3499.00M, Image = "img5.png", Anasayfa = true, Aktif = true, KategoriId = 3 },
                new Product { Id = 9, Name = "Razer Huntsman V2 Klavye", Price = 5999.00M, Image = "img4.png", Anasayfa = true, Aktif = true, KategoriId = 3 },

                // Elektronik kategorisi - 2 ürün
                new Product { Id = 10, Name = "MSI 27'' QHD 165Hz Monitör", Price = 10999.00M, Image = "img3.png", Anasayfa = true, Aktif = true, KategoriId = 4 },
                new Product { Id = 11, Name = "WD Black 1TB NVMe SSD", Price = 2499.00M, Image = "img2.png", Anasayfa = true, Aktif = true, KategoriId = 4 }
            );
        }
}
}
