using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Repositories
{
    public class ParrainageRepository : IParrainageRepository
    {
        private readonly CagnotteDbContext _context;

        public ParrainageRepository(CagnotteDbContext context)
        {
            _context = context;
        }

        // Ajouter une invitation
        public async Task AddInvitationAsync(Invitation invitation)
        {
            await _context.Invitations.AddAsync(invitation);
        }

        // Rechercher une invitation avec son token
        public async Task<Invitation?> GetInvitationByTokenAsync(string token)
        {
            return await _context.Invitations
                .Include(i => i.Parrain)
                .Include(i => i.Cagnotte)
                .FirstOrDefaultAsync(i => i.Token == token);
        }

        // Sauvegarder les modifications
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Vérifier si un filleul est déjà parrainé dans une cagnotte
        public async Task<Parrainage?> GetParrainageAsync(
            int cagnotteId,
            int inviteId)
        {
            return await _context.Parrainages
                .FirstOrDefaultAsync(p =>
                    p.CagnotteId == cagnotteId &&
                    p.InviteId == inviteId);
        }

        // Ajouter un parrainage
        public async Task AddParrainageAsync(Parrainage parrainage)
        {
            await _context.Parrainages.AddAsync(parrainage);
        }

        // Récupérer l'historique des parrainages
        public async Task<List<Parrainage>> GetParrainagesByCagnotteAsync(
            int cagnotteId)
        {
            return await _context.Parrainages
                .Include(p => p.Parrain)
                .Include(p => p.Invite)
                .Where(p => p.CagnotteId == cagnotteId)
                .OrderByDescending(p => p.DateParrainage)
                .ToListAsync();
        }
    }
}