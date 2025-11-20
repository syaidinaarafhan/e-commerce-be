public class OrderItems
{
    public Guid OrderItemsId { get; set; } = Guid.NewGuid();
    public Guid ProductsId { get; set; }
    public Products? Products { get; set; }
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }
    public int Qty { get; set; }
    public decimal Harga { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

