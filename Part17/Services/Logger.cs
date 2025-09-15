using Models;

namespace Services
{
    public class Logger
    {
        private readonly List<Transaction> _transactions = new();

        public void LogTransaction(string type, string currency, decimal amount)
        {
            _transactions.Add(new Transaction(type, currency, amount, DateTime.UtcNow));
        }

        public void PrintHistory()
        {
            Console.WriteLine("Transaction History:");
            foreach (var tx in _transactions)
            {
                Console.WriteLine(tx);
            }

            ClearHistory();
        }

        private void ClearHistory()
        {
            _transactions.Clear();
        }
    }

}