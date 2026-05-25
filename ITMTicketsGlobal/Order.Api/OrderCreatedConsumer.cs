using MassTransit;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Order.Api
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;

        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var datos = context.Message;
            _logger.LogInformation("[Fila CloudAMQP] Procesando orden {OrderId} para el evento {EventoId}...", datos.OrderId, datos.EventoId);

            // Simulación de procesamiento
            await Task.Delay(2000);

            _logger.LogInformation("Boleta generada exitosamente en segundo plano para la sede: {Sede}", datos.Sede);

            try
            {
                // Conexión directa al Hub de SignalR expuesto por tu Gateway (Puerto 7107)
                var hubConnection = new HubConnectionBuilder()
                    .WithUrl("https://localhost:7107/ticketHub")
                    .Build();

                await hubConnection.StartAsync();

                // Enviamos el mensaje en tiempo real a la app móvil
                await hubConnection.InvokeAsync("EnviarMensaje", "SistemaITM", $"¡Tu boleta para la sede {datos.Sede} ha sido generada y confirmada con éxito!");

                await hubConnection.StopAsync();
                _logger.LogInformation("Notificación en tiempo real enviada a la App Móvil a través de SignalR.");
            }
            catch (Exception ex)
            {
                _logger.LogError("No se pudo enviar la notificación en tiempo real, pero la orden quedó guardada: {Message}", ex.Message);
            }
        }
    }
}