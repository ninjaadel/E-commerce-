using System.Threading.Tasks;
using dotnet_store.Data;
using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers.Admin;

[Area("Admin")]
[Authorize (Roles = "Admin")]
public class AdminSliderController : Controller
{
    private readonly DataContext _context;

    public AdminSliderController(DataContext context)
    {
        _context = context;
    }

    public async Task<ActionResult> Index()
    {
        var sliders = await _context.Sliders
            .OrderByDescending(s => s.Aktif)  // Önce aktif olanlar
            .ThenBy(s => s.Index)             // Sonra Index'e göre sıralama
            .Select(s => new SliderGetModel
            {
                Id = s.Id,
                ResimUrl = s.ResimUrl,
                Aciklama = s.Aciklama,
                Index = s.Index,
                Aktif = s.Aktif,
                Anasayfa = false // Slider'da Anasayfa field'ı yok, varsayılan false
            }).ToListAsync();

        return View(sliders);
    }

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(SliderCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            // ModelState'den file input'u temizle - böylece form validation hatası durumunda 
            // kullanıcı tekrar dosya seçmek zorunda kalmaz
            ModelState.Remove("Resim");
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

            var entity = new Slider
            {
                Aciklama = model.Aciklama,
                Index = model.Index,
                Aktif = model.Aktif,
                ResimUrl = fileName
            };

            _context.Sliders.Add(entity);
            await _context.SaveChangesAsync();
            TempData["mesaj"] = "Slider eklendi.";
            return RedirectToAction("Index");
        }
        catch
        {
            return View(model);
        }
    }

    public ActionResult Edit(int id)
    {
        var slider = _context.Sliders.FirstOrDefault(s => s.Id == id);

        if (slider == null)
        {
            return NotFound();
        }

        var model = new SliderEditModel
        {
            Id = slider.Id,
            Aciklama = slider.Aciklama ?? "",
            Index = slider.Index,
            Aktif = slider.Aktif,
            ResimAdi = slider.ResimUrl
        };

        return View(model);
    }

    [HttpPost]
    public async Task<ActionResult> Edit(SliderEditModel model)
    {
        if (!ModelState.IsValid)
        {
            // Validation hatası durumunda ResimAdi'yi koru
            if (string.IsNullOrEmpty(model.ResimAdi))
            {
                var slider = _context.Sliders.FirstOrDefault(s => s.Id == model.Id);
                if (slider != null)
                {
                    model.ResimAdi = slider.ResimUrl;
                }
            }
            return View(model);
        }

        try
        {
            var slider = _context.Sliders.FirstOrDefault(s => s.Id == model.Id);
            if (slider == null)
            {
                return NotFound();
            }

            string? fileName = slider.ResimUrl;

            // Yeni resim yüklendiyse
            if (model.Resim != null)
            {
                fileName = Path.GetRandomFileName() + Path.GetExtension(model.Resim.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.Resim.CopyToAsync(stream);
                }
            }

            slider.Aciklama = model.Aciklama;
            slider.Index = model.Index;
            slider.Aktif = model.Aktif;
            slider.ResimUrl = fileName;

            await _context.SaveChangesAsync();
            TempData["mesaj"] = "Slider güncellendi.";
            return RedirectToAction("Index");
        }
        catch
        {
            return View(model);
        }
    }


    public ActionResult Delete(int id)
    {
        var slider = _context.Sliders.FirstOrDefault(s => s.Id == id);
        if (slider != null)
        {
            _context.Sliders.Remove(slider);
            _context.SaveChanges();
            TempData["mesaj"] = "Slider silindi.";
        }
        return RedirectToAction("Index");
    }
}
