using System;
using System.Text;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidation();
// HTTP client used by Eureka registration background service
builder.Services.AddHttpClient();
// Register Eureka registration hosted service (will register this .NET app with Eureka)
builder.Services.AddHostedService<EurekaRegistrationService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Apply pending migrations on startup
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
        db.Database.Migrate();
    }
}
catch (Exception ex)
{
    app.Services.GetRequiredService<ILogger<Program>>().LogError(ex, "Migration failed");
}

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
    app.MapOpenApi();
// }

app.UseHttpsRedirection();

app.UseCors();

app.MapGet("/orders", async (OrderDbContext db) =>{
    var orders = await db.Orders.ToListAsync();

    return Results.Ok(orders);
} );
    

app.MapGet("/orders/{id}", async (int id, OrderDbContext db) =>
    await db.Orders.FindAsync(id)
        is Order order
            ? Results.Ok(order)
            : Results.NotFound());
app.MapPost("/orders", async (Order order, OrderDbContext db) =>
{
    db.Orders.Add(order);
    await db.SaveChangesAsync();

    // Read RabbitMQ host from configuration (supports environment variable RabbitMQ__Host)
    var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
    var factory = new ConnectionFactory { HostName = rabbitHost };
    // Use the async connection/channel APIs (simple overloads) so we don't rely on CreateChannelOptions
    using var connection = await factory.CreateConnectionAsync();
    using var channel = await connection.CreateChannelAsync();

    await channel.QueueDeclareAsync(queue: "order-queue", durable: true, exclusive: false, autoDelete: false,
        arguments: null);

    // Serialize with camelCase so Spring/Jackson consumer can bind fields
    var jsonOptions = new System.Text.Json.JsonSerializerOptions
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };
    var message = System.Text.Json.JsonSerializer.Serialize(order, jsonOptions);
    var body = Encoding.UTF8.GetBytes(message);

    await channel.BasicPublishAsync(exchange: "order-exchange", routingKey: "order.created", body: body);
    return Results.Created($"/orders/{order.Id}", order);
});

app.MapPut("/orders/{id}", async (int id, Order inputOrder, OrderDbContext db) =>
{
    var order = await db.Orders.FindAsync(id);

    if (order is null) return Results.NotFound();

    order.InvoiceNumber = inputOrder.InvoiceNumber;
    order.GrandTotal = inputOrder.GrandTotal;
    order.CustomerId = inputOrder.CustomerId;
    order.OrderStatus = inputOrder.OrderStatus;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/orders/{id}", async (int id, OrderDbContext db) =>
{
    var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id);
    if (order is not null)
    {
        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return Results.Ok(order);
    }

    return Results.NotFound();
});




app.Run();

internal class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders { get; set; }
}

class Order
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }

    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public bool OrderStatus { get; set; } = false;
}

// Lightweight Eureka registration service (no external dependency).
// Registers this service with a Eureka server and sends periodic heartbeats.
public class EurekaRegistrationService : IHostedService, IDisposable
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;
    private Timer? _timer;
    private readonly string _eurekaBaseUrl;
    private readonly string _appName = "orders";
    private readonly string _instanceId;
    private readonly string _hostName;
    private readonly int _port = 80;

    public EurekaRegistrationService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _httpFactory = httpFactory;
        _config = config;
    // Prefer an explicit service hostname if provided via env (docker container name),
    // fall back to the container's hostname.
    _hostName = _config["SERVICE_HOST"] ?? Dns.GetHostName();
        _instanceId = _hostName + ":" + Guid.NewGuid().ToString();
        _eurekaBaseUrl = _config["EUREKA__CLIENT__SERVICEURL__DEFAULTZONE"] ?? _config["eureka:client:service-url:defaultZone"] ?? "http://eureka-server:8761/eureka/";
        if (!_eurekaBaseUrl.EndsWith('/')) _eurekaBaseUrl += '/';
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpFactory.CreateClient();
            var appNameUpper = _appName.ToUpperInvariant();

                        var xml = $@"<instance>
                <instanceId>{_instanceId}</instanceId>
                    <hostName>{_hostName}</hostName>
                    <app>{appNameUpper}</app>
                    <ipAddr>{_hostName}</ipAddr>
                <status>UP</status>
                <port enabled=""true"">{_port}</port>
                <securePort enabled=""false"">443</securePort>
                <dataCenterInfo class=""com.netflix.appinfo.InstanceInfo$DefaultDataCenterInfo"">
                    <name>MyOwn</name>
                </dataCenterInfo>
                <homePageUrl>http://{_hostName}:{_port}/</homePageUrl>
                <statusPageUrl>http://{_hostName}:{_port}/actuator/info</statusPageUrl>
                <healthCheckUrl>http://{_hostName}:{_port}/actuator/health</healthCheckUrl>
                <vipAddress>{_appName}</vipAddress>
                <secureVipAddress>{_appName}</secureVipAddress>
            </instance>";

            var content = new StringContent(xml, Encoding.UTF8, "application/xml");
            // POST to /eureka/apps/{appName}
            var resp = await client.PostAsync(_eurekaBaseUrl + $"apps/{appNameUpper}", content, cancellationToken);
            // Start heartbeat timer (30s interval)
            _timer = new Timer(_ => _ = HeartbeatAsync(), null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
        }
        catch
        {
            // swallow - compose healthchecks will reflect registration status; logs visible in container
        }
    }

    private async Task HeartbeatAsync()
    {
        try
        {
            var client = _httpFactory.CreateClient();
            var appNameUpper = _appName.ToUpperInvariant();
            var resp = await client.PutAsync(_eurekaBaseUrl + $"apps/{appNameUpper}/{_instanceId}", null);
        }
        catch
        {
            // ignore
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        try
        {
            var client = _httpFactory.CreateClient();
            var appNameUpper = _appName.ToUpperInvariant();
            await client.DeleteAsync(_eurekaBaseUrl + $"apps/{appNameUpper}/{_instanceId}");
        }
        catch
        {
            // ignore
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}

