using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class KategoriCreateModel
{
    [Required(ErrorMessage = "Kategori adı gereklidir.")]
    [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string KategoriAdi { get; set; } = "";

    [Required(ErrorMessage = "URL gereklidir.")]
    [StringLength(150, ErrorMessage = "URL en fazla 150 karakter olabilir.")]
    [Display(Name = "URL")]
    public string Url { get; set; } = "";
}