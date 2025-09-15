using Adapters;
using Adapters.BankA;
using Adapters.BankB;

namespace Factory
{
    public static class BankGatewayFactory
    {
        public static IBankGateway GetGateway(string bankName)
        {
            return bankName.ToLower() switch
            {
                "banka" => new BankAAdapter(new BankAService()),
                "bankb" => new BankBAdapter(new BankBService()),
                _ => throw new ArgumentException("Unsupported bank")
            };
        }
    }
}