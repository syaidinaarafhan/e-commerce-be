public class Order
{
    public Guid OrderId { get; set; } = Guid.NewGuid();
    public string? Nama { get; set; }
    public string? Email { get; set; }
    public string? Alamat { get; set; }
    public string? NomorHp { get; set; }
    public string? TransactionId { get; set; }
    public Statustransaksi Status { get; set; } = Statustransaksi.pending;
    public string? PaymentType { get; set; }
    public string? TransactionStatus { get; set; }
    public string? Bank { get; set; }
    public string? VaNumber { get; set; }
    public string? SignatureKey { get; set; }
    public string? FraudStatus { get; set; }
    public string Currency { get; set; } = "IDR";
    public string? SnapToken { get; set; }
    public decimal? Total_harga { get; set; }
    public DateTime? TransactionTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime ExpiredTime { get; set; } = DateTime.UtcNow.AddHours(1);
    public List<OrderItems> OrderItems { get; set; } = [];
}


public enum Statustransaksi
{
    pending,
    settlement,
    success, 
    expire,
    cancel,
    deny
}