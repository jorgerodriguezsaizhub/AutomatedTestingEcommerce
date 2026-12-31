/// <summary>
/// Approves any positive amount without external calls.
/// </summary>
public class DummyPaymentGateway : IPaymentGateway
{
    public bool ProcessPayment(decimal amount)
    {
        return amount > 0;
    }
}