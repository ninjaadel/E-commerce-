using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class RoleCreateModel
{
    [Required(ErrorMessage = "Rol adı gereklidir.")]
    [StringLength(100, ErrorMessage = "Rol adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Rol Adı")]
    public string RoleAdi { get; set; } = "";
}