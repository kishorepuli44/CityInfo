namespace CityInfo.API.Services
{
    public class CloudMailService(IConfiguration configuration) : IMailService
    {
        private string _mailTo = configuration["mailSettings:mailToAddress"]
        ?? throw new ArgumentNullException(nameof(configuration), "Mail to address is not configured.");
        private string _mailFrom = configuration["mailSettings:mailFromAddress"]
            ?? throw new ArgumentNullException(nameof(configuration), "Mail from address is not configured.");

        public void Send(string subject, string message)
        {
            // For now, just log the message to the console
            Console.WriteLine($"Mail from {_mailFrom} to {_mailTo}, with {nameof(CloudMailService)}.");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
