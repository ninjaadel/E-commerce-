using dotnet_store.Data;
using dotnet_store.Models;
using dotnet_store.Models.Account;
using dotnet_store.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTransient<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<ICardService, CardService>();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DataContext>(option =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    option.UseSqlite(connectionString, sqlite =>
    {
        sqlite.CommandTimeout(60);
    });
    option.EnableSensitiveDataLogging();
});


builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<DataContext>().AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3); // 3 dakika kilitleme
    options.Lockout.MaxFailedAccessAttempts = 3; // 3 yanlış girişte kilitle
    options.Lockout.AllowedForNewUsers = true;

    // User settings.
    
    options.User.RequireUniqueEmail = false;
});

// Login sayfası yapılandırması
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});
var app = builder.Build();

// Admin kullanıcısı oluştur
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<AppUser>>();
    var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
    
    // Admin rolü oluştur
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new AppRole { Name = "Admin", RoleAdi = "Admin" });
    }
    
    // Admin kullanıcısı oluştur
    var adminUser = await userManager.FindByNameAsync("admin@admin.com");
    if (adminUser == null)
    {
        adminUser = new AppUser
        {
            UserName = "admin@admin.com",
            Email = "admin@admin.com",
            AdSoyad = "Sistem Yöneticisi",
            EmailConfirmed = true
        };
        
        var result = await userManager.CreateAsync(adminUser, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else
    {
        // Eğer admin kullanıcısı varsa ve Admin rolünde değilse, rolü ekle
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Authentication middleware eklendi
app.UseAuthorization();

app.MapStaticAssets();

app.MapAreaControllerRoute(
    name: "admin_area",
    areaName: "Admin",
    pattern: "admin/{controller=Admin}/{action=Index}/{id?}"
).WithStaticAssets();

app.MapControllerRoute(
    name:"kategori_index_exact",
    pattern:"Kategori/Index",
    defaults: new { controller = "Kategori", action = "Index" }
).WithStaticAssets();

app.MapControllerRoute(
    name:"kategori_list",
    pattern:"Kategori",
    defaults: new { controller = "Kategori", action = "Index" }
).WithStaticAssets();

app.MapControllerRoute(
    name:"product_by_category",
    pattern:"URUNLER/{url}",
    defaults: new { controller = "Product", action = "list" }
).WithStaticAssets();

app.MapControllerRoute(
    name:"product_category",
    pattern:"Kategori/{url}",
    defaults: new { controller = "Product", action = "List" }
).WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
