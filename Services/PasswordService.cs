
using Cagnotte.Models;
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Cagnotte.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Utilisateur> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<Utilisateur>();
        }

        public string HashPassword(
            Utilisateur utilisateur,
            string password)
        {
            return _passwordHasher.HashPassword(utilisateur, password);
        }

        public bool VerifyPassword(
            Utilisateur utilisateur,
            string hashedPassword,
            string providedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                utilisateur,
                hashedPassword,
                providedPassword);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
