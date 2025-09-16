using System.Linq;
using Microsoft.AspNetCore.Mvc;
using dotnet_store.Data;

namespace dotnet_store.ViewComponents;

public class SliderViewComponent : ViewComponent
{
    private readonly DataContext _context;
    public SliderViewComponent(DataContext context) => _context = context;

    public IViewComponentResult Invoke()
    {
        var sliders = _context.Sliders.Where(s => s.Aktif).OrderBy(s=>s.Index).ToList();
        return View(sliders); // looks for Views/Shared/Components/Slider/Default.cshtml
    }
}
