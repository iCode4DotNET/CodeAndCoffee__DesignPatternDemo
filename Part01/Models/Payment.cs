namespace Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public string Method { get; set; } // Cash or Credit Card

        public void ProcessPayment()
        {
            Console.WriteLine($"Processing {Amount} {Currency.Code} via {Method}");
        }
    }
}