using Xunit;
using FluentAssertions;

public class DummyPaymentGatewayTests
{
    private readonly DummyPaymentGateway _sut = new();

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void ProcessPayment_GivenAmount_ReturnsPaymentResult(decimal amount, bool expectedResult)
    {
        bool result = _sut.ProcessPayment(amount);
        result.Should().Be(expectedResult);
    }
}