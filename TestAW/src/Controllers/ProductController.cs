using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IGuestSessionService _sessionService;

    private readonly IProductService _productService;

    public ProductController(IProductService productService, IGuestSessionService sessionService)
    {
        _productService = productService;
        _sessionService = sessionService;
    }

    // GET: api/product
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productService.GetAllProducts();
        return Ok(products);
    }

    // POST: api/product/addtocart
    [HttpPost("addtocart")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        var sessionId = _sessionService.GetOrCreateSessionId(HttpContext);
        
        var result = await _productService.AddToCart(sessionId, request.ProductId, request.Qty);
        
        if (result)
            return Ok(new { message = "Product added to cart" });
        
        return BadRequest(new { message = "Failed to add product" });
    }

    // GET: api/product/cart
    [HttpGet("cart")]
    public async Task<IActionResult> GetCart()
    {
        var sessionId = _sessionService.GetOrCreateSessionId(HttpContext);
        
        var cart = await _productService.GetCartBySession(sessionId);
        
        return Ok(cart);
    }
}

public class AddToCartRequest
{
    public Guid ProductId { get; set; }
    public int Qty { get; set; } = 1;
}