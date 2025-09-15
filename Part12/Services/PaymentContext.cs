using States;
using Strategies.Payment;

namespace Services
{
    public class PaymentContext
    {
        public IPaymentState CurrentState { get; private set; }

        public PaymentContext(IPaymentState initialState)
        {
            CurrentState = initialState;
        }

        public IPaymentStrategy Strategy { get; }
        public decimal BasePrice { get; }
        public decimal PaidAmount { get; }
        public string Currency { get; }

        public PaymentContext(IPaymentStrategy strategy, decimal basePrice, decimal paidAmount, string currency)
        {
            Strategy = strategy;
            BasePrice = basePrice;
            PaidAmount = paidAmount;
            Currency = currency;
            CurrentState = new PendingState(); 
        }

        public void SetState(IPaymentState newState)
        {
            CurrentState = newState;
        }

        public void Process()
        {
            CurrentState.Handle(this);
        }

        public void TransitionTo(IPaymentState nextState)
        {
            Console.WriteLine($"Trying to move from {CurrentState.Name} to {nextState.Name}...");

            if (CurrentState.CanTransitionTo(nextState))
            {
                CurrentState = nextState;
                Console.WriteLine($"Transitioned to {CurrentState.Name}");
                CurrentState.Handle(this);
            }
            else
            {
                Console.WriteLine($"Invalid transition from {CurrentState.Name} to {nextState.Name}");
            }
        }
    }
}