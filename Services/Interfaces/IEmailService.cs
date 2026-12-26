namespace Cagnotte.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendInvitationEmail(
            string to,
            string subject,
            string body);
    }
}