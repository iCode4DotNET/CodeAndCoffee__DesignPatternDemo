namespace Strategies.PayBack
{
    public interface ICashPayBackStrategy
    {
        // We can delete the preferredCurrency parameter in the SameCurrencyPayback implementation  
        // but we keep it here to have a common interface for all strategies
        // This is a trade-off between interface simplicity and implementation simplicity
        // In a real-world scenario, we would probably have different interfaces for different strategies
        // or use a more complex design pattern to handle the differences
        // But for the sake of this example, we keep it simple  
        // and focus on the strategy pattern itself
        // This is a common situation in software design where we have to balance between different design principles
        // and make trade-offs based on the specific requirements and constraints of the project
        // Here, we prioritize having a common interface for all payment strategies
        (decimal amount, string currency) CalculatePayback(decimal paidAmount, decimal totalPrice, string paidCurrency, string? preferredCurrency);
    }
}