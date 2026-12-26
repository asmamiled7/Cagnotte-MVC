
using Cagnotte.Models;

namespace Cagnotte.Services.Interfaces
{
    public interface IUtilisateurService
    {
        Task<(bool Success, string Message)> InscrireAsync(
            Utilisateur utilisateur,
            string motDePasse);

        Task<Utilisateur?> ConnecterAsync(
            string email,
            string motDePasse);

        Task<Utilisateur?> GetByIdAsync(int id);

        Task<bool> ModifierEmailAsync(
            int utilisateurId,
            string nouvelEmail,
            string motDePasse);

        Task<bool> ModifierMotDePasseAsync(
            int utilisateurId,
            string ancienMotDePasse,
            string nouveauMotDePasse);

        Task<bool> ModifierRibAsync(
            int utilisateurId,
            string nouveauRib);
    }
}
