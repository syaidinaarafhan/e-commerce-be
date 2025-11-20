using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

//Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = new MySqlServerVersion(new Version(9, 0, 0));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, serverVersion)
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors()
);


//MVC Controllers
builder.Services.AddControllers();


//Registrasi Service
builder.Services.AddHttpClient();
builder.Services.AddHostedService<OrderCleanupService>();
builder.Services.AddScoped<IMidtransService, MidtransService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IGuestSessionService, GuestSessionService>();


var app = builder.Build();


// Pemakaian Cors
app.UseCors("AllowFrontend");

// HTTPS Redirect
app.UseHttpsRedirection();

// Map Controllers
app.MapControllers();

app.Run();
