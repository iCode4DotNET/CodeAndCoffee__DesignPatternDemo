namespace Factories
{
    public class PaymentFactory
    {
        public static IPayment CreatePayment(string type)
        {
            return type switch
            {
                "Cash" => new CashPayment(),
                "CreditCard" => new CreditCardPayment(),
                _ => throw new ArgumentException("Invalid payment type")
            };
        }
     }
}