using Services;

namespace States
{
    public class ProcessedState : IPaymentState
    {
        public string Name => "Processed";

        public bool CanTransitionTo(IPaymentState nextState)
        {
            return nextState is CompletedState || nextState is FailedState;
        }

        public void Handle(PaymentContext context)
        {
            Console.WriteLine("Processing payment...");
            try
            {
                context.Strategy.ProcessPayment(context.PaidAmount, context.BasePrice, context.Currency);
                context.SetState(new CompletedState());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Payment failed: {ex.Message}");
                context.SetState(new FailedState());
            }

            context.Process();
        }
    }

}
