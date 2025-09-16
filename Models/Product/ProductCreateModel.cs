using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class ProductCreateModel
{  


    public int Id { get; set; }
    
    [Display(Name = "Resim")]
    public IFormFile? Resim { get; set; }
    
    [Required(ErrorMessage = "Ürün adı gereklidir.")]
    [StringLength(30, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string urunAd { get; set; } = "";

    [Display(Name = "Url")]
    [Required(ErrorMessage = "Url gereklidir.")]
    [Url(ErrorMessage = "Geçersiz Url.")]
    public string urunUrl { get; set; } = "";

    [Required(ErrorMessage = "Açıklama gereklidir.")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string urunAcıklama { get; set; } = "";

    [Required(ErrorMessage = "Fiyat gereklidir.")]
    [Range(4.0, double.MaxValue, ErrorMessage = "Geçersiz fiyat.")]
    [Display(Name = "Fiyat")]
    public decimal urunfiyat { get; set; }

    [Required(ErrorMessage = "Anasayfa durumu gereklidir.")]
    [Display(Name = "Anasayfa")]
    public bool Anasayfa { get; set; } = true;
    
    
    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;
    
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }
}