var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IStockService, InMemoryStockService>();
builder.Services.AddSingleton<IPaymentGateway, DummyPaymentGateway>();
builder.Services.AddSingleton<ChaosService>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/cart", (CartRequest cartRequest, IStockService stockService) =>
{
    if (!stockService.HasStock(cartRequest.ProductId, cartRequest.Amount))
    {
        return Results.BadRequest(new { message = "Not enough stock" });
    }

    return Results.Ok(new { message = "Product added to cart", cartRequest.ProductId, cartRequest.Amount });
});

app.MapPost("/api/login", (LoginRequest request) =>
{
    if(request == null)
    {
        return Results.BadRequest(new { message = "Credentials are empty or incomplete" });
    }
    if (request.UserName != "admin" || request.Password != "1234")
    {
        return Results.Unauthorized();
    }
    return Results.Ok(new { message = "Successful Login", request.UserName, token = "fake-jwt-token-123" });
});

app.MapGet("/api/products", async (string? search, IStockService stockService, ChaosService chaosService) =>
{
    // 2.5s delay intentionally breaches the k6 threshold established
    if (chaosService.CurrentBug == BugTypes.SlowProducts) await Task.Delay(2500);
    if (chaosService.CurrentBug == BugTypes.EmptyProducts) return Results.Ok(new List<Product>());

    List<Product> searchedProducts = stockService.SearchProducts(search);

    return Results.Ok(searchedProducts);
});

app.MapPost("/api/checkout", (CheckoutRequest request, IPaymentGateway paymentService, IStockService stockService, ChaosService chaosService) =>
{
    if (chaosService.CurrentBug == BugTypes.Checkout500) return Results.StatusCode(500);
    decimal total = 0;
    if (request.Items is null || request.Items.Length == 0)
    {
        return Results.BadRequest(new { message = "Cart is empty" });
    }
    foreach (CartRequest item in request.Items)
    {
        Product? tempProduct = stockService.GetProductById(item.ProductId);
        if (tempProduct == null)
        {
            return Results.NotFound(new { message = $"Product {item.ProductId} not found" });
        }

        if (stockService.HasStock(item.ProductId, item.Amount))
        {
            total += tempProduct.Price * item.Amount;
        }
        else
        {
            return Results.BadRequest(new { message = "No stock", tempProduct.Name });
        }
    }

    bool paymentSuccess = paymentService.ProcessPayment(total);

    if (!paymentSuccess) return Results.BadRequest(new { message = "Payment rejected" });

    foreach (CartRequest item in request.Items)
    {
        stockService.ReduceStock(item.ProductId, item.Amount);
    }

    return Results.Ok(new { message = "Payment accepted", paymentSuccess });
});

app.MapPost("/api/reset", (IStockService stockService) =>
{
    stockService.ResetStock();
    return Results.Ok(new { message = "Stock has been reset" });
});

app.MapGet("/api/chaos", (ChaosService chaosService) =>
{
    return Results.Ok(new { activeBug = chaosService.CurrentBug.ToString() });
});

app.MapPost("/api/chaos/{bugType}", (string bugType, HttpContext context, ChaosService chaosService) =>
{
    string? providedKey = context.Request.Headers["X-Chaos-Key"];
    string? expectedKey = Environment.GetEnvironmentVariable("CHAOS_SECRET_KEY");

    if (string.IsNullOrEmpty(expectedKey) || providedKey != expectedKey)
    {
        return Results.Unauthorized();
    }

    BugTypes? parsedBug = bugType.ToLower() switch
    {
        "none" => BugTypes.None,
        "checkout-500" => BugTypes.Checkout500,
        "slow-products" => BugTypes.SlowProducts,
        "empty-products" => BugTypes.EmptyProducts,
        _ => null
    };

    if (parsedBug == null) return Results.BadRequest(new { message = "Invalid bug type" });

    chaosService.CurrentBug = parsedBug.Value;
    return Results.Ok(new { activeBug = parsedBug.Value.ToString()});
});

app.Run();

// Exposed as partial so it can be bootstraped in integration tests.
public partial class Program { }