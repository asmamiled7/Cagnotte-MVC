
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Cagnotte.Controllers
{
    [Authorize]
    public class DistributionController : Controller
    {
        private readonly IDistributionService _distributionService;

        public DistributionController(
            IDistributionService distributionService)
        {
            _distributionService = distributionService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Executer(int cagnotteId)
        {
            string? userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int proprietaireId))
                return Forbid();

            try
            {
                var distribution =
                    await _distributionService.ExecuterDistributionAsync(
                        cagnotteId,
                        proprietaireId);

                TempData["Success"] =
                    $"Distribution effectuée ! Le bénéficiaire est l'utilisateur {distribution.BeneficiaireId}. Montant : {distribution.Montant:N2} DT.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Une erreur est survenue pendant la distribution.";
            }

            return RedirectToAction(
                "Details",
                "Cagnotte",
                new { id = cagnotteId });
        }
    }
}
