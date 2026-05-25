using Grpc.Core;

namespace Inventory.Api.Services
{
    // Usamos la ruta global completa (global::) para obligar a Visual Studio a encontrar la base real de gRPC
    public class InventarioService : global::Inventory.Api.InventarioService.InventarioServiceBase
    {
        private readonly ILogger<InventarioService> _logger;
        private static int _stockBoletas = 150;

        public InventarioService(ILogger<InventarioService> logger)
        {
            _logger = logger;
        }

        public override Task<global::Inventory.Api.CupoResponse> VerificarCupo(global::Inventory.Api.CupoRequest request, ServerCallContext context)
        {
            _logger.LogInformation("gRPC RECIBIDO: Verificando stock para el Evento Nro: {EventoId}", request.EventoId);

            bool hayCupo = _stockBoletas > 0;

            if (hayCupo)
            {
                _stockBoletas--;
            }

            return Task.FromResult(new global::Inventory.Api.CupoResponse
            {
                Disponible = hayCupo,
                StockActual = _stockBoletas
            });
        }
    }
}