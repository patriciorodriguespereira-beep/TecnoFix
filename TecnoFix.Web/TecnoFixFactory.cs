using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TecnoFix.Infraestructura.Data;
namespace TecnoFix.Web;

public class TecnoFixFactory : IDesignTimeDbContextFactory<TecnoFixDbContext>
{
    public TecnoFixDbContext CreateDbContext(string[] args)
    {
        string carpeta = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(carpeta, "appsettings.json")))
            carpeta = Path.Combine(carpeta, "TecnoFix.Web");
        if (!File.Exists(Path.Combine(carpeta, "appsettings.json")))
            carpeta = AppContext.BaseDirectory;
        var config = new ConfigurationBuilder().SetBasePath(carpeta).AddJsonFile("appsettings.json").AddEnvironmentVariables().Build();
        var opciones = new DbContextOptionsBuilder<TecnoFixDbContext>().UseSqlServer(config.GetConnectionString("TecnoFixDb")).Options;
        return new TecnoFixDbContext(opciones);
    }
}
