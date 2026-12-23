public class Product( int id, string name, decimal price, int stock, string imageUrl)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public decimal Price { get; set; } = price;
    public int Stock { get; set; } = stock;
    public string ImageUrl { get; set; } = imageUrl;
}

public record LoginRequest(string UserName, string Password);
public record CartRequest(int ProductId, int Amount);

public record CheckoutRequest(CartRequest[] Items);