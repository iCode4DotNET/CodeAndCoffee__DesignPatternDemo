using Services;

namespace States
{
    public class FailedState : IPaymentState
    {
        public string Name => "Failed";

        public bool CanTransitionTo(IPaymentState nextState)
        {
            return false;
        }

        public void Handle(PaymentContext context)
        {
            Console.WriteLine("Payment failed. Please retry or contact support.");
        }
    }
}