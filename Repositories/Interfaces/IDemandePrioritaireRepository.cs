
using Cagnotte.Models;

namespace Cagnotte.Repositories.Interfaces
{
    public interface IDemandePrioritaireRepository
    {
        // Ajouter une demande prioritaire
        Task<DemandePrioritaire> AjouterAsync(DemandePrioritaire demande);

        // Récupérer une demande par son identifiant
        Task<DemandePrioritaire?> GetByIdAsync(int id);

        // Récupérer toutes les demandes d'une cagnotte
        Task<List<DemandePrioritaire>> GetByCagnotteIdAsync(int cagnotteId);

        // Récupérer les demandes d'un utilisateur
        Task<List<DemandePrioritaire>> GetByUtilisateurIdAsync(int utilisateurId);

        // Vérifier si l'utilisateur possède déjà une demande dans la cagnotte
        Task<bool> ExisteDemandeAsync(int cagnotteId, int utilisateurId);

        // Enregistrer les modifications
        Task SaveChangesAsync();
    }
}
