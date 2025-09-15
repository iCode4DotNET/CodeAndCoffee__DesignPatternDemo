namespace Observers
{
    public class AdminLogNotifier : IPaymentObserver
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Admin log updated: {message}");
        }
    }
}
