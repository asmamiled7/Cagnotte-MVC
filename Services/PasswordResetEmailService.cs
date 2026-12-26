
using System.Net;
using System.Net.Mail;
using Cagnotte.Services.Interfaces;

namespace Cagnotte.Services
{
    public class PasswordResetEmailService : IPasswordResetEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PasswordResetEmailService> _logger;

        public PasswordResetEmailService(
            IConfiguration configuration,
            ILogger<PasswordResetEmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendPasswordResetEmailAsync(
            string toEmail,
            string resetLink)
        {
            var subject = "Réinitialisation du mot de passe";

            var body = $@"
                <html>
                <body>
                    <h3>Réinitialisation du mot de passe</h3>
                    <p>Bonjour,</p>
                    <p>Pour réinitialiser votre mot de passe,
                    cliquez sur le lien suivant :</p>
                    <a href=""{resetLink}"">Réinitialiser mon mot de passe</a>
                    <p>Si vous n'êtes pas à l'origine de cette demande,
                    ignorez cet email.</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            var username = _configuration["EmailSettings:Username"];
            var password = _configuration["EmailSettings:Password"];

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "La configuration EmailSettings est incomplète.");
            }

            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(username),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation(
                    "Email envoyé avec succès à {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'envoi de l'email.");
                throw;
            }
        }
    }
}
