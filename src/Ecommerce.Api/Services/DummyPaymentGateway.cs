public class DummyPaymentGateway: IPaymentGateway
{
    public bool ProcessPayment(decimal amount)
    {
        return amount > 0;
    }
}