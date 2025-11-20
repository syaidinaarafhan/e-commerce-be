using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IGuestSessionService _sessionService;
    private readonly IConfiguration _config;

    public OrderController(
        IOrderService orderService, 
        IGuestSessionService sessionService, 
        IConfiguration config
        )
    {
        _orderService = orderService;
        _sessionService = sessionService;
        _config = config;
    }

    // POST: api/order/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        var sessionId = _sessionService.GetOrCreateSessionId(HttpContext);

        var (success, orderId, message) = await _orderService.CreateOrder(sessionId, request);

        if (!success)
            return BadRequest(new { message });

        return Ok(new
        {
            message,
            orderId,
        });
    }

    // GET: api/order/history
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] string email)
    {
        var result = await _orderService.GetHistory(email);
        return Ok(result);
    }
}