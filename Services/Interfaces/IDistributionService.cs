
using Cagnotte.Models;

namespace Cagnotte.Services.Interfaces
{
    public interface IDistributionService
    {
        // Lancer une distribution (réservé au propriétaire)
        Task<Distribution> ExecuterDistributionAsync(
            int cagnotteId,
            int proprietaireId
        );

        // Vérifier si tous les membres ont payé le cycle actuel
        Task<bool> TousLesMembresOntPayeAsync(
            int cagnotteId,
            int numeroCycle
        );

        // Récupérer l'historique des distributions
        Task<List<Distribution>> GetHistoriqueAsync(
            int cagnotteId
        );
    }
}
