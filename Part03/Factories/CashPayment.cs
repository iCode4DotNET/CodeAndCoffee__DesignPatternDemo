namespace Factories
{
    public class CashPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing cash payment of {amount}");
        }
    }
}