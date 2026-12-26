
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Utilisateur;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Cagnotte.Controllers
{
    [Authorize]
    public class UtilisateurController : Controller
    {
        private readonly IUtilisateurService _utilisateurService;

        public UtilisateurController(
            IUtilisateurService utilisateurService)
        {
            _utilisateurService = utilisateurService;
        }

        private int GetUtilisateurId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
        }

        // Afficher le profil
        public async Task<IActionResult> Profil()
        {
            int id = GetUtilisateurId();

            var utilisateur =
                await _utilisateurService.GetByIdAsync(id);

            if (utilisateur == null)
                return NotFound();

            return View(utilisateur);
        }

        // Modifier l'email
        [HttpGet]
        public IActionResult ModifierEmail()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifierEmail(
            UpdateEmailViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool success =
                await _utilisateurService.ModifierEmailAsync(
                    GetUtilisateurId(),
                    model.NouvelEmail,
                    model.MotDePasse
                );

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    "Mot de passe incorrect ou email déjà utilisé."
                );

                return View(model);
            }

            TempData["Success"] = "Email modifié avec succès.";

            return RedirectToAction(nameof(Profil));
        }

        // Modifier le mot de passe
        [HttpGet]
        public IActionResult ModifierMotDePasse()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifierMotDePasse(
            UpdatePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool success =
                await _utilisateurService.ModifierMotDePasseAsync(
                    GetUtilisateurId(),
                    model.AncienMotDePasse,
                    model.NouveauMotDePasse
                );

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    "Ancien mot de passe incorrect."
                );

                return View(model);
            }

            TempData["Success"] = "Mot de passe modifié avec succès.";

            return RedirectToAction(nameof(Profil));
        }

        // Modifier le RIB
        [HttpGet]
        public IActionResult ModifierRib()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifierRib(
            UpdateRibViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool success =
                await _utilisateurService.ModifierRibAsync(
                    GetUtilisateurId(),
                    model.NouveauRib
                );

            if (!success)
            {
                ModelState.AddModelError(
                    "",
                    "Impossible de modifier le RIB."
                );

                return View(model);
            }

            TempData["Success"] = "RIB modifié avec succès.";

            return RedirectToAction(nameof(Profil));
        }
    }
}
