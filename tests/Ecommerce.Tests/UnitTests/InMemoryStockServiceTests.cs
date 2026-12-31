using Xunit;
using FluentAssertions;

public class InMemoryStockServiceTests
{
    private readonly InMemoryStockService _sut = new();

    [Theory]
    [InlineData(null, 4)]
    [InlineData("amazing", 1)]
    [InlineData("nonExisting", 0)]
    [InlineData("", 4)]
    [InlineData("    ", 4)]
    public void SearchProducts_GivenQuery_ReturnsExpectedProductAmount(string? searchQuery, int expectedAmountOfProducts)
    {
        List<Product> results = _sut.SearchProducts(searchQuery);
        results.Should().HaveCount(expectedAmountOfProducts);
    }

    [Theory]
    [InlineData("amazing", "Amazing Product")]
    [InlineData("great", "Great Product")]
    public void SearchProducts_GivenExistingProduct_ReturnsExpectedProduct(string searchQuery, string expectedProductName)
    {
        List<Product> results = _sut.SearchProducts(searchQuery);
        results.Should().ContainSingle(p => p.Name == expectedProductName);
    }

    [Theory]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, true)]
    [InlineData(1, 5, true)]
    [InlineData(1, 6, false)]
    [InlineData(1, -1, false)]
    [InlineData(999, 1, false)]
    public void HasStock_GivenProductAndAmount_ReturnsExpectedResult(int productId, int productAmountRequested, bool expectedResult)
    {
        bool result = _sut.HasStock(productId, productAmountRequested);
        result.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(1, 1, 4)]
    [InlineData(1, 5, 0)]
    public void ReduceStock_GivenValidProductAndValidAmount_ReducesExpectedStock(int productId, int amountToReduce, int expectedRemainingStock)
    {
        bool result = _sut.ReduceStock(productId, amountToReduce);
        result.Should().BeTrue();

        Product? product = _sut.GetProductById(productId);
        product.Should().NotBeNull();

        product!.Stock.Should().Be(expectedRemainingStock);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    [InlineData(1, 6)]
    public void ReduceStock_GivenInvalidParameters_ReturnsFalse(int productId, int amountToReduce)
    {
        bool result = _sut.ReduceStock(productId, amountToReduce);
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(1, "Amazing Product")]
    [InlineData(2, "Great Product")]
    public void GetProductById_GivenProductId_ReturnsCorrectProduct(int productId, string expectedProductName)
    {
        Product? result = _sut.GetProductById(productId);
        result.Should().NotBeNull();
        result.Name.Should().Be(expectedProductName);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(-1)]
    public void GetProductById_GivenIncorrectId_ReturnsNull(int productId)
    {
        Product? result = _sut.GetProductById(productId);
        result.Should().BeNull();
    }

    [Fact]
    public void ResetStock_AfterStockReduction_SetsStockBackToDefault()
    {
        _sut.ReduceStock(1, 1);
        _sut.ResetStock();

        Product? product = _sut.GetProductById(1);
        product.Should().NotBeNull();

        product!.Stock.Should().Be(5);
    }
}