var builder = WebApplication.CreateBuilder(args);

// Activar el motor de gRPC
builder.Services.AddGrpc();

var app = builder.Build();

// Mapear el servicio apuntando a la nueva carpeta Services
app.MapGrpcService<Inventory.Api.Services.InventarioService>();

app.MapGet("/", () => "Servidor gRPC de Inventario ITM corriendo de forma binaria.");

app.Run();