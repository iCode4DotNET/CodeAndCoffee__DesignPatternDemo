namespace Adapters.BankA
{
    public class BankAService
    {
        public void SendPayment(decimal amount, string currency)
        {
            Console.WriteLine($"Bank A: Sent {amount} {currency}");
        }
    }
}