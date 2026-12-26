using System;
using Cagnotte.Models;
using Microsoft.AspNetCore.Identity;

namespace Cagnotte.Services.Interfaces;

public interface IPasswordService
{
    string HashPassword(Utilisateur utilisateur, string password);

      bool VerifyPassword(
            Utilisateur utilisateur,
            string hashedPassword,
            string providedPassword);

}
