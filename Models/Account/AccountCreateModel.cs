using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class AccountCreateModel
{
    [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
    [Display(Name = "Kullanıcı Adı")]
    public string userName { get; set; } = null!;

    [Required(ErrorMessage = "Email gereklidir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
    [Display(Name = "Email")]
    public string email { get; set; } = null!;

    [Required(ErrorMessage = "Şifre gereklidir.")]
    [StringLength(100, ErrorMessage = "Şifre en az {2} karakter olmalıdır.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string password { get; set; } = null!;

    [Required(ErrorMessage = "Şifre onayı gereklidir.")]
    [Compare("password", ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Şifre Onayı")]
    public string confirmPassword { get; set; } = null!;
}