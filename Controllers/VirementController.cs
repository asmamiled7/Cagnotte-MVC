
using System.Security.Claims;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Virement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cagnotte.Controllers
{
    [Authorize]
    public class VirementController : Controller
    {
        private readonly IVirementService _virementService;

        public VirementController(IVirementService virementService)
        {
            _virementService = virementService;
        }

        private int GetUtilisateurConnecteId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(id, out int utilisateurId))
                throw new UnauthorizedAccessException(
                    "Utilisateur non authentifié.");

            return utilisateurId;
        }

        // Afficher le formulaire de paiement
        [HttpGet]
        public async Task<IActionResult> Effectuer(int cagnotteId)
        {
            try
            {
                int utilisateurId = GetUtilisateurConnecteId();

                var model = await _virementService.PreparerVirementAsync(
                    cagnotteId,
                    utilisateurId);

                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Cagnotte");
            }
        }

        // Confirmer le paiement simulé
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmer(
            ConfirmerVirementViewModel model)
        {
            try
            {
                int utilisateurId = GetUtilisateurConnecteId();

                if (!ModelState.IsValid)
                {
                    var nouveauModel =
                        await _virementService.PreparerVirementAsync(
                            model.CagnotteId,
                            utilisateurId);

                    nouveauModel.ConfirmePaiement =
                        model.ConfirmePaiement;

                    return View("Effectuer", nouveauModel);
                }

                await _virementService.ConfirmerVirementAsync(
                    model,
                    utilisateurId);

                TempData["Success"] =
                    "Votre paiement simulé a été confirmé avec succès.";

                return RedirectToAction(
                    "Details",
                    "Cagnotte",
                    new { id = model.CagnotteId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Details",
                    "Cagnotte",
                    new { id = model.CagnotteId });
            }
        }
    }
}
