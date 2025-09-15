using Strategies.Payment;

namespace Decorators
{
    public class FeePaymentDecorator : PaymentDecorator
    {
        private decimal _extraFee = 2.0m;

        public FeePaymentDecorator(IPaymentStrategy innerStrategy) : base(innerStrategy)
        {

        }

        public override void ProcessPayment(decimal paidAmount, decimal basePrice, string currency)
        {
            Console.WriteLine("--------Enter Fee Payment-------------");

            var finalPrice = basePrice + _extraFee;
            Console.WriteLine($"You have {_extraFee} as Extra Fee ! So your Base Price is {finalPrice}");
            _innerStrategy.ProcessPayment(paidAmount, finalPrice, currency);
        }
    }
}