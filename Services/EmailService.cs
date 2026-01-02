using MailKit.Net.Smtp;
using MimeKit;

namespace LocalBazar.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            // NOTE: configure SMTP settings from config in production
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("LocalBazar", "no-reply@localbazar.local"));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync("localhost", 25, false);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}