using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class SliderGetModel
{
    public int Id { get; set; }
    
    [Display(Name = "Resim URL")]
    public string? ResimUrl { get; set; }
    
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
    
    [Display(Name = "Index")]
    public int Index { get; set; }
    
    [Display(Name = "Aktif")]
    public bool Aktif { get; set; }
    
    [Display(Name = "Anasayfa")]
    public bool Anasayfa { get; set; }
}