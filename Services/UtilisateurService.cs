
using Cagnotte.Models;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;

namespace Cagnotte.Services
{
    public class UtilisateurService : IUtilisateurService
    {
        private readonly IUtilisateurRepository _repository;
        private readonly IPasswordService _passwordService;

        public UtilisateurService(
            IUtilisateurRepository repository,
            IPasswordService passwordService)
        {
            _repository = repository;
            _passwordService = passwordService;
        }

        public async Task<(bool Success, string Message)> InscrireAsync(
            Utilisateur utilisateur,
            string motDePasse)
        {
            if (await _repository.EmailExistsAsync(utilisateur.Email))
                return (false, "Cette adresse email est déjà utilisée.");

            utilisateur.Email = utilisateur.Email.Trim().ToLowerInvariant();

            utilisateur.MotDePasseHash =
                _passwordService.HashPassword(utilisateur, motDePasse);

            await _repository.AddAsync(utilisateur);
            await _repository.SaveChangesAsync();

            return (true, "Inscription réussie.");
        }

        public async Task<Utilisateur?> ConnecterAsync(
            string email,
            string motDePasse)
        {
            var utilisateur = await _repository.GetByEmailAsync(
                email.Trim().ToLowerInvariant());

            if (utilisateur == null)
                return null;

            bool motDePasseCorrect =
                _passwordService.VerifyPassword(
                    utilisateur,
                    utilisateur.MotDePasseHash,
                    motDePasse);

            return motDePasseCorrect ? utilisateur : null;
        }

        public async Task<Utilisateur?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> ModifierEmailAsync(
            int utilisateurId,
            string nouvelEmail,
            string motDePasse)
        {
            var utilisateur = await _repository.GetByIdAsync(utilisateurId);

            if (utilisateur == null)
                return false;

            bool motDePasseCorrect =
                _passwordService.VerifyPassword(
                    utilisateur,
                    utilisateur.MotDePasseHash,
                    motDePasse);

            if (!motDePasseCorrect)
                return false;

            nouvelEmail = nouvelEmail.Trim().ToLowerInvariant();

            if (utilisateur.Email.Equals(
                nouvelEmail, StringComparison.OrdinalIgnoreCase))
                return true;

            if (await _repository.EmailExistsAsync(nouvelEmail))
                return false;

            utilisateur.Email = nouvelEmail;

            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ModifierMotDePasseAsync(
            int utilisateurId,
            string ancienMotDePasse,
            string nouveauMotDePasse)
        {
            var utilisateur = await _repository.GetByIdAsync(utilisateurId);

            if (utilisateur == null)
                return false;

            bool motDePasseCorrect =
                _passwordService.VerifyPassword(
                    utilisateur,
                    utilisateur.MotDePasseHash,
                    ancienMotDePasse);

            if (!motDePasseCorrect)
                return false;

            utilisateur.MotDePasseHash =
                _passwordService.HashPassword(
                    utilisateur, nouveauMotDePasse);

            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ModifierRibAsync(
            int utilisateurId,
            string nouveauRib)
        {
            var utilisateur = await _repository.GetByIdAsync(utilisateurId);

            if (utilisateur == null)
                return false;

            utilisateur.RIB = nouveauRib.Trim();

            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
