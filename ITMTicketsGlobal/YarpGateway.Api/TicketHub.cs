using Microsoft.AspNetCore.SignalR;

namespace YarpGateway.Api
{
    public class TicketHub : Hub
    {
       
        public async Task EnviarMensaje(string usuario, string mensaje)
        {
            await Clients.All.SendAsync("RecibirNotificacion", usuario, mensaje);
        }
    }
}