using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace TecnoFix.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Ordenes");
    [AllowAnonymous]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
    [AllowAnonymous]
    public IActionResult SinConexion()
    {
        Response.StatusCode = 503;
        return View();
    }
}
