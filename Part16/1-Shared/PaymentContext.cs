namespace Shared
{
    public class PaymentContext
    {
        public decimal PaidAmount { get; set; }
        public decimal BasePrice { get; set; }
        public decimal FinalPrice { get; set; }
        public string Currency { get; set; }

        public PaymentContext(decimal paidAmount, decimal basePrice, string currency)
        {
            PaidAmount = paidAmount;
            BasePrice = basePrice;
            FinalPrice = basePrice;
            Currency = currency;
        }
    }
}