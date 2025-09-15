namespace Strategies.Payment
{
    public interface IPaymentStrategy
    {
        void ProcessPayment(decimal paidAmount, decimal basePrice, string currency);
    }
}