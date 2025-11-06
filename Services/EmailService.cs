using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace website.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            Console.WriteLine("SMTP Server: " + _config["EmailSettings:SmtpServer"]);
            Console.WriteLine("SMTP Port: " + _config["EmailSettings:Port"]);
            Console.WriteLine("SenderEmail: " + _config["EmailSettings:SenderEmail"]);
            Console.WriteLine("Password: " + _config["EmailSettings:Password"]);
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_config["EmailSettings:SenderEmail"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

            using var smtp = new SmtpClient();

            // Bağlan ve TLS kullan
            await smtp.ConnectAsync(_config["EmailSettings:SmtpServer"],
                                    int.Parse(_config["EmailSettings:Port"]),
                                    MailKit.Security.SecureSocketOptions.StartTls);

            // Authenticate with app password
            await smtp.AuthenticateAsync(_config["EmailSettings:SenderEmail"], _config["EmailSettings:Password"]);

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
