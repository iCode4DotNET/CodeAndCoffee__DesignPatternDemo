using Shared;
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

        public virtual void ProcessPayment(PaymentContext context)
        {
            _innerStrategy.ProcessPayment(context);
        }
    }
}