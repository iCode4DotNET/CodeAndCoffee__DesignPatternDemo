using Services;

namespace States
{
    public class AuthorizedState : IPaymentState
    {
        public string Name => "Authorized";

        public bool CanTransitionTo(IPaymentState nextState)
        {
            return nextState is ProcessedState;
        }

        public void Handle(PaymentContext context)
        {
            Console.WriteLine("Payment authorized. Ready to process.");
            context.SetState(new ProcessedState());
            context.Process();
        }
    }
}