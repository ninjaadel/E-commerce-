using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models.Account;

public class AccountChangePasswordModel
{

     [Required(ErrorMessage = "Şifre gereklidir.")]
    [StringLength(100, ErrorMessage = "Şifre en az {2} karakter olmalıdır.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Şifre")]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "Şifre gereklidir.")]
    [StringLength(100, ErrorMessage = "Şifre en az {2} karakter olmalıdır.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre")]
    public string NewPassword { get; set; } = null!;

    [Required(ErrorMessage = "Şifre onayı gereklidir.")]
    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Şifre Onayı")]
    public string ConfirmPassword { get; set; } = null!;
}