using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using dotnet_store.Data;
using System.Linq;

namespace dotnet_store.Components
{
    public class NavbarViewComponent : ViewComponent
    {
        private readonly DataContext _context;
        public NavbarViewComponent(DataContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var kategoriler = _context.Kategoriler.OrderBy(k => k.KategoriAdi).ToList();
            return View(kategoriler); // /Views/Shared/Components/Navbar/Default.cshtml
        }
    }
}
