using Shared;
using Strategies.Payment;

namespace Decorators
{
    public class FeePaymentDecorator : PaymentDecorator
    {
        private const decimal Fee = 2.0m;

        public FeePaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy) { }

        public override void ProcessPayment(PaymentContext context)
        {
            context.FinalPrice += Fee;
            Console.WriteLine($"You have {Fee} as Extra Fee! So your Final Price is {context.FinalPrice}");
            base.ProcessPayment(context);
        }
    }

}