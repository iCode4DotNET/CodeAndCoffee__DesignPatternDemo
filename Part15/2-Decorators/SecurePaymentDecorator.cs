using Strategies.Payment;

namespace Decorators
{
    public class SecurePaymentDecorator : PaymentDecorator
    {
        public SecurePaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy) { }

        public override void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            Console.WriteLine("--------Enter Secure Payment-------------");

            string encryptedPayload = Encrypt(paidAmount, basePrice, currency);
            Console.WriteLine($"Secure payload: {encryptedPayload}");

            base.ProcessPayment(paidAmount, basePrice, currency);
        }

        private string Encrypt(decimal paidAmount, decimal basePrice, string currency)
        {
            return $"ENC[{paidAmount}-{basePrice}-{currency}]";
        }
    }
}