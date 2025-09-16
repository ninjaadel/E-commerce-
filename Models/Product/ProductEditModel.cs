using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class ProductEditModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Ürün adı gereklidir.")]
    [StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string urunAd { get; set; } = "";


    [Required(ErrorMessage = "Url gereklidir.")]
    [Url(ErrorMessage = "Geçersiz Url.")]
    [Display(Name = "Url")]
    public string urunUrl { get; set; } = "";


    [Required(ErrorMessage = "Açıklama gereklidir.")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string urunAcıklama { get; set; } = "";

    [Display(Name = "Fiyat")]

    [Required(ErrorMessage = "Fiyat gereklidir.")]
    [Range(4.0, double.MaxValue, ErrorMessage = "Geçersiz fiyat.")]
    public decimal urunfiyat { get; set; }

    [Display(Name = "Anasayfa")]
    public bool Anasayfa { get; set; } = true;

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;

    [Display(Name = "Kategori")]
    [Required(ErrorMessage = "Kategori seçimi gereklidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçin.")]
    public int KategoriId { get; set; }

    [Display(Name = "Mevcut Resim")]
    public string? Resim { get; set; }
    


    [Display(Name = "Yeni Resim")]
    public IFormFile? ResimDosyasi { get; set; }
}