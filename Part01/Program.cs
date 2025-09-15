using Models;

namespace Part01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var product1 = new Product
            {
                Id = 1,
                Name = "Product 1",
                BasePrice = 100
            };

            var usdCurrency = new Currency
            {
                Code = "USD",
                ExchangeRate = 1.0m
            };

            var eurCurrency = new Currency
            {
                Code = "EUR",
                ExchangeRate = 0.85m
            };

            var aedCurrency = new Currency
            {
                Code = "AED",
                ExchangeRate = 3.67m
            };

            var payment1 = new Payment
            {
                PaymentId = 1,
                Amount = product1.GetPrice(usdCurrency),
                Currency = usdCurrency,
                Method = "Credit Card"
            };
            payment1.ProcessPayment();

            var payment2 = new Payment
            {
                PaymentId = 2,
                Amount = product1.GetPrice(eurCurrency),
                Currency = eurCurrency,
                Method = "Cash"
            };
            payment2.ProcessPayment();

            var payment3 = new Payment
            {
                PaymentId = 3,
                Amount = product1.GetPrice(aedCurrency),
                Currency = aedCurrency,
                Method = "Cash"
            };
            payment3.ProcessPayment();
        }
    }
}