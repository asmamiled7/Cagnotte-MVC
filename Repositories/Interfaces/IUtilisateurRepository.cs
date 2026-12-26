
using Cagnotte.Models;

namespace Cagnotte.Repositories.Interfaces
{
    public interface IUtilisateurRepository
    {
        // Rechercher un utilisateur par son identifiant
        Task<Utilisateur?> GetByIdAsync(int id);

        // Rechercher un utilisateur par son email
        Task<Utilisateur?> GetByEmailAsync(string email);

        // Vérifier si un email existe déjà
        Task<bool> EmailExistsAsync(string email);

        // Ajouter un nouvel utilisateur
        Task AddAsync(Utilisateur utilisateur);

        // Enregistrer les modifications dans la base
        Task SaveChangesAsync();
    }
}
