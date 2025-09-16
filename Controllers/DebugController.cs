using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using dotnet_store.Data;
using dotnet_store.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;

public class DebugController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly DataContext _context;

    public DebugController(UserManager<AppUser> userManager, DataContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<IActionResult> CheckUsers()
    {
        var users = await _context.Users.ToListAsync();
        
        ViewBag.AllUsers = users;
        ViewBag.UserCount = users.Count;
        
        // Email gruplarını kontrol et
        var emailGroups = users.GroupBy(u => u.Email?.ToLower())
                               .Where(g => g.Count() > 1)
                               .ToList();
        
        ViewBag.DuplicateEmails = emailGroups;
        
        return View();
    }

    public async Task<ActionResult> MakeAdmin(string? email = null, string? username = null)
    {
        if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(username))
        {
            return BadRequest("Email veya Username gerekli");
        }

        AppUser? user = null;

        // Username ile ara
        if (!string.IsNullOrEmpty(username))
        {
            var users = await _userManager.Users.Where(u => u.UserName == username).ToListAsync();
            user = users.FirstOrDefault();
        }
        
        // Email ile ara (username bulunamazsa)
        if (user == null && !string.IsNullOrEmpty(email))
        {
            var users = await _userManager.Users.Where(u => u.Email == email).ToListAsync();
            user = users.FirstOrDefault();
        }
        
        if (user == null)
        {
            return BadRequest($"Kullanıcı bulunamadı - Email: {email}, Username: {username}");
        }

        var isAlreadyAdmin = await _userManager.IsInRoleAsync(user, "Admin");
        if (isAlreadyAdmin)
        {
            return Ok($"{email} zaten Admin rolünde");
        }

        var result = await _userManager.AddToRoleAsync(user, "Admin");
        if (result.Succeeded)
        {
            return Ok($"{email} başarıyla Admin rolüne eklendi!");
        }

        return BadRequest($"Admin rolü eklenirken hata: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }

    public async Task<ActionResult> CleanDuplicateUsers()
    {
        var allUsers = await _context.Users.ToListAsync();
        var duplicateGroups = allUsers
            .GroupBy(u => u.Email?.ToLower())
            .Where(g => g.Count() > 1)
            .ToList();

        var removedCount = 0;
        var report = new List<string>();

        foreach (var group in duplicateGroups)
        {
            var users = group.OrderBy(u => u.Id).ToList();
            var keepUser = users.First(); // En eski kullanıcıyı tut
            var removeUsers = users.Skip(1).ToList();

            foreach (var removeUser in removeUsers)
            {
                // Kullanıcının rollerini temizle
                var roles = await _userManager.GetRolesAsync(removeUser);
                if (roles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(removeUser, roles);
                }

                // Kullanıcıyı sil
                await _userManager.DeleteAsync(removeUser);
                removedCount++;
                report.Add($"Silindi: {removeUser.Email} (ID: {removeUser.Id})");
            }

            report.Add($"Tutuldu: {keepUser.Email} (ID: {keepUser.Id})");
        }

        await _context.SaveChangesAsync();

        var result = $"Temizlik tamamlandı!\n\n";
        result += $"Toplam {removedCount} duplikat kullanıcı silindi.\n\n";
        result += string.Join("\n", report);

        return Ok(result);
    }

    public async Task<IActionResult> CheckRoles()
    {
        var allRoles = await _context.Roles.ToListAsync();
        var result = "=== TÜM ROLLER ===<br><br>";
        
        foreach (var role in allRoles)
        {
            result += $"Rol: {role.Name} (Normalized: {role.NormalizedName}) - ID: {role.Id}<br>";
        }
        
        result += "<br>=== KULLANICILAR VE ROLLERİ ===<br><br>";
        
        var users = await _context.Users.ToListAsync();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result += $"Kullanıcı: {user.UserName} ({user.Email}) - Roller: {string.Join(", ", roles)}<br>";
        }
        
        return Content(result, "text/html");
    }

    public async Task<IActionResult> FixAdminRoles()
    {
        var report = new List<string>();
        
        // 1. Duplicate admin rollerini temizle
        var adminRoles = await _context.Roles.Where(r => r.NormalizedName != null && r.NormalizedName.Contains("ADMIN")).ToListAsync();
        report.Add($"Bulunan Admin rolleri: {adminRoles.Count}");
        
        if (adminRoles.Count > 1)
        {
            // İlkini tut, diğerlerini sil
            var keepRole = adminRoles.OrderBy(r => r.Id).First();
            var removeRoles = adminRoles.Skip(1).ToList();
            
            foreach (var removeRole in removeRoles)
            {
                // Bu role sahip kullanıcıları ana role aktar
                var userRoles = await _context.UserRoles.Where(ur => ur.RoleId == removeRole.Id).ToListAsync();
                foreach (var userRole in userRoles)
                {
                    // Ana role zaten sahipse ekleme
                    var exists = await _context.UserRoles.AnyAsync(ur => ur.UserId == userRole.UserId && ur.RoleId == keepRole.Id);
                    if (!exists)
                    {
                        _context.UserRoles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
                        {
                            UserId = userRole.UserId,
                            RoleId = keepRole.Id
                        });
                    }
                }
                
                // Eski UserRole kayıtlarını sil
                _context.UserRoles.RemoveRange(userRoles);
                
                // Rolü sil
                _context.Roles.Remove(removeRole);
                report.Add($"Silinen rol: {removeRole.Name} (ID: {removeRole.Id})");
            }
            
            // Ana rolü düzelt
            keepRole.Name = "Admin";
            keepRole.NormalizedName = "ADMIN";
            report.Add($"Tutulan rol güncellendi: {keepRole.Name}");
        }
        
        await _context.SaveChangesAsync();
        
        var result = "=== ADMIN ROL TEMİZLİĞİ ===<br><br>";
        result += string.Join("<br>", report);
        
        return Content(result, "text/html");
    }
}