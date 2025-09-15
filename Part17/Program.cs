using Adapters.BankA;
using Builder;
using Decorators;
using Factory;
using Observers;
using Services;
using Strategies.PayBack;
using Strategies.Payment;

namespace Part17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var logger = new Logger();

            #region [ Pay With Card ]
            var cardStrategy = new CardPaymentStrategy(logger);

            var fee = new FeePaymentDecorator(cardStrategy);
            var secure = new SecurePaymentDecorator(fee);
            var receipt = new ReceiptPaymentDecorator(secure);

            var pipeline = new PaymentPipelineBuilder()
                .WithPaymentStrategy(receipt)
                .WithNotifier(new EmailNotifier())
                .WithNotifier(new SmsNotifier())
                .WithBankGateway(new BankAAdapter(new BankAService()))
                .WithPaybackStrategy(new SameCurrencyPayback())
                .Build();

            pipeline.Execute(new Shared.PaymentContext(100, 80, "USD", "Card"));
            #endregion

            logger.PrintHistory();

            
            Console.WriteLine("--------------------------------");

            var reserveManager = new CashReserveManager(logger);
            reserveManager.AddCash("USD", 50);
            reserveManager.AddCash("AED", 200);
           
            var exchangeRates = new Dictionary<string, decimal>
                {
                    { "USD", 1.0m },
                    { "AED", 3.76m }
                };

            var converterFactory = new CurrencyConverterFactory(exchangeRates);
            var payBackCurrency = new PayBackCurrencyResolver(reserveManager, converterFactory);
            var paybackStrategy = new PaybackStrategySelector(payBackCurrency, converterFactory);


            IPaymentStrategy cashStrategy = new CashPaymentStrategy(reserveManager, paybackStrategy, logger);

             
             secure = new SecurePaymentDecorator(cashStrategy);
             receipt = new ReceiptPaymentDecorator(secure);


            var pipeline2 = new PaymentPipelineBuilder()
               .WithPaymentStrategy(receipt)
               .WithNotifier(new EmailNotifier())
               .WithNotifier(new SmsNotifier())
               .WithBankGateway(new BankAAdapter(new BankAService()))
               .WithPaybackStrategy(new SameCurrencyPayback())
               .Build();

            pipeline2.Execute(new Shared.PaymentContext(100, 70, "USD", "Cash"));


            logger.PrintHistory();
        }
    }
}