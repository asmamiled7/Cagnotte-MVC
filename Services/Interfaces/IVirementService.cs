
using Cagnotte.Models;
using Cagnotte.ViewModels.Virement;

namespace Cagnotte.Services.Interfaces
{
    public interface IVirementService
    {
        // Préparer les informations du formulaire de paiement
        Task<ConfirmerVirementViewModel> PreparerVirementAsync(
            int cagnotteId,
            int utilisateurId
        );

        // Confirmer et enregistrer un paiement simulé
        Task<Virement> ConfirmerVirementAsync(
            ConfirmerVirementViewModel model,
            int utilisateurId
        );

        // Récupérer les virements d'un cycle
        Task<List<Virement>> GetVirementsDuCycleAsync(
            int cagnotteId,
            int numeroCycle
        );

        // Récupérer l'historique des virements
        Task<List<Virement>> GetHistoriqueAsync(
            int cagnotteId
        );
    }
}
