public class Products
{
    public Guid ProductsId { get; set; } = Guid.NewGuid();
    public string? Nama { get; set; }
    public decimal? Harga { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}