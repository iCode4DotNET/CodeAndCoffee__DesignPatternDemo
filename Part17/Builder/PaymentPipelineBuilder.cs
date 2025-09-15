using Adapters;
using Observers;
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

        public PaymentPipeline Build()
        {
            return _pipeline;
        }
    }
}