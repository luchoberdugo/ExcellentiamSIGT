using System.Data;
using System.Data.SqlClient;
using ExcellentiamSIGT.API.DTOs;

namespace ExcellentiamSIGT.API.Services
{
    // Usamos el modificador 'public' para que el Dependency Injection pueda acceder
    public class TareaService
    {
        private readonly string _connectionString;

        // Constructor que recibe la cadena de conexión inyectada desde Program.cs
        public TareaService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ------------------ CRUD: CREAR (POST) ------------------
        public async Task<int> CrearTareaAsync(TareaCreacionDTO dto)
        {
            // Usamos 'using' para asegurar que la conexión se cierre y libere recursos
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_CrearTarea", connection);

            // Requisito de Seguridad: Usar Parámetros (Consultas Parametrizadas)
            command.CommandType = CommandType.StoredProcedure;

            // Añadir Parámetros al SP
            command.Parameters.AddWithValue("@UsuarioID", dto.UsuarioID);
            command.Parameters.AddWithValue("@Titulo", dto.Titulo);
            command.Parameters.AddWithValue("@Descripcion", dto.Descripcion);
            // El campo DateOnly de .NET se convierte bien a SQL Date
            command.Parameters.AddWithValue("@FechaVencimiento", (object)dto.FechaVencimiento ?? DBNull.Value);

            await connection.OpenAsync();

            // Ejecutar el SP que devuelve el nuevo ID (usando SCOPE_IDENTITY() en el SQL)
            var result = await command.ExecuteScalarAsync();

            // Si la ejecución fue exitosa, devolvemos el nuevo ID
            return result != null ? Convert.ToInt32(result) : 0;
        }


        // ------------------ CRUD: LEER TODO (GET) ------------------
        public async Task<List<TareaRespuestaDTO>> ObtenerTodasAsync()
        {
            var tareas = new List<TareaRespuestaDTO>();
            // Usamos la Vista que creamos en SQL: vw_TareasConUsuario
            var sql = "SELECT * FROM vw_TareasConUsuario ORDER BY FechaCreacion DESC";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            // Leer los resultados fila por fila y mapearlos al DTO de respuesta
            while (await reader.ReadAsync())
            {
                tareas.Add(new TareaRespuestaDTO
                {
                    ID = reader.GetInt32("TareaID"), // Nombre de columna de la Vista
                    Titulo = reader.GetString("Titulo"),
                    Descripcion = reader.GetString("Descripcion"),
                    Estado = reader.GetString("Estado"),
                    FechaCreacion = reader.GetDateTime("FechaCreacion"),
                    AsignadoA = reader.GetString("AsignadoA") // Campo obtenido del JOIN
                    // Otros campos...
                });
            }

            return tareas;
        }

        // Aquí irían los métodos ActualizarTareaAsync (PUT) y EliminarTareaAsync (DELETE)
        // Se usaría el sp_ActualizarTarea para el PUT.
    }
}
