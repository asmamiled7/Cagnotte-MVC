using Cagnotte.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace Cagnotte.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendInvitationEmail(
            string to,
            string subject,
            string body)
        {
            string host = _config["EmailSettings:Host"]
                ?? throw new InvalidOperationException("SMTP Host manquant.");

            int port = int.Parse(
                _config["EmailSettings:Port"]
                ?? throw new InvalidOperationException("SMTP Port manquant."));

            string username = _config["EmailSettings:Username"]
                ?? throw new InvalidOperationException("E-mail SMTP manquant.");

            string password = _config["EmailSettings:Password"]
                ?? throw new InvalidOperationException("Mot de passe SMTP manquant.");

            string from = _config["EmailSettings:From"]
                ?? throw new InvalidOperationException("Adresse expéditeur manquante.");

            using var smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            using var mail = new MailMessage(from, to, subject, body)
            {
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(mail);
        }
    }
}