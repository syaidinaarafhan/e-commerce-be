using Microsoft.EntityFrameworkCore;

public class OrderCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderCleanupService> _logger;

    public OrderCleanupService(IServiceScopeFactory scopeFactory, ILogger<OrderCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderCleanupService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var now = DateTime.UtcNow;

                // Ambil order yang pending dan expired
                var expiredOrders = await context.Orders
                    .Where(o => o.Status == Statustransaksi.pending &&
                                o.ExpiredTime < now)
                    .ToListAsync(stoppingToken);

                if (expiredOrders.Any())
                {
                    _logger.LogInformation($"Deleting {expiredOrders.Count} expired pending orders...");

                    context.Orders.RemoveRange(expiredOrders);
                    await context.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation("Expired pending orders cleaned up.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during expired order cleanup");
            }

            // Cek lagi setelah 1 menit
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
