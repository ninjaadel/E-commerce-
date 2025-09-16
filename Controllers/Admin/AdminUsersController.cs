using System.Threading.Tasks;
using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers.Admin;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : Controller
{
    private UserManager<AppUser> _userManager;
    private RoleManager<AppRole> _roleManager;
    public AdminUsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public ActionResult Index()
    {
        return View(_userManager.Users);
    }

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(UserCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad
            };

            // Default password "Admin123!" ile oluştur
            var result = await _userManager.CreateAsync(user, "Admin123!");

            if (result.Succeeded)
            {
                TempData["mesaj"] = "Kullanıcı başarıyla oluşturuldu!";
                return RedirectToAction("Index");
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

    public async Task<ActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
      
        var userRoles = await _userManager.GetRolesAsync(user);
        var model = new UserEditModel
        {
            Id = user.Id,
            AdSoyad = user.AdSoyad,
            Email = user.Email ?? "",
            SelectedRoles = userRoles.ToList()
        };
        ViewBag.Roles = await _roleManager.Roles.Select(i => i.Name).ToListAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<ActionResult> Edit(UserEditModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
            {
                return NotFound();
            }

            user.AdSoyad = model.AdSoyad;
            user.Email = model.Email;
            user.UserName = model.Email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {   
                // Mevcut rolleri kaldır
                await _userManager.RemoveFromRolesAsync(user, await _userManager.GetRolesAsync(user));
                
                // Seçilen rolleri ekle
                if (model.SelectedRoles != null && model.SelectedRoles.Count > 0)
                {
                    await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                }

                // Şifre girilmişse güncelle
                if (!string.IsNullOrEmpty(model.NewPassword))
                {
                    // Mevcut şifreyi kaldır
                    await _userManager.RemovePasswordAsync(user);
                    // Yeni şifreyi ekle
                    await _userManager.AddPasswordAsync(user, model.NewPassword);
                }

                TempData["mesaj"] = "Kullanıcı başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
        }
        ViewBag.Roles = await _roleManager.Roles.Select(i => i.Name).ToListAsync();
        return View(model);
    }

    public async Task<ActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    [HttpPost]
    public async Task<ActionResult> DeleteConfirm(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["mesaj"] = "Kullanıcı başarıyla silindi!";
            }
            else
            {
                TempData["hata"] = "Kullanıcı silinirken hata oluştu!";
            }
        }
        return RedirectToAction("Index");
    }
}
