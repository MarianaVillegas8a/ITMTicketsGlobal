namespace Order.Api
{
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public int EventoId { get; set; }
        public string Sede { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}