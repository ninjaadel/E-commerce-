using System.Security.Claims;
using System.Threading.Tasks;
using dotnet_store.Data;
using dotnet_store.Models;
using dotnet_store.Models.Account;
using dotnet_store.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace dotnet_store.Controllers;

public class AccountController : Controller
{
    private UserManager<AppUser> _userManager;
    private SignInManager<AppUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly DataContext _dataContext;
    private readonly ICardService _cardService;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService, DataContext dataContext, ICardService cardService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _dataContext = dataContext;
        _cardService = cardService;
    }

    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(AccountCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new AppUser
            {
                UserName = model.userName,
                Email = model.email,
                AdSoyad = model.userName,  // userName'i AdSoyad olarak kullan
                LockoutEnabled = true // Kilitleme özelliğini aktif et
            };

            var result = await _userManager.CreateAsync(user, model.password);

            if (result.Succeeded)
            {
                TempData["mesaj"] = "Hesap başarıyla oluşturuldu!";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
        }
        return View(model);
    }

    [HttpGet]
    public ActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Login(AccountLoginModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true); // Lockout özelliğini aktif ettik

            if (result.Succeeded)
            {
                // Misafir sepetini kullanıcı sepetine birleştir
                var guestCustomerId = Request.Cookies["CustomerId"];
                if (!string.IsNullOrEmpty(guestCustomerId))
                {
                    try
                    {
                        await _cardService.MergeGuestCardToUserAsync(guestCustomerId, model.UserName);
                        
                        // Cookie'yi sil
                        Response.Cookies.Delete("CustomerId");
                    }
                    catch (Exception)
                    {
                        // Hata durumunda sessizce geç, cookie'yi yine de sil
                        Response.Cookies.Delete("CustomerId");
                    }
                }

                // Admin kullanıcıları admin paneline yönlendir
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user != null && await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin", new { area = "Admin" });
                }

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Home");
            }
            else if (result.IsLockedOut)
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user != null)
                {
                    var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                    if (lockoutEnd.HasValue)
                    {
                        var timeLeft = lockoutEnd.Value - DateTimeOffset.UtcNow;
                        var minutesLeft = Math.Ceiling(timeLeft.TotalMinutes);
                        ModelState.AddModelError("", $"Hesabınız kilitlenmiştir. Lütfen {minutesLeft} dakika sonra tekrar deneyiniz.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Hesabınız kilitlenmiştir.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Hesabınız kilitlenmiştir.");
                }
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Giriş izni verilmedi.");
            }
            else if (result.RequiresTwoFactor)
            {
                ModelState.AddModelError("", "İki faktörlü doğrulama gereklidir.");
            }
            else
            {
                // debug için login durumunu kontrol et
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user != null)
                {
                    var failedCount = await _userManager.GetAccessFailedCountAsync(user);
                    var isLockoutEnabled = await _userManager.GetLockoutEnabledAsync(user);
                    var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);

                    ModelState.AddModelError("", $"Geçersiz şifre. Başarısız: {failedCount}, Kilitleme: {isLockoutEnabled}, Son: {lockoutEnd}");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı bulunamadı");
                }
            }
        }
        return View(model);
    }

    [HttpPost]
    public async Task<ActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["mesaj"] = "Başarıyla çıkış yaptınız.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<ActionResult> EditUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        if (user == null)
        {
            return RedirectToAction("Login");
        }
        return View(user);
    }



    [Authorize]
    [HttpPost]
    public async Task<ActionResult> EditUser(AppUser model)
    {
        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user != null)
            {
                user.AdSoyad = model.AdSoyad;
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    TempData["mesaj"] = "Bilgileriniz başarıyla güncellendi!";
                    return RedirectToAction("EditUser");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
        }

        return View(model);
    }


    [Authorize]
    public ActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> ChangePassword(AccountChangePasswordModel model)
    {

        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user != null)
            {
                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    TempData["mesaj"] = "Şifre başarıyla değiştirildi.";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
        }
        return View(model);
    }
    [HttpGet]
    public ActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // Debug: Kullanıcı bilgilerini kontrol etmek için
    [Authorize]
    [HttpGet]
    public async Task<ActionResult> CheckUser()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.UserInfo = $"User: {user.UserName}, Email: {user.Email}, Roles: {string.Join(", ", roles)}";
            ViewBag.IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");
        }
        return View();
    }

    public ActionResult ForgotPassword()
    {
        return View();
    }
    [HttpPost]
    public async Task<ActionResult> ForgotPassword(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            TempData["mesaj"] = "Lütfen email adresinizi giriniz.";
            return View();
        }
        
        // Güvenli şekilde kullanıcıyı bul - birden fazla varsa ilkini al
        var users = await _userManager.Users.Where(u => u.Email == email).ToListAsync();
        var user = users.FirstOrDefault();
        
        if (user == null)
        {
            TempData["mesaj"] = "Email adresi bulunamadı.";
            return View();
        }
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetLink = Url.Action("ResetPassword", "Account", new { userId = user.Id, token });
        var link = $"<a href='http://localhost:5105{resetLink}'>Şifre Sıfırlama Linki</a>";
        await _emailService.SendEmailAsync(email, "Şifre Sıfırlama", $"Şifrenizi sıfırlamak için lütfen aşağıdaki linke tıklayın: {link}");
        return View();
    }

    public async Task<ActionResult> ResetPassword(string userId, string token)
    {
        if (userId == null || token == null)
        {
            return RedirectToAction("Login");
        }
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login");
        }

        var model = new AccountResetPasswordModel
        {
            Email = user.Email!,
            Token = token
        };
        return View(model);
    }
    [HttpPost]
    public async Task<ActionResult> ResetPassword(AccountResetPasswordModel model)
    {
        if (ModelState.IsValid)
        {
            // Güvenli şekilde kullanıcıyı bul - birden fazla varsa ilkini al
            var users = await _userManager.Users.Where(u => u.Email == model.Email).ToListAsync();
            var user = users.FirstOrDefault();
            
            if (user != null)
            {
                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
                if (result.Succeeded)
                {
                    TempData["mesaj"] = "Şifreniz başarıyla sıfırlandı.";
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }
            TempData["hata"] = "Kullanıcı bulunamadı.";
            return View(model);
        }
        return View(model);
    }
}  