using dotnet_store.Models;
using dotnet_store.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Areas.Admin.Controllers;

[Area("Admin")]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;

    public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        ViewBag.Roles = roles;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                AdSoyad = model.AdSoyad
            };

            var result = await _userManager.CreateAsync(user, "TempPassword123!");

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.SelectedRole))
                {
                    await _userManager.AddToRoleAsync(user, model.SelectedRole);
                }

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

        var roles = await _roleManager.Roles.ToListAsync();
        ViewBag.Roles = roles;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var allRoles = await _roleManager.Roles.ToListAsync();

        var model = new EditUserModel
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            AdSoyad = user.AdSoyad!,
            SelectedRoles = userRoles.ToList()
        };

        ViewBag.Roles = allRoles;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditUserModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user != null)
            {
                user.UserName = model.UserName;
                user.Email = model.Email;
                user.AdSoyad = model.AdSoyad;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    // Mevcut rolleri kaldır
                    var userRoles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, userRoles);

                    // Yeni rolleri ekle
                    if (model.SelectedRoles != null && model.SelectedRoles.Any())
                    {
                        await _userManager.AddToRolesAsync(user, model.SelectedRoles);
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
        }

        var allRoles = await _roleManager.Roles.ToListAsync();
        ViewBag.Roles = allRoles;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        ViewBag.UserRoles = userRoles;
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user != null)
        {
            // Admin kullanıcısını silme kontrolü
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (isAdmin)
            {
                var adminCount = (await _userManager.GetUsersInRoleAsync("Admin")).Count;
                if (adminCount <= 1)
                {
                    TempData["hata"] = "Son admin kullanıcısı silinemez!";
                    return RedirectToAction("Index");
                }
            }

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["mesaj"] = "Kullanıcı başarıyla silindi!";
            }
            else
            {
                TempData["hata"] = "Kullanıcı silinirken hata oluştu: " + string.Join(", ", result.Errors.Select(e => e.Description));
            }
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Roles(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var allRoles = await _roleManager.Roles.ToListAsync();

        var model = new UserRoleModel
        {
            UserId = user.Id,
            UserName = user.UserName!,
            Roles = allRoles.Select(r => new RoleAssignmentModel
            {
                RoleId = r.Id,
                RoleName = r.Name!,
                IsAssigned = userRoles.Contains(r.Name!)
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Roles(UserRoleModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId.ToString());
        if (user == null)
        {
            return NotFound();
        }

        // Mevcut rolleri kaldır
        var userRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, userRoles);

        // Seçilen rolleri ekle
        var selectedRoles = model.Roles.Where(r => r.IsAssigned).Select(r => r.RoleName).ToList();
        if (selectedRoles.Any())
        {
            await _userManager.AddToRolesAsync(user, selectedRoles);
        }

        TempData["mesaj"] = "Kullanıcı rolleri güncellendi!";
        return RedirectToAction("Index");
    }
}
