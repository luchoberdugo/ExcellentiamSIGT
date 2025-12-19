using ExcellentiamSIGT.Worker;
using Microsoft.Extensions.DependencyInjection; // Necesario para AddSingleton

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        // 1. Registrar ReporteQueueService como Singleton
        // Singleton garantiza que SÓLO haya una instancia de la cola compartida.
        services.AddSingleton<ReporteQueueService>();

        // 2. Registrar la clase Worker como un servicio que debe ejecutarse en el fondo.
        services.AddHostedService<Worker>();
    })
    .Build();

// **Líneas de Prueba (Opcional):**
// Esto es solo para probar que el Worker funciona apenas inicia, dándole una tarea.
// Lo puedes borrar cuando el API real esté listo para poner las tareas.
var queueService = host.Services.GetRequiredService<ReporteQueueService>();
queueService.Enqueue("Primer Reporte de Prueba al Iniciar el Worker");


await host.RunAsync();
