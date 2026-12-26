using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Repositories
{
    public class CagnotteRepository : ICagnotteRepository
    {
        private readonly CagnotteDbContext _context;

        public CagnotteRepository(CagnotteDbContext context)
        {
            _context = context;
        }

        public async Task<Cagnotte.Models.Cagnotte?> GetByIdAsync(int id)
        {
            return await _context.Cagnottes
                .Include(c => c.Proprietaire)
                .Include(c => c.Participants)
                    .ThenInclude(p => p.Utilisateur)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Cagnotte.Models.Cagnotte>> GetByUtilisateurIdAsync(int utilisateurId)
        {
            return await _context.Cagnottes
                .Include(c => c.Proprietaire)
                .Include(c => c.Participants)
                .Where(c =>
                    c.ProprietaireId == utilisateurId ||
                    c.Participants.Any(p =>
                        p.UtilisateurId == utilisateurId && !p.EstExclu))
                .ToListAsync();
        }

        public async Task AddAsync(Cagnotte.Models.Cagnotte cagnotte)
        {
            await _context.Cagnottes.AddAsync(cagnotte);
        }
        public async Task AddParticipantAsync(Participant participant)
{
    await _context.Participants.AddAsync(participant);
}

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}