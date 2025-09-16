using dotnet_store.Data;
using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminKategoriController : Controller
{
    private readonly DataContext _context;

    public AdminKategoriController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index()
    {
        var kategoriler = _context.Kategoriler.Select(k => new KategoriGetModel
        {
            Id = k.Id,
            KategoriAdi = k.KategoriAdi ?? "",
            Url = k.Url ?? "",
            UrunSayisi = _context.Products.Count(p => p.KategoriId == k.Id)
        }).ToList();

        return View(kategoriler);
    }

    [HttpGet]
    public ActionResult Edit(int id)
    {
        var kategori = _context.Kategoriler
            .Select(k => new KategoriEditModel
            {
                Id = k.Id,
                KategoriAdi = k.KategoriAdi ?? "",
                Url = k.Url ?? ""
            })
            .FirstOrDefault(k => k.Id == id);

        if (kategori == null)
        {
            return NotFound();
        }

        return View(kategori);
    }

    [HttpPost]
    public ActionResult Edit(KategoriEditModel model)
    {
        if (ModelState.IsValid)
        {
            var kategori = _context.Kategoriler.FirstOrDefault(k => k.Id == model.Id);
            if (kategori != null)
            {
                kategori.KategoriAdi = model.KategoriAdi;
                kategori.Url = model.Url;
                _context.SaveChanges();

                TempData["mesaj"] = $"{model.KategoriAdi} güncellendi.";
                return RedirectToAction("Index");
            }
        }
        return View(model);
    }

    [HttpGet]
    public ActionResult Create()
    {
        return View();

    }

    [HttpPost]
    public ActionResult Create(KategoriCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var entity = new Kategori
            {
                KategoriAdi = model.KategoriAdi,
                Url = model.Url
            };
            _context.Kategoriler.Add(entity);
            _context.SaveChanges();

            TempData["mesaj"] = $"{model.KategoriAdi} eklendi.";
            return RedirectToAction("Index");
        }

        return View(model);
    }

    public ActionResult DeleteConfirm(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        var entity = _context.Kategoriler.FirstOrDefault(k => k.Id == id);

        if (entity != null)
        {
            _context.Kategoriler.Remove(entity);
            _context.SaveChanges();
            TempData["mesaj"] = $"{entity.KategoriAdi} silindi.";
            return RedirectToAction("Index");
        }

        return NotFound();
    }

    [HttpGet]
    public ActionResult Delete(int id)
    {
        var entity = _context.Kategoriler.FirstOrDefault(k => k.Id == id);
        if (entity != null)
        {
            var model = new KategoriGetModel
            {
                Id = entity.Id,
                KategoriAdi = entity.KategoriAdi ?? "",
                Url = entity.Url ?? "",
                UrunSayisi = _context.Products.Count(p => p.KategoriId == entity.Id)
            };
            return View(model);
        }
        return RedirectToAction("Index");
    }
}