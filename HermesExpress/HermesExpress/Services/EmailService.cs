
using System.Net;
using System.Net.Mail;
using System.Text;

namespace HermesExpress.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string recipient,
            string subject,
            string body)
        {
            var settings =
                _configuration.GetSection("EmailSettings");

            string host = settings["Host"]!;

            int port = int.Parse(settings["Port"]!);

            string senderEmail = settings["SenderEmail"]!;

            string senderName = settings["SenderName"]!;

            string password = settings["Password"]!;

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,

                UseDefaultCredentials = false,

                Credentials = new NetworkCredential(
                    senderEmail,
                    password)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(
                    senderEmail,
                    senderName),

                Subject = subject,

                Body = body,

                IsBodyHtml = true,

                BodyEncoding = Encoding.UTF8,

                SubjectEncoding = Encoding.UTF8
            };

            message.To.Add(recipient);

            await client.SendMailAsync(message);
        }
    }
}
