using Shared;

namespace Strategies
{
    public interface IPaymentStrategy
    {
        void ProcessPayment(PaymentContext context);
    }
}