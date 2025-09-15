using Adapters;
using Decorators;
using Factory;
using Observers;
using Services;
using Shared;
using Strategies.PayBack;
using Strategies.Payment;

namespace Builder
{
    public class PaymentPipelineBuilder
    {
        private readonly PaymentPipeline _pipeline = new();

        public PaymentPipelineBuilder WithPaymentStrategy(IPaymentStrategy strategy)
        {
            _pipeline.CashOrCardStrategy = strategy;
            return this;
        }

        public PaymentPipelineBuilder WithPaybackStrategy(ICashPayBackStrategy paybackStrategy)
        {
            _pipeline.PaybackStrategy = paybackStrategy;
            return this;
        }

        public PaymentPipelineBuilder WithBankGateway(IBankGateway gateway)
        {
            _pipeline.BankGateway = gateway;
            return this;
        }

        public PaymentPipelineBuilder WithNotifier(IPaymentObserver observer)
        {
            _pipeline.Notifiers.Add(observer);
            return this;
        }

        public PaymentPipelineBuilder WithPreferredCurrency(string currency)
        {
            _pipeline.PreferredCurrency = currency;
            return this;
        }


        public PaymentPipelineBuilder WithLogger(Logger logger)
        {
            _pipeline.Logger = logger;
            return this;
        }

        public PaymentPipelineBuilder WithInitialCash(string currency, decimal amount)
        {
            _pipeline.ReserveManager?.AddCash(currency, amount);
            return this;
        }

        public PaymentPipelineBuilder WithExchangeRate(string currency, decimal rate)
        {
            _pipeline.ExchangeRates[currency] = rate;
            return this;
        }

        public PaymentPipelineBuilder WithCashPaymentStrategy()
        {
            var converterFactory = new CurrencyConverterFactory(_pipeline.ExchangeRates);
            var resolver = new PayBackCurrencyResolver(_pipeline.ReserveManager, converterFactory);
            var selector = new PaybackStrategySelector(resolver, converterFactory);

            _pipeline.CashOrCardStrategy = new CashPaymentStrategy(_pipeline.ReserveManager, selector, _pipeline.Logger);
            return this;
        }

        public PaymentPipelineBuilder DecorateWithSecure()
        {
            _pipeline.CashOrCardStrategy = new SecurePaymentDecorator(_pipeline.CashOrCardStrategy);
            return this;
        }

        public PaymentPipelineBuilder DecorateWithReceipt()
        {
            _pipeline.CashOrCardStrategy = new ReceiptPaymentDecorator(_pipeline.CashOrCardStrategy);
            return this;
        }

        public PaymentPipelineBuilder DecorateWithPaymentFee()
        {
            _pipeline.CashOrCardStrategy = new FeePaymentDecorator(_pipeline.CashOrCardStrategy);
            return this;
        }

        public PaymentPipeline Build()
        {
            return _pipeline;
        }
    }
}
