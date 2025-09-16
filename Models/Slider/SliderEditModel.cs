using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class SliderEditModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Açıklama gereklidir.")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Aciklama { get; set; } = "";

    [Required(ErrorMessage = "Index gereklidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "Index 1'den büyük olmalıdır.")]
    [Display(Name = "Index")]
    public int Index { get; set; }

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;

    [Display(Name = "Resim")]
    public IFormFile? Resim { get; set; }

    [Display(Name = "Mevcut Resim")]
    public string? ResimAdi { get; set; }
}