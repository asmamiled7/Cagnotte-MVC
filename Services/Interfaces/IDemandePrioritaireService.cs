
using Cagnotte.Models;
using Cagnotte.Models.MongoDB;
using Microsoft.AspNetCore.Http;

namespace Cagnotte.Services.Interfaces
{
    public interface IDemandePrioritaireService
    {
        Task<DemandePrioritaire> CreerDemandeAsync(
            int cagnotteId,
            int utilisateurId,
            string description,
            IFormFile? fichier);

        Task<List<DemandePrioritaire>> GetDemandesByCagnotteAsync(
            int cagnotteId);

        Task<DemandePrioritaire?> GetDemandeByIdAsync(int demandeId);

        Task<Vote> VoterAsync(
            int demandeId,
            int utilisateurId,
            bool estAccepte);

        Task<List<FichierJointDocument>> GetFichiersByDemandeAsync(
            int demandeId,
            int utilisateurId);

        Task<(FichierJointDocument Fichier, Stream Contenu)?>
            TelechargerFichierAsync(string fichierId, int utilisateurId);
    }
}
