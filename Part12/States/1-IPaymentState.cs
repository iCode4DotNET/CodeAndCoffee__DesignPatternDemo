using Services;

namespace States
{
    public interface IPaymentState
    {
        string Name { get; }
        void Handle(PaymentContext context);
        bool CanTransitionTo(IPaymentState nextState);
    }
}
