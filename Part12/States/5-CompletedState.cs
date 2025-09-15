using Services;

namespace States
{
    public class CompletedState : IPaymentState
    {
        public string Name => "Completed";

        public bool CanTransitionTo(IPaymentState nextState)
        {
            return false;
        }

        public void Handle(PaymentContext context)
        {
            Console.WriteLine("Payment completed successfully.");
        }       
    }
}