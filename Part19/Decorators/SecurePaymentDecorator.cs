using Shared;
using Strategies.Payment;

namespace Decorators
{
    public class SecurePaymentDecorator : PaymentDecorator
    {
        public SecurePaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy) { }

        public override void ProcessPayment(PaymentContext context)
        {
            string encrypted = $"ENC[{context.PaidAmount}-{context.FinalPrice}-{context.Currency}]";
            Console.WriteLine($"Secure payload: {encrypted}");
            base.ProcessPayment(context);
        }
    }
}