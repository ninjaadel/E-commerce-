using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_store.Controllers.Admin;

[Authorize]
public class AdminController : Controller
{
    public ActionResult Index()
    {
        return View();
    }   
}