namespace dotnet_store.Data
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }

        public string? Image { get; set; }
        public bool Anasayfa { get; set; }
        public bool Aktif { get; set; }

        public int KategoriId { get; set; }

        public Kategori? Kategori { get; set; }
    }
}
