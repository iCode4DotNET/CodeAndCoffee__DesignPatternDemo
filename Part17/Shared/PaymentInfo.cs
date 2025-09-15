namespace Shared
{
    public class PaymentInfo
    {
        public decimal PaidAmount { get; }
        public decimal BasePrice { get; }
        public string PaidCurrency { get; }
        public DateTime DateTime { get; }
        public string TransactionId { get; }

        public PaymentInfo(PaymentContext payment)
        {
            PaidAmount = payment.FinalPrice;
            BasePrice = payment.BasePrice;
            PaidCurrency = payment.Currency;
            DateTime = DateTime.Now;
            TransactionId = Guid.NewGuid().ToString(); 
        }

        public decimal OverpaidAmount => PaidAmount - BasePrice;
        public bool IsOverpaid => PaidAmount > BasePrice;

        public override string ToString()
        {
            return $"BasePrice: {BasePrice} PaidAmount: {PaidAmount} in {PaidCurrency} OverpaidAmount: {OverpaidAmount} {DateTime}";
        }
    }

}