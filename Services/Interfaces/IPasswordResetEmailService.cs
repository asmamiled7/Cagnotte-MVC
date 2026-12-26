using System;

namespace Cagnotte.Services.Interfaces;

public interface IPasswordResetEmailService
{
    Task SendPasswordResetEmailAsync(
            string toEmail,
            string resetLink);

        Task SendEmailAsync(
            string toEmail,
            string subject,
            string body);

}
