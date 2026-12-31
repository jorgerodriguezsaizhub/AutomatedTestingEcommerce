using Xunit;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using FluentAssertions;


public class EcommerceApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public EcommerceApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("admin", "1234", HttpStatusCode.OK)]
    [InlineData("fake", "fake", HttpStatusCode.Unauthorized)]
    public async Task Login_GivenCredentials_ReturnsStatusCode(string user, string pass, HttpStatusCode expectedHttpStatusCode)
    {
        HttpClient client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/login", new { userName = user, password = pass });
        response.StatusCode.Should().Be(expectedHttpStatusCode);
    }

    [Theory]
    [InlineData("amazing", 1)]
    [InlineData("", 4)]
    public async Task GetProducts_GivenQuery_ReturnsCorrectAmount(string query, int expectedProductAmount)
    {
        HttpClient client = _factory.CreateClient();
        var response = await client.GetAsync("/api/products?search=" + query);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(expectedProductAmount);
    }

    [Fact]
    public async Task Checkout_GivenEmptyCart_ReturnsBadRequest()
    {
        HttpClient client = _factory.CreateClient();
        var emptyCart = new { items = Array.Empty<object>() };
        var response = await client.PostAsJsonAsync("/api/checkout", emptyCart);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Checkout_GivenFailureMockPayment_ReturnsBadRequest()
    {
        var paymentMock = new Mock<IPaymentGateway>();
        paymentMock.Setup(p => p.ProcessPayment(It.IsAny<decimal>())).Returns(false);

        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace DummyPaymentGateway with a failing mock to verify stock stays untouched when payment is rejected.
                services.AddSingleton(paymentMock.Object);
            });
        }).CreateClient();

        CartRequest product = new CartRequest(1, 1);
        CartRequest[] products = new CartRequest[] { product };
        CheckoutRequest checkoutPayload = new CheckoutRequest(products);

        var response = await client.PostAsJsonAsync("/api/checkout", checkoutPayload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        paymentMock.Verify(p => p.ProcessPayment(1000), Times.Once);

        var searchResponse = await client.GetAsync("/api/products?search=amazing");
        searchResponse.Should().NotBeNull();
        var productList = await searchResponse.Content.ReadFromJsonAsync<List<Product>>();
        productList.Should().NotBeNull();
        var productFound = productList.FirstOrDefault();
        productFound.Should().NotBeNull();
        productFound.Stock.Should().Be(5);
    }

    [Theory]
    [InlineData(0, 1, HttpStatusCode.NotFound)]
    [InlineData(1, 6, HttpStatusCode.BadRequest)]
    public async Task Checkout_GivenIncorrectProductsOrAmount_ReturnsExpectedStatusCode(int productId, int amountToBuy, HttpStatusCode expectedHttpStatusCode)
    {
        var client = _factory.CreateClient();
        CartRequest cartItem = new CartRequest(productId, amountToBuy);
        CartRequest[] cartItems = new CartRequest[] { cartItem };
        CheckoutRequest checkoutPayload = new CheckoutRequest(cartItems);

        var response = await client.PostAsJsonAsync("/api/checkout", checkoutPayload);
        response.StatusCode.Should().Be(expectedHttpStatusCode);
    }

    [Theory]
    [InlineData(1, 1, HttpStatusCode.OK, 4, "amazing")]
    public async Task Checkout_GivenHappyPath_ReturnsOkStatusCodeAndChangesStock(int productId, int amountToBuy, HttpStatusCode expectedHttpStatusCode, int expectedRemainingStock, string productQuery)
    {
        // Spin up an isolated host instance so stock mutations do not leak into other tests sharing _factory.
        var client = _factory.WithWebHostBuilder(builder => { }).CreateClient();
        CartRequest cartItem = new CartRequest(productId, amountToBuy);
        CartRequest[] cartItems = new CartRequest[] { cartItem };
        CheckoutRequest checkoutPayload = new CheckoutRequest(cartItems);

        var response = await client.PostAsJsonAsync("/api/checkout", checkoutPayload);
        response.StatusCode.Should().Be(expectedHttpStatusCode);

        var searchResponse = await client.GetAsync("/api/products?search=" + productQuery);
        searchResponse.Should().NotBeNull();
        var productList = await searchResponse.Content.ReadFromJsonAsync<List<Product>>();
        productList.Should().NotBeNull();
        var productFound = productList.FirstOrDefault();
        productFound.Should().NotBeNull();
        productFound.Stock.Should().Be(expectedRemainingStock);
    }

    [Theory]
    [InlineData(1, 2, HttpStatusCode.OK)]
    [InlineData(1, 6, HttpStatusCode.BadRequest)]
    public async Task Cart_GivenProductAndAmount_ReturnsExpectedStatusCode(int productId, int amountToAddToCart, HttpStatusCode expectedHttpStatusCode)
    {
        HttpClient client = _factory.CreateClient();
        CartRequest cartRequest = new CartRequest(productId, amountToAddToCart);
        var response = await client.PostAsJsonAsync("/api/cart", cartRequest);
        response.StatusCode.Should().Be(expectedHttpStatusCode);
    }

    [Fact]
    public async Task ResetStock_AfterPurchase_ReturnsOriginalStock()
    {
        // Spin up an isolated host instance so stock mutations do not leak into other tests sharing _factory.
        var client = _factory.WithWebHostBuilder(builder => { }).CreateClient();
        await client.PostAsJsonAsync("/api/checkout", new CheckoutRequest(new CartRequest[] { new CartRequest(1, 1) }));
        var response = await client.PostAsync("/api/reset", null);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var searchResponse = await client.GetAsync("/api/products?search=amazing");
        searchResponse.Should().NotBeNull();
        var productList = await searchResponse.Content.ReadFromJsonAsync<List<Product>>();
        productList.Should().NotBeNull();
        var productFound = productList.FirstOrDefault();
        productFound.Should().NotBeNull();
        productFound.Stock.Should().Be(5);
    }
}