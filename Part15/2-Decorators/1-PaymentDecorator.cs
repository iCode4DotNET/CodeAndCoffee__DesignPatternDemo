using Strategies.Payment;

namespace Decorators
{
    public abstract class PaymentDecorator : IPaymentStrategy
    {
        protected readonly IPaymentStrategy _innerStrategy;

        protected PaymentDecorator(IPaymentStrategy innerStrategy)
        {
            _innerStrategy = innerStrategy;
        }

        public virtual void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            _innerStrategy.ProcessPayment(paidAmount, basePrice, currency);
        }
    }
}
