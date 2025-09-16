using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class KategoriEditModel
{
    [Required(ErrorMessage = "Kategori ID'si gereklidir.")]
    [StringLength(50, ErrorMessage = "Kategori ID'si en fazla 50 karakter olabilir.")]
    public int Id { get; set; }
    [Display(Name = "Kategori Adı")]
    public string KategoriAdi { get; set; } = "";
    [Required(ErrorMessage = "Url gereklidir.")]
    [StringLength(100, ErrorMessage = "Url en fazla 100 karakter olabilir.")]
    [Display(Name = "Url")]
    public string Url { get; set; } = "";
}