using Xunit;
using FluentAssertions;

namespace Ecommerce.Tests.UnitTests;

public class DummyPaymentGatewayTests
{
    private readonly DummyPaymentGateway _sut = new();

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(0.01, true)]
    public void ProcessPayment_GivenAmount_ReturnsPaymentResult(decimal amount, bool expectedResult)
    {
        bool result = _sut.ProcessPayment(amount);
        result.Should().Be(expectedResult);
    }
}