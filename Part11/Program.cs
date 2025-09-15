using Factories;
using Factory;
using Services;
using Strategies.Payment;

namespace Part09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            var logger = new Logger();
            var reserveManager = new CashReserveManager(logger);

            reserveManager.AddCash("USD", 50);
            reserveManager.AddCash("AED", 200);
            reserveManager.DisplayBalance();

            var exchangeRates = new Dictionary<string, decimal>
            {
                { "USD", 1.0m },
                { "AED", 0.92m }
            };

            var converterFactory = new CurrencyConverterFactory(exchangeRates);
            var resolver = new PayBackCurrencyResolver(reserveManager, converterFactory);
            var selector = new PaybackStrategySelector(resolver, converterFactory);

            var factory = new PaymentFactory(reserveManager, selector, logger);

     
            IPaymentStrategy cashStrategy = factory.GetPaymentMethod("cash");
            cashStrategy.ProcessPayment(100, 80, "USD");

          
            IPaymentStrategy cardStrategy = factory.GetPaymentMethod("card");
            cardStrategy.ProcessPayment(100, 80, "USD");

            logger.PrintHistory();

            reserveManager.DisplayBalance();

        }
    }
}