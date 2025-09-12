namespace CustomerConnections.Controllers
{
    public class EmailComponent
    {
        private readonly EmailService _emailService;

        public EmailComponent(EmailService emailService)
        {
            _emailService = emailService;
        }

        public void SendEmail()
        {
            _emailService.SendEmail("recipient@example.com", "cc@example.com", "Subject", "Body");
        }
    }
}
