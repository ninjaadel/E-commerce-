using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace dotnet_store.Models;

public class AppRole : IdentityRole<int>
{ 
    [Required(ErrorMessage = "Rol adı zorunludur")]
    [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir")]
    [Display(Name = "Rol Adı")]
    public string RoleAdi { get; set; } = "";
}