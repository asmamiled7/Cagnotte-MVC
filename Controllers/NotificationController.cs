
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Cagnotte.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(
            INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private int GetUtilisateurId()
        {
            var id = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(id, out int utilisateurId))
                throw new UnauthorizedAccessException(
                    "Utilisateur non identifié.");

            return utilisateurId;
        }

        // Afficher les notifications
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int utilisateurId = GetUtilisateurId();

            var notifications =
                await _notificationService.GetByUtilisateurAsync(
                    utilisateurId);

            ViewBag.NombreNonLues =
                await _notificationService.GetNombreNonLuesAsync(
                    utilisateurId);

            return View(notifications);
        }

        // Marquer une notification comme lue
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarquerCommeLue(string id)
        {
            int utilisateurId = GetUtilisateurId();

            bool resultat =
                await _notificationService.MarquerCommeLueAsync(
                    id, utilisateurId);

            TempData[resultat ? "Success" : "Error"] =
                resultat
                ? "Notification marquée comme lue."
                : "Notification introuvable.";

            return RedirectToAction(nameof(Index));
        }

        // Marquer toutes les notifications comme lues
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarquerToutesCommeLues()
        {
            int utilisateurId = GetUtilisateurId();

            await _notificationService.MarquerToutesCommeLuesAsync(
                utilisateurId);

            TempData["Success"] =
                "Toutes les notifications ont été marquées comme lues.";

            return RedirectToAction(nameof(Index));
        }

        // Supprimer une notification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(string id)
        {
            int utilisateurId = GetUtilisateurId();

            bool resultat =
                await _notificationService.SupprimerAsync(
                    id, utilisateurId);

            TempData[resultat ? "Success" : "Error"] =
                resultat
                ? "Notification supprimée."
                : "Notification introuvable.";

            return RedirectToAction(nameof(Index));
        }

        // Supprimer plusieurs notifications
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerPlusieurs(
            List<string> ids)
        {
            int utilisateurId = GetUtilisateurId();

            long nombre =
                await _notificationService.SupprimerPlusieursAsync(
                    ids, utilisateurId);

            TempData["Success"] =
                $"{nombre} notification(s) supprimée(s).";

            return RedirectToAction(nameof(Index));
        }
    }
}
