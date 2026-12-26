
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Cagnotte.ViewModels.DemandePrioritaire;
namespace Cagnotte.Controllers
{
    [Authorize]
    public class DemandePrioritaireController : Controller
    {
        private readonly IDemandePrioritaireService _demandeService;

        public DemandePrioritaireController(
            IDemandePrioritaireService demandeService)
        {
            _demandeService = demandeService;
        }

        // Afficher toutes les demandes d'une cagnotte
        [HttpGet]
        public async Task<IActionResult> Index(int cagnotteId)
        {
            try
            {
                var demandes = await _demandeService
                    .GetDemandesByCagnotteAsync(cagnotteId);

                ViewBag.CagnotteId = cagnotteId;

                return View(demandes);
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Impossible de récupérer les demandes.";

                return RedirectToAction("Index", "Cagnotte");
            }
        }

        // Afficher le formulaire de création
        [HttpGet]
public IActionResult Creer(int cagnotteId)
{
    ViewBag.CagnotteId = cagnotteId;

    return View(new CreerDemandePrioritaireViewModel());
}

       [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Creer(
    int cagnotteId,
    CreerDemandePrioritaireViewModel model)
{
    string? userId = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int utilisateurId))
        return Forbid();

    if (!ModelState.IsValid)
    {
        ViewBag.CagnotteId = cagnotteId;
        return View(model);
    }

    try
    {
        await _demandeService.CreerDemandeAsync(
            cagnotteId,
            utilisateurId,
            model.Description,
            model.Fichier);

        TempData["Success"] =
            "Votre demande prioritaire a été créée avec succès.";

        return RedirectToAction(
            "Index",
            new { cagnotteId });
    }
    catch (UnauthorizedAccessException ex)
    {
        ModelState.AddModelError(string.Empty, ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        ModelState.AddModelError(string.Empty, ex.Message);
    }
    catch (Exception)
    {
        ModelState.AddModelError(
            string.Empty,
            "Une erreur est survenue lors de la création de votre demande ou de l'enregistrement du fichier.");
    }

    ViewBag.CagnotteId = cagnotteId;

    return View(model);
}

        // Afficher les détails d'une demande
        
[HttpGet]
public async Task<IActionResult> Details(int id)
{
    var demande = await _demandeService.GetDemandeByIdAsync(id);

    if (demande == null)
        return NotFound();

    string? userId = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int utilisateurId))
        return Forbid();

    try
    {
        // Récupérer les fichiers associés à la demande.
        var fichiers = await _demandeService.GetFichiersByDemandeAsync(
            id,
            utilisateurId);

        ViewBag.Fichiers = fichiers;

        return View(demande);
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
}      
        
[HttpGet]
public async Task<IActionResult> TelechargerFichier(string id)
{
    string? userId = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int utilisateurId))
        return Forbid();

    try
    {
        var resultat = await _demandeService.TelechargerFichierAsync(
            id,
            utilisateurId);

        if (resultat == null)
            return NotFound("Fichier introuvable.");

        var fichier = resultat.Value.Fichier;
        var contenu = resultat.Value.Contenu;

        string nomFichier = Path.GetFileName(fichier.NomFichier);

        return File(
            contenu,
            fichier.TypeMime,
            nomFichier);
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
}

        // Voter pour ou contre une demande
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Voter(
            int demandeId,
            bool estAccepte)
        {
            string? userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int utilisateurId))
                return Forbid();

            var demande =
                await _demandeService.GetDemandeByIdAsync(demandeId);

            if (demande == null)
                return NotFound();

            try
            {
                await _demandeService.VoterAsync(
                    demandeId,
                    utilisateurId,
                    estAccepte);

                TempData["Success"] =
                    "Votre vote a été enregistré avec succès.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                "Details",
                new { id = demandeId });
        }
    }
}
