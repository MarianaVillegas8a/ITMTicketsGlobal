using Microsoft.AspNetCore.Mvc;
using System;

namespace Price.Api.Controllers
{
    [ApiController]
    [Route("api/prices")]
    public class PriceController : ControllerBase
    {
        // Eliminamos la variable _cache para que no intente buscar a Redis

        [HttpGet("{eventoId}/{sede}")]
        public IActionResult GetPrice(int eventoId, string sede)
        {
            // Simulamos la respuesta directa de la base de datos de ITM-Tickets
            decimal precioBase = 150000; // COP base para Medellín
            string moneda = "COP";

            if (!string.IsNullOrEmpty(sede) && sede.ToLower() == "madrid")
            {
                precioBase = 45; // Euros para la sede de Madrid
                moneda = "EUR";
            }

            return Ok(new
            {
                EventoId = eventoId,
                Sede = sede,
                Precio = precioBase,
                Moneda = moneda,
                FechaCalculo = DateTime.UtcNow
            });
        }
    }
}