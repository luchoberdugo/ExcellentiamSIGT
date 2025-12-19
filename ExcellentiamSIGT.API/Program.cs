using System.Data.SqlClient; // Necesario para la conexión SQL
using ExcellentiamSIGT.API.Services; // Para inyectar nuestro servicio

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Servicios y Dependencias
// Obtener la cadena de conexión definida en appsettings.Development.json o Production.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Inyectar el Servicio de Tareas (Singleton/Scoped/Transient, aquí usamos Scoped)
// Esto permite que el servicio use la cadena de conexión.
builder.Services.AddScoped<TareaService>(sp => new TareaService(connectionString));

// Añadir Swagger/OpenAPI (para probar los endpoints fácilmente)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// *IMPORTANTE: Configuración CORS (para permitir que Blazor acceda a esta API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        builder =>
        {
            // En desarrollo se usa "*" (cualquier origen), en producción se usaría la URL específica del Front-End.
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});


var app = builder.Build();

// 2. Configuración del Middleware HTTP

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Habilitar el CORS Policy que definimos arriba
app.UseCors("AllowBlazorClient");
//app.UseHttpsRedirection(); // Se recomienda en producción

// 3. Mapeo de Endpoints (Aquí van las rutas de la API, las haremos en el siguiente paso)
app.MapGet("/api/tareas", async (TareaService service) =>
{
    // Endpoints Asíncronos (requisito de async/await)
    var tareas = await service.ObtenerTodasAsync();
    return Results.Ok(tareas); // HTTP 200 OK
}).WithName("GetTareas");

app.MapPost("/api/tareas", async (TareaCreacionDTO dto, TareaService service) =>
{
    if (string.IsNullOrEmpty(dto.Titulo))
    {
        return Results.BadRequest("El título de la tarea es obligatorio.");
    }

    var nuevoId = await service.CrearTareaAsync(dto);

    if (nuevoId > 0)
    {
        // HTTP 201 Created (Buena práctica para indicar que se creó un recurso)
        return Results.Created($"/api/tareas/{nuevoId}", new { ID = nuevoId });
    }

    return Results.Problem("No se pudo crear la tarea.");
}).WithName("PostTarea");

// Faltarían los endpoints PUT (Actualizar) y DELETE (Eliminar) que seguirían una estructura similar
// usando el servicio TareaService para llamar a los SPs correspondientes.

// 4. Mapeo del Endpoint de Tarea Lenta (Requisito de Procesamiento Asíncrono)
app.MapPost("/api/reporte/tareas-finalizadas", async (IQueueService queueService) =>
{
    // 1. Simular el envío de un mensaje a una cola
    // (Necesitaremos crear la interfaz IQueueService para simular esto)
    // queueService.EnqueueReportRequest(); 

    // 2. Responder inmediatamente con HTTP 202 Accepted
    // Indica que la solicitud fue aceptada para procesamiento, pero el trabajo NO ha terminado.
    return Results.Accepted();
}).WithName("PostReporte");

app.Run();