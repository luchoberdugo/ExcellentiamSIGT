using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ExcellentiamSIGT.Worker
{
    // Worker hereda de BackgroundService (Módulo 8) para crear un proceso de fondo.
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ReporteQueueService _queueService;

        // Inyección de Dependencia: Recibe el Logger (para escribir en la consola) y la cola.
        public Worker(ILogger<Worker> logger, ReporteQueueService queueService)
        {
            _logger = logger;
            _queueService = queueService;
        }

        // Requisito: Método ExecuteAsync - Contiene el bucle principal.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker Service iniciado y listo para hacer Polling...");

            // Bucle principal: se ejecuta mientras el sistema no reciba una señal de cancelación.
            while (!stoppingToken.IsCancellationRequested)
            {
                // Requisito: Resistencia - Bloque try-catch de alto nivel.
                // Si algo falla dentro de este bloque (ej: error de DB o archivo),
                // el catch lo manejará y el bucle 'while' CONTINUARÁ a la siguiente iteración.
                try
                {
                    // Requisito: Polling (Verificar si hay mensajes en la cola simulada)
                    if (_queueService.TryDequeue(out var requestMessage))
                    {
                        _logger.LogWarning(">> [TAREA RECIBIDA] Iniciando generación de reporte para: {Message}", requestMessage);

                        // --- SIMULACIÓN DE TAREA LENTA ---
                        int delayInSeconds = 15; // Simulación de un proceso que tarda 15 segundos
                        _logger.LogInformation("   Simulando un cálculo complejo. Esperando {Delay} segundos...", delayInSeconds);
                        await Task.Delay(delayInSeconds * 1000, stoppingToken);
                        // ----------------------------------

                        _logger.LogWarning("<< [TAREA TERMINADA] Reporte generado y notificado (simulado).");
                    }
                    else
                    {
                        // Mensaje de Polling cuando no hay trabajo
                        _logger.LogInformation("Polling: Cola vacía. En espera...");
                    }
                }
                catch (Exception ex)
                {
                    // Registra el error pero el servicio NO se detiene (Resistencia).
                    _logger.LogError(ex, "ERROR DE RESISTENCIA: Se ha producido un error en una iteración del Worker. El servicio continuará el Polling.");
                }

                // Requisito: Flujo Asíncrono (Polling) - Espera 30 segundos antes de la siguiente revisión.
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            _logger.LogInformation("Worker Service detenido.");
        }
    }
}
