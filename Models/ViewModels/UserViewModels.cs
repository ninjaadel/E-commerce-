using dotnet_store.Models;
using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models.ViewModels;

public class CreateUserModel
{
    [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "E-posta gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ad Soyad gereklidir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "Rol")]
    public string? SelectedRole { get; set; }
}

public class EditUserModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "E-posta gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ad Soyad gereklidir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "Roller")]
    public List<string> SelectedRoles { get; set; } = new();
}

public class UserRoleModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public List<RoleAssignmentModel> Roles { get; set; } = new();
}

public class RoleAssignmentModel
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public bool IsAssigned { get; set; }
}


