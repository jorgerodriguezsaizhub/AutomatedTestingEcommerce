var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IStockService, InMemoryStockService>();
builder.Services.AddSingleton<IPaymentGateway, DummyPaymentGateway>();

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

app.MapGet("/api/products", (string? search, IStockService stockService) =>
{
    List<Product> searchedProducts = stockService.SearchProducts(search);

    return Results.Ok(searchedProducts);
});

app.MapPost("/api/checkout", (CheckoutRequest request, IPaymentGateway paymentService, IStockService stockService) =>
{
    decimal total = 0;
    if (request.Items.Length == 0)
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
    

app.Run(


);


public partial class Program { }