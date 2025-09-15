using System;

namespace Models
{
    public class Transaction
    {
        public string Type { get; }
        public string Currency { get; }
        public decimal Amount { get; }
        public DateTime Timestamp { get; }

        public Transaction(string type, string currency, decimal amount, DateTime timestamp)
        {
            Type = type;
            Currency = currency;
            Amount = amount;
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            return $"{Timestamp}: {Type} {Amount} {Currency}";
        }
    }
}