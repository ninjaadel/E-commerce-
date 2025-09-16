using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class ProductGetModel
{
    public int Id { get; set; }
    
    [Display(Name = "Ürün Adı")]
    public string urunAd { get; set; } = "";

    [Display(Name = "Fiyat")]
    public decimal urunfiyat { get; set; }

    [Display(Name = "Anasayfa")]
    public bool Anasayfa { get; set; }

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; }

    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    [Display(Name = "Resim")]
    public string? Resim { get; set; }
}
