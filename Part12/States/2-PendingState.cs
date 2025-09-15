using Services;

namespace States
{
    public class PendingState : IPaymentState
    {
        public string Name => "Pending";

        public bool CanTransitionTo(IPaymentState nextState)
        {
            return nextState is AuthorizedState;
        }

        public void Handle(PaymentContext context)
        {
            Console.WriteLine("Payment is pending. Awaiting authorization...");
            context.SetState(new AuthorizedState());
            context.Process();
        }
    }
}
