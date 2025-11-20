using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMidtransService _midtransService;
    private readonly IConfiguration _config;

    public PaymentController(AppDbContext db, IMidtransService midtransService, IConfiguration config)
    {
        _db = db;
        _midtransService = midtransService;
        _config = config;
    }

    // POST: api/payment/token
    [HttpPost("token")]
    public async Task<IActionResult> GenerateSnapToken([FromBody] GenerateTokenRequest request)
    {
        try
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Products)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            var midtransRequest = new
            {
                transaction_details = new
                {
                    order_id = order.OrderId.ToString(),
                    gross_amount = (int)order.Total_harga.GetValueOrDefault()
                },
                customer_details = new
                {
                    first_name = order.Nama ?? "Customer",
                    email = order.Email ?? "customer@example.com",
                    phone = order.NomorHp ?? ""
                },
                item_details = order.OrderItems.Select(oi => new
                {
                    id = oi.ProductsId.ToString(),
                    name = oi.Products?.Nama ?? "Product",
                    price = (int)(oi.Products?.Harga ?? 0),
                    quantity = oi.Qty
                }).ToList(),
                credit_card = new
                {
                    secure = true
                },
                callbacks = new
                { // url redirect setelah pembayaran bisa juga lgsg dri midtransnya
                    finish = "http://localhost:5173/home",
                    error = "http://localhost:5173/home",
                }
            };

            var result = await _midtransService.CreateTransaction(midtransRequest);

            order.TransactionId = order.OrderId.ToString();
            order.UpdatedAt = DateTime.UtcNow;
            order.SnapToken = result.Token;
            order.ExpiredTime = DateTime.UtcNow.AddHours(1);
            await _db.SaveChangesAsync();

            return Ok(new { 
                token = result.Token, 
                redirect_url = result.Redirect_url,
                order_id = order.OrderId
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GenerateSnapToken ERROR: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // POST: api/payment/notification
    [HttpPost("notification")]
    [Consumes("application/json")]
    public async Task<IActionResult> ReceiveNotification([FromBody] MidtransNotification payload)
    {
        try
        {
            Console.WriteLine("=== Midtrans Notification Received ===");
            Console.WriteLine(JsonConvert.SerializeObject(payload, Formatting.Indented));

            var orderId = payload.order_id;

            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.TransactionId == orderId || o.OrderId.ToString() == orderId);

            if (order == null)
            {
                Console.WriteLine($"Order not found: {orderId}");
                return NotFound(new { message = "Order not found" });
            }

            // Update payment details
            order.PaymentType = payload.payment_type;
            order.TransactionStatus = payload.transaction_status;
            order.FraudStatus = payload.fraud_status;
            order.TransactionTime = DateTime.Parse(payload.transaction_time);

            // Handle VA numbers
            if (payload.va_numbers != null && payload.va_numbers.Any())
            {
                order.VaNumber = payload.va_numbers[0].va_number;
                order.Bank = payload.va_numbers[0].bank;
            }

            // Update order status
            switch (payload.transaction_status?.ToLower())
            {
                case "settlement":
                case "capture":
                    order.Status = Statustransaksi.success;
                    break;

                case "pending":
                    order.Status = Statustransaksi.pending;
                    break;

                case "deny":
                    order.Status = Statustransaksi.deny;
                    break;

                case "expire":
                    order.Status = Statustransaksi.expire;
                    break;

                case "cancel":
                    order.Status = Statustransaksi.cancel;
                    break;

                default:
                    order.Status = Statustransaksi.pending;
                    break;
            }

            order.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Notification processed" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

public class GenerateTokenRequest
{
    public Guid OrderId { get; set; }
}

