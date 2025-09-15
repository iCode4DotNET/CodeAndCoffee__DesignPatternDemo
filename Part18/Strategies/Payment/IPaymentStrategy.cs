using Shared;

namespace Strategies.Payment
{
    public interface IPaymentStrategy
    {
        void ProcessPayment(PaymentContext context);
    }
}