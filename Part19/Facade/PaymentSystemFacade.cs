using Adapters.BankA;
using Builder;
using Observers;
using Services;
using Strategies.PayBack;
using Strategies.Payment;

namespace Facade
{
    public class PaymentSystemFacade
    {
        private readonly Logger _logger;
        private readonly PaymentPipeline _pipeline;

        public PaymentSystemFacade()
        {
            _logger = new Logger();

            _pipeline = new PaymentPipelineBuilder()
                .WithLogger(_logger)
                .WithInitialCash("USD", 50)
                .WithInitialCash("AED", 200)
                .WithExchangeRate("USD", 1.0m)
                .WithExchangeRate("AED", 3.76m)
                .WithCashPaymentStrategy()
                .DecorateWithSecure()
                .DecorateWithReceipt()
                .DecorateWithPaymentFee()
                .WithNotifier(new EmailNotifier())
                .WithNotifier(new SmsNotifier())
                .WithBankGateway(new BankAAdapter(new BankAService()))
                .WithPaybackStrategy(new SameCurrencyPayback())
                .Build();
        }

        public void ProcessCashPayment(decimal basePrice, decimal paidAmount, string currency)
        {
            var context = new Shared.PaymentContext(basePrice, paidAmount, currency, "Cash");
            _pipeline.Execute(context);
        }

        public void PrintLog()
        {
            _logger.PrintHistory();
        }
    }


    public class PaymentSystemFacadeWithExtension
    {
        private readonly Logger _logger;
        private readonly PaymentPipelineBuilder _builder;
        private PaymentPipeline _pipeline;

        public PaymentSystemFacadeWithExtension()
        {
            _pipeline = new PaymentPipeline();
            _logger = new Logger();
            _builder = new PaymentPipelineBuilder()
                .WithLogger(_logger)
                .WithNotifier(new EmailNotifier())
                .WithNotifier(new SmsNotifier())
                .WithBankGateway(new BankAAdapter(new BankAService()));
        }

        public void AddExchangeRate(string currency, decimal rate)
        {
            _builder.WithExchangeRate(currency, rate);
        }

        public void AddCashReserve(string currency, decimal amount)
        {
            _builder.WithInitialCash(currency, amount);
        }

        public void UseCashStrategy()
        {
            _builder.WithCashPaymentStrategy()
                    .DecorateWithSecure()
                    .DecorateWithReceipt()
                    .DecorateWithPaymentFee()
                    .WithPaybackStrategy(new SameCurrencyPayback());

            _pipeline = _builder.Build();
        }

        public void UseCardStrategy()
        {
            var cardStrategy = new CardPaymentStrategy(_logger);
            _builder.WithPaymentStrategy(cardStrategy)
                    .DecorateWithSecure()
                    .DecorateWithReceipt()
                    .DecorateWithPaymentFee();

            _pipeline = _builder.Build();
        }

        public void ProcessPayment(decimal basePrice, decimal paidAmount, string currency, string method)
        {
            if (_pipeline == null)
                throw new InvalidOperationException("Payment strategy not configured. Call UseCashStrategy or UseCardStrategy first.");

            var context = new Shared.PaymentContext(basePrice, paidAmount, currency, method);
            _pipeline.Execute(context);
        }

        public void PrintLog()
        {
            _logger.PrintHistory();
        }
    }


}
