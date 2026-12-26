
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Repositories
{
    public class DemandePrioritaireRepository : IDemandePrioritaireRepository
    {
        private readonly CagnotteDbContext _context;

        public DemandePrioritaireRepository(CagnotteDbContext context)
        {
            _context = context;
        }

        // Ajouter une demande
        public async Task<DemandePrioritaire> AjouterAsync(DemandePrioritaire demande)
        {
            await _context.DemandesPrioritaires.AddAsync(demande);
            await _context.SaveChangesAsync();

            return demande;
        }

        // Récupérer une demande par son identifiant
        public async Task<DemandePrioritaire?> GetByIdAsync(int id)
        {
            return await _context.DemandesPrioritaires
                .Include(d => d.Votes)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        // Récupérer toutes les demandes d'une cagnotte
        public async Task<List<DemandePrioritaire>> GetByCagnotteIdAsync(int cagnotteId)
        {
            return await _context.DemandesPrioritaires
                .Include(d => d.Votes)
                .Where(d => d.CagnotteId == cagnotteId)
                .OrderByDescending(d => d.DateSoumission)
                .AsNoTracking()
                .ToListAsync();
        }

        // Récupérer les demandes d'un utilisateur
        public async Task<List<DemandePrioritaire>> GetByUtilisateurIdAsync(int utilisateurId)
        {
            return await _context.DemandesPrioritaires
                .Include(d => d.Votes)
                .Where(d => d.UtilisateurId == utilisateurId)
                .OrderByDescending(d => d.DateSoumission)
                .AsNoTracking()
                .ToListAsync();
        }

        // Vérifier si une demande existe déjà
        public async Task<bool> ExisteDemandeAsync(int cagnotteId, int utilisateurId)
        {
            return await _context.DemandesPrioritaires
                .AnyAsync(d =>
                    d.CagnotteId == cagnotteId &&
                    d.UtilisateurId == utilisateurId);
        }

        // Enregistrer les modifications
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
