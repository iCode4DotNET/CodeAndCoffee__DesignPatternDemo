namespace Adapters.BankB
{
    public class BankBAdapter : IBankGateway
    {
        private readonly BankBService _bankBService;

        public BankBAdapter(BankBService bankBService)
        {
            _bankBService = bankBService;
        }

        public void ProcessBankPayment(decimal amount, string currency)
        {
            _bankBService.TransferFunds(currency, amount);
        }
    }
}