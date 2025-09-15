namespace Adapters.BankB
{
    public class BankBService
    {
        public void TransferFunds(string currency, decimal amount)
        {
            Console.WriteLine($"Bank B: Transferred {amount} {currency}");
        }
    }
}