// Services/OrderService.cs
using Microsoft.EntityFrameworkCore;
public interface IOrderService
{
    Task<(bool success, Guid? orderId, string message)> CreateOrder(string sessionId, CheckoutRequest request);
    Task<List<object>> GetHistory(string email);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

//Buat Order
    public async Task<(bool success, Guid? orderId, string message)> CreateOrder(string sessionId, CheckoutRequest request)
    {
        var cartItems = await _db.Cart
            .Include(c => c.Products)
            .Where(c => c.SessionId == sessionId)
            .ToListAsync();

        if (!cartItems.Any())
            return (false, null, "Cart is empty");

        decimal totalHarga = cartItems.Sum(c => (c.Products!.Harga ?? 0) * c.Qty);

        var order = new Order
        {
            Nama = request.Nama,
            Email = request.Email,
            Alamat = request.Alamat,
            NomorHp = request.NomorHp,
            Status = Statustransaksi.pending,
            Total_harga = totalHarga,
            CreatedAt = DateTime.UtcNow
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        foreach (var cart in cartItems)
        {
            var orderItem = new OrderItems
            {
                OrderId = order.OrderId,
                ProductsId = cart.ProductsId,
                Qty = cart.Qty,
                Harga = cart.Products!.Harga ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            _db.OrderItems.Add(orderItem);
        }

        _db.Cart.RemoveRange(cartItems);
        await _db.SaveChangesAsync();

        return (true, order.OrderId, "Order created successfully");
    }

//Get History Pengguna
    public async Task<List<object>> GetHistory(string email)
    {
        var orders = await _db.Orders
            .Where(o => o.Email == email)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new {
                o.OrderId,
                o.Nama,
                total = o.Total_harga,
                o.Status,
                o.CreatedAt
            })
            .ToListAsync();

        return orders.Cast<object>().ToList();
    }

}

public class CheckoutRequest
{
    public string Nama { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Alamat { get; set; } = string.Empty;
    public string NomorHp { get; set; } = string.Empty;
}