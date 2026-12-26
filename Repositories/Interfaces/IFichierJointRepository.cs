
using Cagnotte.Models.MongoDB;

namespace Cagnotte.Repositories.Interfaces
{
    public interface IFichierJointRepository
    {
        Task<FichierJointDocument> AjouterAsync(
            FichierJointDocument fichier, Stream contenu);

        Task<FichierJointDocument?> GetByIdAsync(string id);

        Task<List<FichierJointDocument>> GetByDemandeIdAsync(int demandeId);

        Task<Stream?> TelechargerAsync(string gridFsId);

        Task<bool> SupprimerAsync(string id);
    }
}
