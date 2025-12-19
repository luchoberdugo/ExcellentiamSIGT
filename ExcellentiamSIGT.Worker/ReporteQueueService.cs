using System.Collections.Concurrent;

namespace ExcellentiamSIGT.Worker
{
    // Propósito: Simular una cola de mensajes para desacoplar el API del Worker.
    // Usamos ConcurrentQueue para ser "thread-safe" (seguro en hilos), lo que aumenta la resistencia.
    public class ReporteQueueService
    {
        // ConcurrentQueue: Colección segura para usar con múltiples hilos.
        private readonly ConcurrentQueue<string> _reportRequests = new ConcurrentQueue<string>();

        // El API llamaría a esto para "enviar" un mensaje.
        public void Enqueue(string message)
        {
            _reportRequests.Enqueue(message);
        }

        // El Worker llama a esto para "tomar" la tarea. TryDequeue no falla si está vacía.
        public bool TryDequeue(out string message)
        {
            return _reportRequests.TryDequeue(out message);
        }
    }
}