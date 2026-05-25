using Microsoft.AspNetCore.Mvc;
using MassTransit;

namespace Order.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public OrderController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost("buy")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
        {
            var orderId = Guid.NewGuid();

            // Publicamos el evento asíncronamente directo a CloudAMQP
            await _publishEndpoint.Publish(new OrderCreatedEvent
            {
                OrderId = orderId,
                EventoId = request.EventoId,
                Sede = request.Sede,
                Total = request.Sede.ToLower() == "madrid" ? 45 : 150000,
                FechaCreacion = DateTime.UtcNow
            });

            return Ok(new
            {
                Mensaje = "¡Orden recibida! Boleta encolada con éxito en el clúster de CloudAMQP.",
                OrderId = orderId
            });
        }
    }

    public class OrderRequest
    {
        public int EventoId { get; set; }
        public string Sede { get; set; } = string.Empty;
    }
}