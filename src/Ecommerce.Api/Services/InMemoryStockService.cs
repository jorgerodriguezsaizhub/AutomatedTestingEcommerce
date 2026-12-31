/// <summary>
/// Thread-safe in-memory catalogue seeded with stock values for automated testing
/// </summary>
public class InMemoryStockService : IStockService
{
    // avoids 2 simultaneous http requests, guards stock mutation and resets against race conditions
    private readonly Lock _syncLock = new();
    private readonly List<Product> _products;

    public InMemoryStockService()
    {
        _products =
        [
            new Product(1, "Amazing Product", 1000, 5, "/images/Amazing.jpg"),
            new Product(2, "Great Product", 100, 10, "/images/Great.jpg"),
            new Product(3, "Meh Product", 10, 50, "/images/Meh.jpg"),
            new Product(4, "Bad Product", 1, 500, "/images/Bad.jpg")
        ];
    }
    public List<Product> SearchProducts(string? searchQuery)
    {
        lock (_syncLock)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return _products.ToList();
            }
            return _products.Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }

    public bool HasStock(int productId, int amount)
    {
        if (amount <= 0) return false;

        lock (_syncLock)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            return product is not null && product.Stock >= amount;
        }
    }

    public bool ReduceStock(int productId, int amount)
    {
        if (amount <= 0) return false;

        lock (_syncLock)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product is null || product.Stock < amount) return false;

            product.Stock -= amount;
            return true;
        }
    }

    public Product? GetProductById(int productId)
    {
        lock (_syncLock)
        {
            return _products.FirstOrDefault(p => p.Id == productId);
        }
    }

    public void ResetStock()
    {
        lock (_syncLock)
        {
            _products[0].Stock = 5;
            _products[1].Stock = 10;
            _products[2].Stock = 50;
            _products[3].Stock = 500;
        }
    }
}