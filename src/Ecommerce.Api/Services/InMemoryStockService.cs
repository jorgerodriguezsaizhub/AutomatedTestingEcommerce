using System.Diagnostics;

public class InMemoryStockService : IStockService
{
    Product product1 = new Product(1, "Amazing Product", 1000, 5, "/images/Amazing.jpg");
    Product product2 = new Product(2, "Great Product", 100, 10, "/images/Great.jpg");
    Product product3 = new Product(3, "Meh Product", 10, 50, "/images/Meh.jpg");
    Product product4 = new Product(4, "Bad Product", 1, 500, "/images/Bad.jpg");
    List<Product> products = new List<Product>();
    public InMemoryStockService()
    {        
        products.Add(product1);
        products.Add(product2);
        products.Add(product3);
        products.Add(product4);
    }
    public List<Product> SearchProducts(string? searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return products;
        }
        else
        {
            return products.Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
    public bool HasStock(int productId, int amount)
    {
        Product? temp = products.FirstOrDefault(product => product.Id == productId);
        if (amount <= 0) return false;
        if(temp != null)
        {
            return temp.Stock >= amount;
        }
        else
        {
            Debug.Print("Product does not exist");
            return false;
        }
    }
    public bool ReduceStock(int productId, int amount)
    {
        if (amount <= 0) return false;
        Product? temp = products.FirstOrDefault(product => product.Id == productId);
        if (temp != null && temp.Stock >= amount)
        {
            temp.Stock -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }

    public Product? GetProductById(int productId)
    {
        Product? temp = products.FirstOrDefault(product => product.Id == productId);
        return temp;
    }

    public void ResetStock()
    {
        product1.Stock = 5;
        product2.Stock = 10;
        product3.Stock = 50;
        product4.Stock = 500;
    }
}