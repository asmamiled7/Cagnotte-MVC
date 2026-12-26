
using Cagnotte.Models;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Utilisateur;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Cagnotte.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUtilisateurService _utilisateurService;

        public AccountController(IUtilisateurService utilisateurService)
        {
            _utilisateurService = utilisateurService;
        }

        // =========================
        // INSCRIPTION
        // =========================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Inscription(string? returnUrl = null)
{
    ViewData["ReturnUrl"] = returnUrl;
    return View();
}
        [AllowAnonymous]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Inscription(
    RegisterViewModel model,
    string? returnUrl = null)
{
    ViewData["ReturnUrl"] = returnUrl;

    if (!ModelState.IsValid)
        return View(model);

    var utilisateur = new Utilisateur
    {
        Nom = model.Nom.Trim(),
        Prenom = model.Prenom.Trim(),
        Email = model.Email.Trim().ToLowerInvariant(),
        RIB = model.RIB
    };

    var resultat = await _utilisateurService.InscrireAsync(
        utilisateur,
        model.MotDePasse
    );

    if (!resultat.Success)
    {
        ModelState.AddModelError("", resultat.Message);
        return View(model);
    }

    TempData["Success"] =
        "Votre compte a été créé avec succès. Connectez-vous pour continuer.";

    return RedirectToAction(
        nameof(Connexion),
        new { returnUrl }
    );
        }

        // =========================
        // CONNEXION
        // =========================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Connexion(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Connexion(
            LoginViewModel model,
            string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var utilisateur = await _utilisateurService.ConnecterAsync(
                model.Email,
                model.MotDePasse
            );

            if (utilisateur == null)
            {
                ModelState.AddModelError(
                    "",
                    "Email ou mot de passe incorrect."
                );

                return View(model);
            }

            // Création des informations d'identification
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    utilisateur.UtilisateurId.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    utilisateur.Nom + " " + utilisateur.Prenom
                ),

                new Claim(
                    ClaimTypes.Email,
                    utilisateur.Email
                )
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = model.SeSouvenirDeMoi,
                ExpiresUtc = model.SeSouvenirDeMoi
                    ? DateTimeOffset.UtcNow.AddDays(14)
                    : DateTimeOffset.UtcNow.AddHours(1)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties
            );

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // =========================
        // DECONNEXION
        // =========================

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deconnexion()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Connexion));
        }

        // =========================
        // ACCES REFUSE
        // =========================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccesRefuse()
        {
            return View();
        }
    }
}
