using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_store.Data;

namespace dotnet_store.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;

    public HomeController(DataContext context)
    {
        _context = context;
    }
    public ActionResult Index()
    {
        var vm = new HomeIndexViewModel
        {
            Products = _context.Products.Where(p => p.Anasayfa && p.Aktif).ToList(),
            Kategoriler = _context.Kategoriler.ToList()
        };
        return View(vm);
    }

    public ActionResult List(string url, string q)
    {
        var query = _context.Products.Where(p => p.Aktif);

        if (!string.IsNullOrEmpty(url))
        {
            query = query.Where(p => p.Kategori != null && p.Kategori.Url == url);
        }

        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(p => p.Name != null && p.Name.ToLower().Contains(q.ToLower()));
        }

       
        return View(query.ToList());
    }
}
