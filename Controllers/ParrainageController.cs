using System.Security.Claims;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Parrainage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cagnotte.Controllers
{
    public class ParrainageController : Controller
    {
        private readonly IParrainageService _parrainageService;

        public ParrainageController(IParrainageService parrainageService)
        {
            _parrainageService = parrainageService;
        }

        // Afficher l'invitation
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> AccepterInvitation(string token)
        {
            var resultat = await _parrainageService.VerifierInvitationAsync(token);

            if (!resultat.Success || resultat.Invitation == null)
            {
                TempData["Error"] = resultat.Message;
                return View("InvitationInvalide");
            }

            ViewBag.Token = token;
            ViewBag.EmailInvite = resultat.Invitation.EmailInvite;
            ViewBag.NomCagnotte = resultat.Invitation.Cagnotte.Nom;
            ViewBag.NomParrain = resultat.Invitation.Parrain.Prenom
                                + " " + resultat.Invitation.Parrain.Nom;

            return View();
        }

        // Confirmer l'invitation
        [Authorize]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ConfirmerInvitation(
    ConfirmerInvitationViewModel model)
{
    if (!ModelState.IsValid)
    {
        return RedirectToAction(
            nameof(AccepterInvitation),
            new { token = model.Token });
    }

    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int inviteId))
        return Forbid();

    // Récupérer l'invitation pour connaître la cagnotte
    var verification = await _parrainageService.VerifierInvitationAsync(
        model.Token);

    if (!verification.Success || verification.Invitation == null)
    {
        TempData["Error"] = verification.Message;

        return RedirectToAction(
            nameof(AccepterInvitation),
            new { token = model.Token });
    }

    int cagnotteId = verification.Invitation.CagnotteId;

    // Confirmer l'invitation
    var resultat = await _parrainageService.ConfirmerInvitationAsync(
        model.Token, inviteId);

    if (resultat.Success)
    {
        TempData["Success"] = resultat.Message;

        // Redirection vers les détails de la cagnotte
        return RedirectToAction(
            "Details",
            "Cagnotte",
            new { id = cagnotteId });
    }

    TempData["Error"] = resultat.Message;

    return RedirectToAction(
        nameof(AccepterInvitation),
        new { token = model.Token });
}
    }
}