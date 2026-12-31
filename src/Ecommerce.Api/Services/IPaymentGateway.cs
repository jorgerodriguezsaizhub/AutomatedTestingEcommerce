/// <summary>
/// Processes payment for the e-commerce
/// </summary>
public interface IPaymentGateway
{
    bool ProcessPayment(decimal amount);
}