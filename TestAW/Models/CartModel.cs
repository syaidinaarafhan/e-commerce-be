public class Cart
{
    public Guid CartId { get; set; } = Guid.NewGuid();
    public string SessionId { get; set; } = string.Empty;
    public Guid ProductsId { get; set; }
    public Products? Products { get; set; }
    public int Qty { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}