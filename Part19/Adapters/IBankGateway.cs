namespace Adapters
{
    public interface IBankGateway
    {
        void ProcessBankPayment(decimal amount, string currency);
    }
}