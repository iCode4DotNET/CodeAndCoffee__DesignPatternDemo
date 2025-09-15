using Factory;
using Services;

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
            reserveManager.AddCash("EUR", 0);

            reserveManager.DisplayBalance();

            var exchangeRates = new Dictionary<string, decimal>
            {
                { "USD", 1.0m },
                { "AED", 3.76m },
                { "EUR", 0.85m }
            };

            var converterFactory = new CurrencyConverterFactory(exchangeRates);
            var payBackCurrency = new PayBackCurrencyResolver(reserveManager, converterFactory);
            var paybackStrategy = new PaybackStrategySelector(payBackCurrency, converterFactory);
            var processor = new CashPaymentProcessor(reserveManager, paybackStrategy, logger);

            try
            {
                processor.ProcessPayment(paidAmount: 100, 80, "USD");
                processor.ProcessPayment(paidAmount: 100, 65, "USD");
                processor.ProcessPayment(paidAmount: 100, 70, "USD");
                processor.ProcessPayment(paidAmount: 100, 10, "USD");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine("See you soon :-) ");

            Console.WriteLine("-------------------------------------");

            logger.PrintHistory();

            reserveManager.DisplayBalance();

        }
    }
}