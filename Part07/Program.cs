using Services;
using Strategies.Converter;

namespace Part07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region [ Add Cash ]

            CashReserveManager cashReserveManager = new();
            cashReserveManager.AddCash("USD", 50);
            cashReserveManager.AddCash("Euro",100);
            cashReserveManager.AddCash("AED", 200);


            cashReserveManager.DisplayBalance();

            #endregion

            #region [ Has Enough Cash ]

            CashPaymentProcessor processor = new(cashReserveManager);

            processor.ProcessPayment(paidAmount: 100, totalPrice: 80, paidCurrency: "USD", preferredCurrency: "USD");
           
            processor.ProcessPayment(paidAmount: 100, totalPrice: 70, paidCurrency: "Euro", preferredCurrency: "Euro");

            #endregion

            #region [ Does Not Have Enough Cash ]

            // Since here is Dubai, then the local currency is Dirham (AED)
            // So if the store does not have enough cash in the paid currency, it will payback in AED

            ICurrencyStrategy aedConverter = new DirhamConverter();

            CashPaymentProcessor processorAED = new(aedConverter, cashReserveManager);

            processorAED.ProcessPayment(paidAmount: 100, totalPrice: 65, paidCurrency: "USD", preferredCurrency: "AED");

            #endregion

            #region [ Has Enough Cash ]
            
            processor.ProcessPayment(paidAmount: 100, totalPrice: 70, paidCurrency: "USD", preferredCurrency: "USD");

            #endregion


            cashReserveManager.DisplayBalance();

        }
    }
}