using Shared;
using Strategies.Payment;

namespace Decorators
{
    public class ReceiptPaymentDecorator : PaymentDecorator
    {
        public ReceiptPaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy) { }

        public override void ProcessPayment(PaymentContext context)
        {
            base.ProcessPayment(context);
            Console.WriteLine($"Receipt: Paid {context.FinalPrice} {context.Currency} for item priced at {context.BasePrice} {context.Currency}");
        }
    }
}