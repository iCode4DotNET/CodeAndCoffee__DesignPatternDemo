using Factory;
using Services;
using Strategies.Payment;
using System;
using System.Collections.Generic;

namespace Part08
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
                    { "AED", 3.76m }
                };

            var converterFactory = new CurrencyConverterFactory(exchangeRates);
            var payBackCurrency = new PayBackCurrencyResolver(reserveManager, converterFactory);
            var paybackStrategy = new PaybackStrategySelector(payBackCurrency, converterFactory);


            IPaymentStrategy cashStrategy = new CashPaymentStrategy(reserveManager, paybackStrategy, logger);
            cashStrategy.ProcessPayment(100, 100, "USD");


            IPaymentStrategy cardStrategy = new CardPaymentStrategy(logger);
            cardStrategy.ProcessPayment(100, 100, "USD");

            Console.WriteLine("-------------------------------------");

            logger.PrintHistory();

            reserveManager.DisplayBalance();
        }
    }
}