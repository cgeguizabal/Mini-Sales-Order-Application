namespace MiniSalesOrder.Api.Models
{
    public class OrderStatusHistory
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public OrderStatus FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public Order Order { get; set; } = null!;
    }
}
