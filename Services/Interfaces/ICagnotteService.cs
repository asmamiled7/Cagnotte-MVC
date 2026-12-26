using Cagnotte.Models;
using Cagnotte.ViewModels.Cagnotte;

namespace Cagnotte.Services.Interfaces
{
    public interface ICagnotteService
    {
        Task<(bool Success, string Message, int? CagnotteId)>
            CreerCagnotteAsync(
                CreateCagnotteViewModel model,
                int proprietaireId);

        Task<List<Cagnotte.Models.Cagnotte>>
            GetCagnottesByUtilisateurAsync(int utilisateurId);

        Task<Cagnotte.Models.Cagnotte?>
            GetCagnotteByIdAsync(int id);
        Task<bool> RecalculerMontantTotalAsync(int cagnotteId);
        Task<(bool Success, string Message)> AjouterParticipantAsync(
    int cagnotteId,
    int proprietaireId,
    string email);

Task<(bool Success, string Message)> ExclureParticipantAsync(
    int cagnotteId,
    int participantId,
    int proprietaireId);
    Task<(bool Success, string Message)> AjouterFilleulAsync(
    int cagnotteId,
    int parrainId,
    int inviteId);
    }
    
}