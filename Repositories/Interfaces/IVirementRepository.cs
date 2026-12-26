
using Cagnotte.Models;

namespace Cagnotte.Repositories.Interfaces
{
    public interface IVirementRepository
    {
        // Ajouter un nouveau virement
        Task AjouterAsync(Virement virement);

        // Récupérer les virements d'une cagnotte pour un cycle donné
        Task<List<Virement>> GetByCagnotteEtCycleAsync(
            int cagnotteId,
            int numeroCycle
        );

        // Vérifier si un utilisateur a déjà payé pour ce cycle
        Task<Virement?> GetByUtilisateurEtCycleAsync(
            int cagnotteId,
            int utilisateurId,
            int numeroCycle
        );

        // Récupérer l'historique des virements d'une cagnotte
        Task<List<Virement>> GetHistoriqueByCagnotteAsync(
            int cagnotteId
        );

        // Enregistrer les modifications
        Task SaveChangesAsync();
    }
}
