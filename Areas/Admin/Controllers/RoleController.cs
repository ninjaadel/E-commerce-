using dotnet_store.Models;
using dotnet_store.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Areas.Admin.Controllers;

[Area("Admin")]
// [Authorize(Roles = "Admin")] // GEÇİCİ OLARAK KALDIRILDI
public class RoleController : Controller
{
    private readonly RoleManager<AppRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;

    public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var userCounts = new Dictionary<int, int>();

        // Her rol için kullanıcı sayısını hesapla
        foreach (var role in roles)
        {
            if (!string.IsNullOrEmpty(role.Name))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                userCounts[role.Id] = usersInRole.Count;
            }
            else
            {
                userCounts[role.Id] = 0;
            }
        }

        var viewModel = new RoleViewModel
        {
            Roles = roles,
            NewRole = new AppRole(),
            UserCounts = userCounts
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleViewModel model)
    {
        if (ModelState.IsValid)
        {
            var role = new AppRole
            {
                Name = model.NewRole.RoleAdi,
                RoleAdi = model.NewRole.RoleAdi
            };

            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                TempData["mesaj"] = "Rol başarıyla oluşturuldu!";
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

        // Hata durumunda listeyi tekrar yükle
        model.Roles = await _roleManager.Roles.ToListAsync();
        return View("Index", model);
    }



    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _roleManager.FindByIdAsync(id.ToString());

        if (entity != null)
        {
            return View(new RoleEditModel
            {
                Id = entity.Id,
                RoleAdi = entity.RoleAdi ?? entity.Name ?? ""
            });
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoleEditModel model)
    {
        if (ModelState.IsValid)
        {
            var entity = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (entity != null)
            {
                entity.Name = model.RoleAdi;
                entity.RoleAdi = model.RoleAdi;

                var result = await _roleManager.UpdateAsync(entity);
                if (result.Succeeded)
                {
                    TempData["mesaj"] = "Rol başarıyla güncellendi!";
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

        return View(model);
    }



    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _roleManager.FindByIdAsync(id.ToString());

        if (entity != null)
        {
            var users = await _userManager.GetUsersInRoleAsync(entity.Name ?? "");
            ViewBag.Users = users;
            return View(entity);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        var entity = await _roleManager.FindByIdAsync(id.ToString());

        if (entity != null)
        {
            // Admin rolü hiçbir zaman silinmemeli
            if (entity.Name?.ToLower() == "admin" || entity.RoleAdi?.ToLower() == "admin")
            {
                TempData["hata"] = "Admin rolü sistem güvenliği için silinemez!";
                return RedirectToAction("Index");
            }

            // Bu roldeki kullanıcı sayısını kontrol et
            var users = await _userManager.GetUsersInRoleAsync(entity.Name ?? "");

            if (users.Count > 0)
            {
                TempData["hata"] = $"'{entity.RoleAdi ?? entity.Name}' rolü silinemiyor. {users.Count} kullanıcı bu role atanmış.";
                return RedirectToAction("Index");
            }

            // Silme işlemini gerçekleştir
            var result = await _roleManager.DeleteAsync(entity);

            if (result.Succeeded)
            {
                TempData["mesaj"] = $"'{entity.RoleAdi ?? entity.Name}' rolü başarıyla silindi.";
            }
            else
            {
                TempData["hata"] = "Rol silinirken hata oluştu: " + string.Join(", ", result.Errors.Select(e => e.Description));
            }
        }
        else
        {
            TempData["hata"] = "Silinecek rol bulunamadı.";
        }

        return RedirectToAction("Index");
    }
}
