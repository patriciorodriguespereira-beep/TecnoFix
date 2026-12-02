using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
namespace TecnoFix.Web.Filters;

public class ErrorFiltro : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory fabrica;

    public ErrorFiltro(ITempDataDictionaryFactory fabrica)
    {
        this.fabrica = fabrica;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is UnauthorizedAccessException)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
            context.ExceptionHandled = true;
            return;
        }
        if (context.Exception is KeyNotFoundException)
        {
            context.Result = new NotFoundResult();
            context.ExceptionHandled = true;
            return;
        }
        if (context.Exception is not InvalidOperationException && context.Exception is not DbUpdateException && context.Exception is not FormatException)
            return;
        var datos = fabrica.GetTempData(context.HttpContext);
        datos["Error"] = context.Exception is DbUpdateConcurrencyException ? "Otra sesión modificó el registro. Recargue los datos." :
            context.Exception is DbUpdateException ? "No se pudo guardar. Revise datos duplicados o cambios de otra sesión." :
            context.Exception is FormatException ? "El dato enviado no tiene un formato válido." : context.Exception.Message;
        if (HttpMethods.IsGet(context.HttpContext.Request.Method))
        {
            context.Result = new RedirectToActionResult("Error", "Home", null);
            context.ExceptionHandled = true;
            return;
        }
        string controlador = context.RouteData.Values["controller"]?.ToString() ?? "Ordenes";
        int id = 0;
        int.TryParse(context.RouteData.Values["id"]?.ToString(), out id);
        if (id == 0 && context.HttpContext.Request.HasFormContentType)
            int.TryParse(context.HttpContext.Request.Form["OrdenId"], out id);
        context.Result = id > 0 && new[] { "Ordenes", "Tecnico", "Presupuestos", "Pagos" }.Contains(controlador)
            ? new RedirectToActionResult("Details", controlador == "Presupuestos" ? "Ordenes" : controlador, new
            {
                id
            })
            : new RedirectToActionResult("Index", controlador == "Auth" ? "Home" : controlador, null);
        context.ExceptionHandled = true;
    }
}
