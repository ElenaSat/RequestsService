using RequestsService.Api.Extensions;
using Microsoft.Extensions.Logging;

// Configurar un logger de respaldo antes del bloque try-catch
var logger = LoggerFactory.Create(logging => logging.AddConsole()).CreateLogger<Program>();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configuración de servicios (DI)
    builder.Services.AddRequestsServices(builder.Configuration);

    // Construcción de la app
    var app = builder.Build();

    // Configuración del pipeline HTTP
    app.UseRequestPipeline();

    app.Run();
}
catch (Exception ex)
{
    // Usar el logger de respaldo para registrar la excepción
    logger.LogCritical(ex, "Se produjo una excepción crítica al iniciar la aplicación.");

    // Permitir que la excepción se propague
    throw;
}

// Hacer la clase implícita Program pública para que los proyectos de prueba puedan acceder a ella
public partial class Program { }
