using dotnet_store.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;

public class ProductController : Controller
{
    private readonly DataContext _context;

    public ProductController(DataContext context)
    {
        _context = context;
    }
    public ActionResult Index()
    {
        var products = _context.Products.ToList();
        return View(products);
    }
    public ActionResult List(string? url, string? q)
    {
        Console.WriteLine($"List action called with url: '{url}', search: '{q}'");
        
        IQueryable<Product> products = _context.Products
            .Include(p => p.Kategori)
            .Where(p => p.Aktif);

        Console.WriteLine($"Total active products: {products.Count()}");

        // Kategori URL'sine göre filtrele
        if (!string.IsNullOrEmpty(url))
        {
            products = products.Where(p => p.Kategori != null && p.Kategori.Url == url);
            Console.WriteLine($"Filtered products for url '{url}': {products.Count()}");
        }

        // Arama terimini filtrele
        if (!string.IsNullOrEmpty(q))
        {
            var lowerQ = q.ToLower();
            products = products.Where(p => (p.Name != null && p.Name.ToLower().Contains(lowerQ)) || 
                                         (p.Kategori != null && p.Kategori.KategoriAdi != null && p.Kategori.KategoriAdi.ToLower().Contains(lowerQ)));
            Console.WriteLine($"Search filtered products for '{q}': {products.Count()}");
        }

        var productList = products.ToList();
        
        // Kategori adını ViewBag'e ekle
        if (!string.IsNullOrEmpty(url))
        {
            var kategori = _context.Kategoriler.FirstOrDefault(k => k.Url == url);
            ViewBag.KategoriAdi = kategori?.KategoriAdi ?? "Kategori";
            Console.WriteLine($"Category found: {kategori?.KategoriAdi}");
        }
        else if (!string.IsNullOrEmpty(q))
        {
            ViewBag.KategoriAdi = $"'{q}' için arama sonuçları";
        }
        else
        {
            ViewBag.KategoriAdi = "Tüm Ürünler";
        }

        // Arama terimini ViewBag'e ekle (formda gösterebilmek için)
        ViewBag.SearchTerm = q;

        return View(productList);
    }

    public ActionResult Details(int id)
    {
        var product = _context.Products
            .Include(p => p.Kategori)
            .FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return RedirectToAction("List");
        }

        // Aynı kategorideki benzer ürünler
        var benzerUrunler = _context.Products
            .Where(p => p.Aktif && p.KategoriId == product.KategoriId && p.Id != id)
            .Take(4)
            .ToList();
            
        ViewBag.Related = benzerUrunler;

        return View(product);
    }

    // GET: /Product/Detail/5
    public ActionResult Detail(int id)
    {
        var product = _context.Products
            .Include(p => p.Kategori)
            .FirstOrDefault(p => p.Id == id);
            
        if (product == null)
        {
            return NotFound();
        }

        // Aynı kategorideki benzer ürünler (mevcut ürün hariç)
        var related = _context.Products
            .Where(p => p.Id != id && p.Aktif && p.KategoriId == product.KategoriId)
            .Take(4)
            .ToList();
            
        ViewBag.Related = related;

        return View("Detail", product); // View adı Detail.cshtml
    }

    // Debug action - kategori ve ürün verilerini kontrol et
    public ActionResult Debug()
    {
        var kategoriler = _context.Kategoriler.ToList();
        var products = _context.Products.Include(p => p.Kategori).ToList();
        
        ViewBag.Kategoriler = kategoriler;
        ViewBag.Products = products;
        
        return Content($@"
KATEGORILER:
{string.Join("\n", kategoriler.Select(k => $"Id:{k.Id}, Ad:{k.KategoriAdi}, Url:{k.Url}"))}

ÜRÜNLER:
{string.Join("\n", products.Select(p => $"Id:{p.Id}, Ad:{p.Name}, KategoriId:{p.KategoriId}, Kategori:{p.Kategori?.KategoriAdi}"))}
        ");
    }
}