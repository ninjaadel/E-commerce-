using dotnet_store.Data;
using dotnet_store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;

public class KategoriController : Controller
{
    private readonly DataContext _context;

    public KategoriController(DataContext context)
    {
        _context = context;
    }


    public ActionResult Index()
    {

        var kategoriler = _context.Kategoriler
            .Select(k => new KategoriGetModel
            {
                Id = k.Id,
                KategoriAdi = k.KategoriAdi ?? "",
                Url = k.Url ?? "",
                UrunSayisi = _context.Products.Count(p => p.KategoriId == k.Id)
            })
            .ToList();
        return View(kategoriler);
    }


    public ActionResult Edit(int id)
    {
        var entity = _context.Kategoriler.Select(k => new KategoriEditModel
        {
            Id = k.Id,
            KategoriAdi = k.KategoriAdi ?? "",
            Url = k.Url ?? ""
        }).FirstOrDefault(k => k.Id == id);
        
        return View(entity);
    }
    

    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Create(string kategoriAd, string kategoriUrl)
    {
        var entity = new Kategori
        {
            KategoriAdi = kategoriAd,
            Url = kategoriUrl
        };
        _context.Kategoriler.Add(entity);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}