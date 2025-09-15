namespace Shared
{
    public class PaymentContext
    {
        public decimal PaidAmount { get; set; }
        public decimal BasePrice { get; set; }
        public decimal FinalPrice { get; set; }
        public string Currency { get; set; }

        public string PaymentMethod { get; set; }

        public PaymentContext(decimal paidAmount, decimal basePrice, string currency, string paymentMethod)
        {
            PaidAmount = paidAmount;
            BasePrice = basePrice;
            FinalPrice = basePrice;
            Currency = currency;
            PaymentMethod = paymentMethod;
        }
    }
}