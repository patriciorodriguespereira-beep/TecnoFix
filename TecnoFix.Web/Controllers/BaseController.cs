using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace TecnoFix.Web.Controllers;

public abstract class BaseController : Controller
{
    protected int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected string Rol => User.FindFirstValue(ClaimTypes.Role)!;
}
