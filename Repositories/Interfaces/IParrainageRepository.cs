using Cagnotte.Models;

namespace Cagnotte.Repositories.Interfaces
{
    public interface IParrainageRepository
    {
        // Gestion des invitations
        Task AddInvitationAsync(Invitation invitation);

        Task<Invitation?> GetInvitationByTokenAsync(string token);

        Task SaveChangesAsync();

        // Gestion des parrainages
        Task<Parrainage?> GetParrainageAsync(
            int cagnotteId,
            int inviteId);

        Task AddParrainageAsync(Parrainage parrainage);

        // Historique des parrainages d'une cagnotte
        Task<List<Parrainage>> GetParrainagesByCagnotteAsync(
            int cagnotteId);
    }
}