using dotnet_store.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Areas.Admin.Controllers;


[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminOrdersController : Controller
{
    private readonly DataContext _context;

    public AdminOrdersController(DataContext context)
    {
        _context = context;
    }
    public ActionResult Index()
    {
        return View(_context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToList());
    }

    public ActionResult Details(int id)
    {
        var order = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}