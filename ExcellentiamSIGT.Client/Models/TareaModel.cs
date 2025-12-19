namespace ExcellentiamSIGT.Client.Models
{
    // Modelo para recibir la lista de tareas (GET /api/tareas)
    public class TareaRespuesta
    {
        public int ID { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateOnly? FechaVencimiento { get; set; }
        public string Estado { get; set; }
        public string AsignadoA { get; set; } // Viene de la Vista SQL

        // Propiedad de conveniencia para la edición
        public bool IsEditing { get; set; }
    }

    // Modelo para enviar datos nuevos o actualizados (POST /api/tareas, PUT /api/tareas/{id})
    public class TareaCreacion
    {
        public int UsuarioID { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateOnly? FechaVencimiento { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Valor por defecto
    }
}
