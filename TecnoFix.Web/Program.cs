using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Infraestructura.Data;
using TecnoFix.Infraestructura.Seguridad;
using TecnoFix.Infraestructura.Servicios;
using TecnoFix.Web.Filters;
using TecnoFix.Web.Servicios;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-PE");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-PE");
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build()));
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add<ErrorFiltro>();
    options.Filters.Add(new ResponseCacheAttribute { NoStore = true, Location = ResponseCacheLocation.None });
});
builder.Services.AddDbContext<TecnoFixDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("TecnoFixDb")));
builder.Services.AddScoped<ITecnoFixDatos>(sp => sp.GetRequiredService<TecnoFixDbContext>());
builder.Services.AddSingleton<IPasswordService, PasswordService>();
builder.Services.AddScoped<OrdenService>();
string datosPrivados = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(datosPrivados, "Sesiones"))).SetApplicationName("TecnoFix");
builder.Services.AddScoped<RespaldoService>(sp => new RespaldoService(sp.GetRequiredService<TecnoFixDbContext>(), Path.Combine(datosPrivados, "Respaldos")));
if (!builder.Environment.IsEnvironment("Pruebas")) builder.Services.AddHostedService<CopiaDiaria>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.Cookie.Name = "TecnoFix.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Events.OnValidatePrincipal = async context =>
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<ITecnoFixDatos>();
        int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.UsuarioId == id);
        if (usuario == null || !usuario.Activo || usuario.Rol != context.Principal?.FindFirstValue(ClaimTypes.Role) || usuario.NombreUsuario != context.Principal?.Identity?.Name)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    };
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("consulta", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Ha realizado demasiados intentos. Espere un minuto y vuelva a intentar.", token);
    };
});
var app = builder.Build();
bool conexionLista = true;
if (!app.Environment.IsEnvironment("Pruebas"))
{
    using var scope = app.Services.CreateScope();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<TecnoFixDbContext>();
        await db.Database.MigrateAsync();
        await DatosIniciales.CrearUsuariosAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordService>());
    }
    catch (Exception ex) { conexionLista = false; app.Logger.LogError(ex, "No se pudo preparar la base TecnoFixDb."); }
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.Use(async (context, siguiente) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    if (!conexionLista && !context.Request.Path.StartsWithSegments("/Home/SinConexion"))
    {
        context.Response.Redirect("/Home/SinConexion");
        return;
    }
    await siguiente();
});
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
public partial class Program
{
}
