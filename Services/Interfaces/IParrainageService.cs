using Cagnotte.Models;

namespace Cagnotte.Services.Interfaces
{
    public interface IParrainageService
    {
       Task<(bool Success, string Message, string? Lien)>
    EnvoyerInvitationAsync(
        ViewModels.Parrainage.InvitationViewModel model,
        int parrainId,
        string baseUrl,
        bool envoyerEmail);

        Task<(bool Success, string Message, Invitation? Invitation)>
            VerifierInvitationAsync(string token);

        Task<(bool Success, string Message)>
            ConfirmerInvitationAsync(string token, int inviteId);

        Task<List<Parrainage>>
            GetParrainagesByCagnotteAsync(int cagnotteId);
            
        Task<(bool Success, string Message, string? Lien)>
    GenererLienPublicAsync(
        int cagnotteId,
        int parrainId,
        string baseUrl);
    }
}