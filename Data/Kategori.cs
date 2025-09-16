using System.Resources;

namespace dotnet_store.Data;


public class Kategori
{
    public int Id { get; set; }

    public string? KategoriAdi { get; set; }


    public string? Url { get; set; }

    public List<Product>? Products { get; set; } = new();


}