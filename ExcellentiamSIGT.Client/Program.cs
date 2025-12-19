using ExcellentiamSIGT.Client;
using ExcellentiamSIGT.Client.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configuración de la URL base para el Frontend
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. Configuración de HttpClient (Requisito: Uso de HttpClient Inyectado)
// Esto crea un cliente HTTP preconfigurado para que Blazor lo use en las llamadas a la API.
builder.Services.AddScoped(sp => new HttpClient
{
    // La URL de tu API. En desarrollo, suele ser http://localhost:PUERTO_DEL_API/
    // Debes obtener el puerto de tu proyecto ExcellentiamSIGT.API (generalmente 5000-7000).
    BaseAddress = new Uri("http://localhost:5200/")
});

await builder.Build().RunAsync();
