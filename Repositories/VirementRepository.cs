
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Repositories
{
    public class VirementRepository : IVirementRepository
    {
        private readonly CagnotteDbContext _context;

        public VirementRepository(CagnotteDbContext context)
        {
            _context = context;
        }

        public async Task AjouterAsync(Virement virement)
        {
            await _context.Virements.AddAsync(virement);
        }

        public async Task<List<Virement>> GetByCagnotteEtCycleAsync(
            int cagnotteId,
            int numeroCycle)
        {
            return await _context.Virements
                .Include(v => v.Utilisateur)
                .Where(v =>
                    v.CagnotteId == cagnotteId &&
                    v.NumeroCycle == numeroCycle)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Virement?> GetByUtilisateurEtCycleAsync(
            int cagnotteId,
            int utilisateurId,
            int numeroCycle)
        {
            return await _context.Virements
                .FirstOrDefaultAsync(v =>
                    v.CagnotteId == cagnotteId &&
                    v.UtilisateurId == utilisateurId &&
                    v.NumeroCycle == numeroCycle);
        }

        public async Task<List<Virement>> GetHistoriqueByCagnotteAsync(
            int cagnotteId)
        {
            return await _context.Virements
                .Include(v => v.Utilisateur)
                .Where(v => v.CagnotteId == cagnotteId)
                .OrderByDescending(v => v.DateVirement)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
