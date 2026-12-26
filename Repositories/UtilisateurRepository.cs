
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Repositories
{
    public class UtilisateurRepository : IUtilisateurRepository
    {
        private readonly CagnotteDbContext _context;

        public UtilisateurRepository(CagnotteDbContext context)
        {
            _context = context;
        }

        public async Task<Utilisateur?> GetByIdAsync(int id)
        {
            return await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.UtilisateurId == id);
        }

        public async Task<Utilisateur?> GetByEmailAsync(string email)
        {
            return await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Utilisateurs
                .AnyAsync(u => u.Email == email);
        }

        public async Task AddAsync(Utilisateur utilisateur)
        {
            await _context.Utilisateurs.AddAsync(utilisateur);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
