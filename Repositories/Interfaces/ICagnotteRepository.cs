using Cagnotte.Models;

namespace Cagnotte.Repositories.Interfaces
{
    public interface ICagnotteRepository
    {
        Task<Cagnotte.Models.Cagnotte?> GetByIdAsync(int id);

        Task<List<Cagnotte.Models.Cagnotte>> GetByUtilisateurIdAsync(int utilisateurId);

        Task AddAsync(Cagnotte.Models.Cagnotte cagnotte);
        Task AddParticipantAsync(Participant participant);

        Task SaveChangesAsync();
    }
}