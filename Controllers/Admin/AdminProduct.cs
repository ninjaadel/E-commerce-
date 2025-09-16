using dotnet_store.Data;
using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace dotnet_store.Controllers.Admin;

[Area("Admin")]
[Authorize (Roles = "Admin")]
public class AdminProductController : Controller
{
    private readonly DataContext _context;

    public AdminProductController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index(string? search, int? kategoriId)
    {
        var products = _context.Products.AsQueryable();
        
        // Arama işlemi
        if (!string.IsNullOrEmpty(search))
        {
            products = products.Where(p => p.Name != null && p.Name.Contains(search));
            ViewBag.CurrentSearch = search;
        }
        
        // Kategori filtresi
        if (kategoriId.HasValue && kategoriId > 0)
        {
            products = products.Where(p => p.KategoriId == kategoriId.Value);
            ViewBag.CurrentKategori = kategoriId;
        }
        
        var kategoriler = _context.Kategoriler.ToList();
        ViewBag.Kategoriler = new SelectList(kategoriler, "Id", "KategoriAdi", kategoriId);
        
        return View(products.ToList());
    }

    public ActionResult Edit(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        var model = new ProductEditModel
        {
            Id = product.Id,
            urunAd = product.Name ?? "",
            urunAcıklama = "",
            urunfiyat = product.Price,
            Aktif = product.Aktif,
            Anasayfa = product.Anasayfa,
            KategoriId = product.KategoriId,
            Resim = product.Image
        };

        ViewBag.Kategoriler = _context.Kategoriler.ToList();
        return View(model);
    }


    [HttpPost]
    public async Task<ActionResult> Edit(ProductEditModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View(model);
        }

        if (model.ResimDosyasi != null)
        {
            // Resim upload işlemi
            string fileName = Path.GetRandomFileName() + Path.GetExtension(model.ResimDosyasi.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.ResimDosyasi.CopyToAsync(stream);
            }

            model.Resim = fileName; // Yeni dosya adını modele ata
        }
        var entity = _context.Products.FirstOrDefault(p => p.Id == model.Id);
        if (entity != null)


        {
            entity.Name = model.urunAd;
            entity.Price = model.urunfiyat;
            entity.Aktif = model.Aktif;
            entity.Anasayfa = model.Anasayfa;
            entity.KategoriId = model.KategoriId;

            // Sadece yeni resim yüklendiyse resmi güncelle
            if (!string.IsNullOrEmpty(model.Resim))
            {
                entity.Image = model.Resim;
            }

            _context.SaveChanges();
            TempData["mesaj"] = "Ürün güncellendi.";
            return RedirectToAction("Index");
        }

        ViewBag.Kategoriler = _context.Kategoriler.ToList();
        return View(model);
    }

    public ActionResult Create()
    {
        ViewBag.Kategoriler = _context.Kategoriler.ToList();
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(ProductCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View(model);
        }

        try
        {
            string? fileName = null;

            // Resim upload işlemi
            if (model.Resim != null)
            {
                fileName = Path.GetRandomFileName() + Path.GetExtension(model.Resim.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.Resim.CopyToAsync(stream);
                }
            }

            var product = new Product
            {
                Name = model.urunAd ?? "Yeni Ürün",
                Price = model.urunfiyat,
                Aktif = model.Aktif,
                Anasayfa = model.Anasayfa,
                KategoriId = model.KategoriId,
                Image = fileName
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["mesaj"] = "Ürün eklendi.";
            return RedirectToAction("Index");
        }
        catch
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View(model);
        }
    }

    [HttpGet]
    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        
        var entity = _context.Products.FirstOrDefault(p => p.Id == id);
        
        if (entity != null)
        {
            return View(new ProductGetModel
            {
                Id = entity.Id,
                urunAd = entity.Name ?? "",
                urunfiyat = entity.Price,
                Aktif = entity.Aktif,
                Anasayfa = entity.Anasayfa,
                KategoriId = entity.KategoriId,
                Resim = entity.Image
            });
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public ActionResult DeleteConfirm(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        
        var entity = _context.Products.FirstOrDefault(p => p.Id == id);

        if (entity != null)
        { 
            _context.Products.Remove(entity);
            _context.SaveChanges();
            TempData["mesaj"] = $"{entity.Name} silindi.";
        }
        
        return RedirectToAction("Index");
    }
}