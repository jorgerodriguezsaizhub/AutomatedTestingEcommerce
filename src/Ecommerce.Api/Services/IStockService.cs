public interface IStockService
{
    List<Product> SearchProducts(string? searchQuery);
    bool HasStock(int productId, int amount);
    bool ReduceStock(int productId, int amount);
    Product? GetProductById(int productId);

    void ResetStock();
}