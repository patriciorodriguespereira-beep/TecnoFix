using TecnoFix.Infraestructura.Servicios;
namespace TecnoFix.Web.Servicios;

public class CopiaDiaria : BackgroundService
{
    private readonly IServiceScopeFactory scopes;
    private readonly ILogger<CopiaDiaria> logger;

    public CopiaDiaria(IServiceScopeFactory scopes, ILogger<CopiaDiaria> logger)
    {
        this.scopes = scopes;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var servicio = scope.ServiceProvider.GetRequiredService<RespaldoService>();
                Directory.CreateDirectory(servicio.Carpeta);
                if (!Directory.GetFiles(servicio.Carpeta, "TecnoFix_" + DateTime.Today.ToString("yyyyMMdd") + "_*.tfx").Any())
                    await servicio.CrearAsync();
            }
            catch (Exception e) { logger.LogError(e, "No se pudo completar el respaldo diario de TecnoFix."); }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
