/// <summary>
/// Manages product catalogue queries and inventory levels for the e-commerce
/// </summary>
public interface IStockService
{
    /// <summary>
    /// Returns all products matching the query, or the full catalogue if empty
    /// </summary>
    List<Product> SearchProducts(string? searchQuery);
    bool HasStock(int productId, int amount);
    bool ReduceStock(int productId, int amount);
    Product? GetProductById(int productId);

/// <summary>
/// Restores all product quantities to their baseline for the test isolation
/// </summary>
    void ResetStock();
}