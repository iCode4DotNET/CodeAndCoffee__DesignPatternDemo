namespace Observers
{
    public class EmailNotifier : IPaymentObserver
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }
}
