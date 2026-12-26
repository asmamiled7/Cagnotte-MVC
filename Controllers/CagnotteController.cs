using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Cagnotte;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Cagnotte.Models;
using Cagnotte.ViewModels.Parrainage;
namespace Cagnotte.Controllers
{
    [Authorize]
    public class CagnotteController : Controller
    {
        private readonly ICagnotteService _cagnotteService;
        private readonly IParrainageService _parrainageService;
        private readonly IVirementService _virementService;
        public CagnotteController(ICagnotteService cagnotteService,IParrainageService parrainageService, IVirementService virementService)
        {
            _cagnotteService = cagnotteService;
            _parrainageService = parrainageService;
            _virementService = virementService;
        }

        // Afficher le formulaire de création
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Enregistrer une nouvelle cagnotte
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCagnotteViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Récupérer l'identifiant de l'utilisateur connecté
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int proprietaireId))
                return Forbid();

            var resultat = await _cagnotteService.CreerCagnotteAsync(
                model,
                proprietaireId);

            if (!resultat.Success)
            {
                ModelState.AddModelError(string.Empty, resultat.Message);
                return View(model);
            }

            TempData["Success"] = resultat.Message;

            return RedirectToAction(nameof(Partager),
                new { id = resultat.CagnotteId });
        }

        // Afficher les cagnottes de l'utilisateur connecté
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int utilisateurId))
                return Forbid();

            var cagnottes = await _cagnotteService
                .GetCagnottesByUtilisateurAsync(utilisateurId);

            return View(cagnottes);
        }

        // Afficher les détails d'une cagnotte
        [HttpGet]
public async Task<IActionResult> Details(int id)
{
    var cagnotte = await _cagnotteService.GetCagnotteByIdAsync(id);

    if (cagnotte == null)
        return NotFound();

    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int utilisateurId))
        return Forbid();

    bool estProprietaire = cagnotte.ProprietaireId == utilisateurId;

    bool estParticipant = cagnotte.Participants.Any(
        p => p.UtilisateurId == utilisateurId && !p.EstExclu);

    if (!estProprietaire && !estParticipant)
        return Forbid();

    // Récupérer les virements du cycle actuel
    var virements = await _virementService.GetVirementsDuCycleAsync(
        cagnotte.Id,
        cagnotte.NumeroCycleEnCours);

    // Transmettre les informations à la vue
    ViewBag.VirementsCycle = virements;
    ViewBag.NumeroCycle = cagnotte.NumeroCycleEnCours;
    ViewBag.UtilisateurConnecteId = utilisateurId;

    return View(cagnotte);
}
       
       // Afficher la page de partage après création
[HttpGet]
public async Task<IActionResult> Partager(int id)
{
    var cagnotte = await _cagnotteService.GetCagnotteByIdAsync(id);

    if (cagnotte == null)
        return NotFound();

    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int utilisateurId))
        return Forbid();

    // Seul le propriétaire peut accéder à cette page
    if (cagnotte.ProprietaireId != utilisateurId)
        return Forbid();

    return View(cagnotte);
}

        //Ajouter un participant à une cagnotte
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AjouterParticipant(
    int cagnotteId,
    AjouterParticipantViewModel model)
{
    if (!ModelState.IsValid)
    {
        TempData["Error"] = "Veuillez saisir une adresse e-mail valide.";
        return RedirectToAction(nameof(Details), new { id = cagnotteId });
    }

    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int proprietaireId))
        return Forbid();

    var resultat = await _cagnotteService.AjouterParticipantAsync(
        cagnotteId,
        proprietaireId,
        model.Email);

    if (resultat.Success)
        TempData["Success"] = resultat.Message;
    else
        TempData["Error"] = resultat.Message;

    return RedirectToAction(nameof(Details), new { id = cagnotteId });
}
// Exclure un participant d'une cagnotte
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ExclureParticipant(
    int cagnotteId,
    int participantId)
{
    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int proprietaireId))
        return Forbid();

    var resultat = await _cagnotteService.ExclureParticipantAsync(
        cagnotteId,
        participantId,
        proprietaireId);

    if (resultat.Success)
        TempData["Success"] = resultat.Message;
    else
        TempData["Error"] = resultat.Message;

    return RedirectToAction(nameof(Details), new { id = cagnotteId });
}
    
    
    
    // Générer un lien personnel d'invitation
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> GenererLienInvitation(int cagnotteId)
{
    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int parrainId))
        return Forbid();

    string baseUrl = $"{Request.Scheme}://{Request.Host}";

    var resultat = await _parrainageService.GenererLienPublicAsync(
        cagnotteId,
        parrainId,
        baseUrl);

    if (resultat.Success)
    {
        TempData["Success"] = resultat.Message;
        TempData["LienInvitation"] = resultat.Lien;
    }
    else
    {
        TempData["Error"] = resultat.Message;
    }

    return RedirectToAction(nameof(Partager), new { id = cagnotteId });
}

// Envoyer une invitation par e-mail
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EnvoyerInvitation(
    InvitationViewModel model)
{
    if (string.IsNullOrWhiteSpace(model.EmailInvite))
{
    TempData["Error"] = "Veuillez saisir une adresse e-mail pour envoyer l'invitation.";
    return RedirectToAction(nameof(Partager), new { id = model.CagnotteId });
}

    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userId, out int parrainId))
        return Forbid();

    string baseUrl = $"{Request.Scheme}://{Request.Host}";

    var resultat = await _parrainageService.EnvoyerInvitationAsync(
        model,
        parrainId,
        baseUrl,
        true);

    if (resultat.Success)
        TempData["Success"] = resultat.Message;
    else
        TempData["Error"] = resultat.Message;

    // Afficher également le lien si l'envoi de l'e-mail échoue
    if (resultat.Lien != null)
        TempData["LienInvitation"] = resultat.Lien;

    return RedirectToAction(nameof(Partager), new { id = model.CagnotteId });
}

}
}