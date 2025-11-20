using Microsoft.EntityFrameworkCore;
public interface IProductService
{
    Task<List<Products>> GetAllProducts();
    Task<bool> AddToCart(string sessionId, Guid productId, int qty);
    Task<List<Cart>> GetCartBySession(string sessionId);
}

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

//Get All Products
    public async Task<List<Products>> GetAllProducts()
    {
        return await _db.Products.ToListAsync();
    }

//Tambahkan Ke keranjang
    public async Task<bool> AddToCart(string sessionId, Guid productId, int qty)
    {
        if (qty < 1) qty = 1;

        var existingCart = await _db.Cart
            .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductsId == productId);

        if (existingCart != null)
        {
            existingCart.Qty += qty;
            existingCart.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var cart = new Cart
            {
                SessionId = sessionId,
                ProductsId = productId,
                Qty = qty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Cart.Add(cart);
        }

        await _db.SaveChangesAsync();
        return true;
    }

//Mendapatkan Data Keranjang berdasarkan session
    public async Task<List<Cart>> GetCartBySession(string sessionId)
    {
        return await _db.Cart
            .Where(c => c.SessionId == sessionId)
            .Include(c => c.Products)
            .ToListAsync();
    }
}