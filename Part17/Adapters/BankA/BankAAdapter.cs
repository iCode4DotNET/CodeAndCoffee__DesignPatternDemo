namespace Adapters.BankA
{
    public class BankAAdapter : IBankGateway
    {
        private readonly BankAService _bankAService;

        public BankAAdapter(BankAService bankAService)
        {
            _bankAService = bankAService;
        }

        public void ProcessBankPayment(decimal amount, string currency)
        {
            _bankAService.SendPayment(amount, currency);
        }
    }
}